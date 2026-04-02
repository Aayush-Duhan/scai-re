using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.RegularExpressions;

namespace Mobilize.Common.Utils.FileSystemUtils;

[ExcludeFromCodeCoverage]
public class WindowsFileSystem : FileSystem
{
	private static readonly int MaxPathLengthInChars = 259;

	private readonly Regex validPathPattern = new Regex("^((\\\\\\\\[a-zA-Z0-9-]+\\\\[a-zA-Z0-9`~!@#$%^&(){}'._-]+([ ]+[a-zA-Z0-9`~!@#$%^&(){}'._-]+)*)|([a-zA-Z]:))(\\\\[^ \\\\/:*?\"<>|]+([ ]+[^ \\\\/:*?\"<>|]+)*)*\\\\?$");

	public override bool CanWriteToPath(string path)
	{
		try
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			while (directoryInfo != null && !directoryInfo.Exists)
			{
				directoryInfo = directoryInfo.Parent;
			}
			string path2 = Path.Combine(directoryInfo?.FullName, Guid.NewGuid().ToString()) + ".tmp";
			Directory.CreateDirectory(path2);
			Directory.Delete(path2);
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
		catch (Exception)
		{
		}
		return true;
	}

	public override bool PathExceedsMaxLength(string path)
	{
		return path.Length > MaxPathLengthInChars;
	}

	public override bool CanReadPath(string path)
	{
		if (!Directory.Exists(path))
		{
			return true;
		}
		try
		{
			AuthorizationRuleCollection accessRules = new DirectoryInfo(path).GetAccessControl().GetAccessRules(includeExplicit: true, includeInherited: true, typeof(SecurityIdentifier));
			WindowsIdentity current = WindowsIdentity.GetCurrent();
			return HasReadPermission(current, accessRules);
		}
		catch (UnauthorizedAccessException)
		{
			return false;
		}
	}

	public override bool PathHasCorrectSyntax(string path)
	{
		return validPathPattern.IsMatch(path);
	}

	private List<FileSystemAccessRule> GetEffectiveRules(WindowsIdentity id, AuthorizationRuleCollection rules)
	{
		List<FileSystemAccessRule> list = new List<FileSystemAccessRule>();
		foreach (FileSystemAccessRule rule in rules)
		{
			if (rule.IdentityReference.Equals(id.User) || id.Groups.Contains(rule.IdentityReference))
			{
				list.Add(rule);
			}
		}
		return list;
	}

	private bool HasReadPermission(WindowsIdentity id, AuthorizationRuleCollection rules)
	{
		List<FileSystemAccessRule> effectiveRules = GetEffectiveRules(id, rules);
		bool flag = false;
		foreach (FileSystemAccessRule item in (IEnumerable<FileSystemAccessRule>)effectiveRules)
		{
			if (DeniesReadAccess(item))
			{
				return false;
			}
			flag |= AllowsReadAccess(item);
		}
		return flag;
	}

	private bool DeniesReadAccess(FileSystemAccessRule rule)
	{
		if (IsReadAccessRule(rule))
		{
			return rule.AccessControlType == AccessControlType.Deny;
		}
		return false;
	}

	private bool AllowsReadAccess(FileSystemAccessRule rule)
	{
		if (IsReadAccessRule(rule))
		{
			return rule.AccessControlType == AccessControlType.Allow;
		}
		return false;
	}

	private bool IsReadAccessRule(FileSystemAccessRule rule)
	{
		if (!rule.FileSystemRights.HasFlag(FileSystemRights.Read) && !rule.FileSystemRights.HasFlag(FileSystemRights.ReadAttributes) && !rule.FileSystemRights.HasFlag(FileSystemRights.ReadData))
		{
			return rule.FileSystemRights.HasFlag(FileSystemRights.ReadAndExecute);
		}
		return true;
	}
}
