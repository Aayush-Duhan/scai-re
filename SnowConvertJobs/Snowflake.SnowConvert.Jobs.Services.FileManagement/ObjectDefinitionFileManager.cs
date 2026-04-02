using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Snowflake.SnowConvert.Databases.Abstractions;
using Snowflake.SnowConvert.Databases.Abstractions.Models;
using Snowflake.SnowConvert.Databases.Core.Identifiers;
using Snowflake.SnowConvert.Jobs.Orchestrators.CodeExtraction.Models;

namespace Snowflake.SnowConvert.Jobs.Services.FileManagement;

public class ObjectDefinitionFileManager : IObjectDefinitionFileManager
{
	private static readonly DbType[] SUPPORTED_DATABASES_WITH_USE_DATABASE = new DbType[1] { DbType.SqlServer };

	private const string UdfHelpersFolder = "UdfHelpers";

	public string GetExpectedFilePath(ObjectSelector selector, string basePath)
	{
		List<string> list = new List<string>
		{
			basePath,
			selector.ObjectType.ToString().ToLower()
		};
		if (selector.ObjectType != TopLevelObjectType.Database && selector.ObjectType != TopLevelObjectType.Schema && !string.IsNullOrEmpty(selector.ParentSchema))
		{
			list.Add(selector.ParentSchema.ToLower());
		}
		list.Add(selector.ObjectName.ToLower() + ".sql");
		return Path.Combine(list.ToArray());
	}

	public async Task<ObjectFileResult> WriteObjectDefinitionToFileAsync(ObjectDefinitionInternalResult ddlInternalResult, string basePath, DbType dbType, bool includeUseDatabasePrefix = true)
	{
		string filePath = GetExpectedFilePath(ddlInternalResult.ObjectSelector, basePath);
		try
		{
			string directoryName = Path.GetDirectoryName(filePath);
			if (directoryName != null && !Directory.Exists(directoryName))
			{
				Directory.CreateDirectory(directoryName);
			}
			filePath = ResolveFilePathCollision(filePath);
			string text = ddlInternalResult.DdlStatement;
			if (includeUseDatabasePrefix && !string.IsNullOrEmpty(ddlInternalResult.ObjectSelector.ParentDatabase) && SUPPORTED_DATABASES_WITH_USE_DATABASE.Contains(dbType))
			{
				text = "USE " + ddlInternalResult.ObjectSelector.ParentDatabase + ";\nGO\n" + text;
			}
			await File.WriteAllTextAsync(filePath, text);
			return new ObjectFileResult
			{
				ObjectName = SqlIdentifiers.GetFullyQualifiedName(ddlInternalResult.ObjectSelector, dbType),
				ObjectType = ddlInternalResult.ObjectSelector.ObjectType,
				FilePath = filePath,
				Selector = ddlInternalResult.ObjectSelector,
				Success = true
			};
		}
		catch (UnauthorizedAccessException ex)
		{
			return new ObjectFileResult
			{
				ObjectName = SqlIdentifiers.GetFullyQualifiedName(ddlInternalResult.ObjectSelector, dbType),
				ObjectType = ddlInternalResult.ObjectSelector.ObjectType,
				FilePath = filePath,
				Success = false,
				ErrorMessage = "Access denied writing to '" + filePath + "': " + ex.Message
			};
		}
		catch (DirectoryNotFoundException ex2)
		{
			return new ObjectFileResult
			{
				ObjectName = SqlIdentifiers.GetFullyQualifiedName(ddlInternalResult.ObjectSelector, dbType),
				ObjectType = ddlInternalResult.ObjectSelector.ObjectType,
				FilePath = filePath,
				Success = false,
				ErrorMessage = "Directory not found for '" + filePath + "': " + ex2.Message
			};
		}
		catch (IOException ex3)
		{
			return new ObjectFileResult
			{
				ObjectName = SqlIdentifiers.GetFullyQualifiedName(ddlInternalResult.ObjectSelector, dbType),
				ObjectType = ddlInternalResult.ObjectSelector.ObjectType,
				FilePath = filePath,
				Success = false,
				ErrorMessage = "I/O error writing to '" + filePath + "': " + ex3.Message
			};
		}
		catch (Exception ex4)
		{
			return new ObjectFileResult
			{
				ObjectName = SqlIdentifiers.GetFullyQualifiedName(ddlInternalResult.ObjectSelector, dbType),
				ObjectType = ddlInternalResult.ObjectSelector.ObjectType,
				FilePath = filePath,
				Success = false,
				ErrorMessage = "Failed to write DDL file '" + filePath + "': " + ex4.Message
			};
		}
	}

	public async Task EnsureDirectoryStructureAsync(string basePath)
	{
		if (string.IsNullOrWhiteSpace(basePath))
		{
			throw new ArgumentException("Output path cannot be null or empty", "basePath");
		}
		try
		{
			if (!Directory.Exists(basePath))
			{
				Directory.CreateDirectory(basePath);
			}
			string testFile = Path.Combine(basePath, $".write_test_{Guid.NewGuid():N}.tmp");
			await File.WriteAllTextAsync(testFile, "test");
			File.Delete(testFile);
		}
		catch (UnauthorizedAccessException innerException)
		{
			throw new InvalidOperationException("Access denied to output directory '" + basePath + "'. Please check permissions.", innerException);
		}
		catch (DirectoryNotFoundException innerException2)
		{
			throw new InvalidOperationException("Cannot create output directory '" + basePath + "'. Please check the path is valid.", innerException2);
		}
		catch (IOException innerException3)
		{
			throw new InvalidOperationException("Cannot access output directory '" + basePath + "'. Please check the path is accessible and not in use.", innerException3);
		}
		catch (Exception ex)
		{
			throw new InvalidOperationException("Failed to validate output directory '" + basePath + "': " + ex.Message, ex);
		}
	}

	public IEnumerable<string> GetUdfHelperFilePaths(string deploymentPath)
	{
		string path = Path.Combine(deploymentPath, "UdfHelpers");
		try
		{
			if (!Directory.Exists(path))
			{
				return Enumerable.Empty<string>();
			}
			return from file in Directory.GetFiles(path, "*.sql")
				select Path.GetFullPath(file);
		}
		catch
		{
			return Enumerable.Empty<string>();
		}
	}

	private static string ResolveFilePathCollision(string originalPath)
	{
		if (!File.Exists(originalPath))
		{
			return originalPath;
		}
		string directoryName = Path.GetDirectoryName(originalPath);
		string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(originalPath);
		string extension = Path.GetExtension(originalPath);
		int num = 1;
		string text2;
		do
		{
			string text = $"{fileNameWithoutExtension}_{num}{extension}";
			text2 = ((directoryName != null) ? Path.Combine(directoryName, text) : text);
			num++;
		}
		while (File.Exists(text2));
		return text2;
	}
}
