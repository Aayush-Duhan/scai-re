using System;
using System.Collections.Generic;
using System.Linq;

namespace Snowflake.Chatbot.constants;

public class TableCreateStatements
{
	public static readonly string DocumentationMetadata = "CREATE OR REPLACE TABLE DOCUMENTATION_METADATA (\n" + GetTableColumns("DOCUMENTATION_METADATA") + "\n);";

	public static readonly string ArtifactDependencyInventories = "CREATE OR REPLACE TABLE ARTIFACTDEPENDENCYINVENTORIES (\n" + GetTableColumns("ARTIFACTDEPENDENCYINVENTORIES") + "\n);";

	public static readonly string TechnicalDiscoveryInventory = "CREATE OR REPLACE TABLE TECHNICALDISCOVERYINVENTORY (\n" + GetTableColumns("TECHNICALDISCOVERYINVENTORY") + "\n);";

	public static readonly string CheckpointsInventories = "  CREATE OR REPLACE TABLE CHECKPOINTSINVENTORIES (\n  " + GetTableColumns("CHECKPOINTSINVENTORIES") + "\n  );";

	public static readonly string DataframesInventories = "  CREATE OR REPLACE TABLE DATAFRAMESINVENTORIES (\n  " + GetTableColumns("DATAFRAMESINVENTORIES") + "\n  );";

	public static readonly string DbxElementsInventories = "  CREATE OR REPLACE TABLE DBXELEMENTSINVENTORIES (\n\t" + GetTableColumns("DBXELEMENTSINVENTORIES") + "\n);";

	public static readonly string DetailedReports = "  CREATE OR REPLACE TABLE DETAILEDREPORTS (\n\t" + GetTableColumns("DETAILEDREPORTS") + "\n);";

	public static readonly string ExecutionFlowInventories = "  CREATE OR REPLACE TABLE EXECUTIONFLOWINVENTORIES (\n  " + GetTableColumns("EXECUTIONFLOWINVENTORIES") + "\n);";

	public static readonly string ImportUsagesInventories = "  CREATE OR REPLACE TABLE IMPORTUSAGESINVENTORIES (\n  " + GetTableColumns("IMPORTUSAGESINVENTORIES") + "\n);";

	public static readonly string InputFilesInventories = "  CREATE OR REPLACE TABLE INPUTFILESINVENTORIES (\n  " + GetTableColumns("INPUTFILESINVENTORIES") + "\n);";

	public static readonly string IoFilesInventories = "  CREATE OR REPLACE TABLE IOFILESINVENTORIES (\n\t" + GetTableColumns("IOFILESINVENTORIES") + "\n);";

	public static readonly string IssuesConnect = "  CREATE OR REPLACE TABLE ISSUESCONNECT (\n\t" + GetTableColumns("ISSUESCONNECT") + "\n);";

	public static readonly string JoinsInventories = "  CREATE OR REPLACE TABLE JOINSINVENTORIES (\n\t" + GetTableColumns("JOINSINVENTORIES") + "\n);";

	public static readonly string NotebookCellsInventories = "  CREATE OR REPLACE TABLE NOTEBOOKCELLSINVENTORIES (\n\t" + GetTableColumns("NOTEBOOKCELLSINVENTORIES") + "\n);";

	public static readonly string NotebookSizeInventories = "  CREATE OR REPLACE TABLE NOTEBOOKSIZEINVENTORIES (\n\t" + GetTableColumns("NOTEBOOKSIZEINVENTORIES") + "\n);";

	public static readonly string PackagesInventories = "  CREATE OR REPLACE TABLE PACKAGESINVENTORIES (\n\t" + GetTableColumns("PACKAGESINVENTORIES") + "\n);";

	public static readonly string PandasUsagesInventories = "  CREATE OR REPLACE TABLE PANDASUSAGESINVENTORIES (\n\t" + GetTableColumns("PANDASUSAGESINVENTORIES") + "\n);";

	public static readonly string SparkUsagesInventories = "  CREATE OR REPLACE TABLE SPARKUSAGESINVENTORIES (\n\t" + GetTableColumns("SPARKUSAGESINVENTORIES") + "\n);";

	public static readonly string SqlEmbeddedUsageInventories = "  CREATE OR REPLACE TABLE SQLEMBEDDEDUSAGEINVENTORIES (\n\t" + GetTableColumns("SQLEMBEDDEDUSAGEINVENTORIES") + "\n);";

	public static readonly string SqlFunctionsInventories = "  CREATE OR REPLACE TABLE SQLFUNCTIONSINVENTORIES (\n\t" + GetTableColumns("SQLFUNCTIONSINVENTORIES") + "\n);";

	public static readonly string ThirdPartyUsagesInventories = "  CREATE OR REPLACE TABLE THIRDPARTYUSAGESINVENTORIES (\n\t" + GetTableColumns("THIRDPARTYUSAGESINVENTORIES") + "\n);";

	public static readonly string ToolExecutions = "  CREATE OR REPLACE TABLE TOOLEXECUTIONS (\n\t" + GetTableColumns("TOOLEXECUTIONS") + "\n);";

	private static readonly Lazy<IReadOnlyDictionary<string, string>> assessmentFiles = new Lazy<IReadOnlyDictionary<string, string>>(() => new Dictionary<string, string>
	{
		["ArtifactDependencyInventory.json"] = "ArtifactDependencyInventories".ToUpper(),
		["CheckpointsInventory.json"] = "CheckpointsInventories".ToUpper(),
		["DataFramesInventory.json"] = "DataframesInventories".ToUpper(),
		["DbxElementsInventory.json"] = "DbxElementsInventories".ToUpper(),
		["ExecutionFlowInventory.json"] = "ExecutionFlowInventories".ToUpper(),
		["ImportUsagesInventory.json"] = "ImportUsagesInventories".ToUpper(),
		["InputFilesInventory.json"] = "InputFilesInventories".ToUpper(),
		["IOFilesInventory.json"] = "IoFilesInventories".ToUpper(),
		["Issues_Connect.json"] = "IssuesConnect".ToUpper(),
		["Issues.json"] = "IssuesConnect".ToUpper(),
		["JoinsInventory.json"] = "JoinsInventories".ToUpper(),
		["NotebookCellsInventory.json"] = "NotebookCellsInventories".ToUpper(),
		["NotebookSizeInventory.json"] = "NotebookSizeInventories".ToUpper(),
		["PackagesInventory.json"] = "PackagesInventories".ToUpper(),
		["PandasUsagesInventory.json"] = "PandasUsagesInventories".ToUpper(),
		["SparkUsagesInventory.json"] = "SparkUsagesInventories".ToUpper(),
		["SqlEmbeddedUsageInventory.json"] = "SqlEmbeddedUsageInventories".ToUpper(),
		["SqlFunctionsInventory.json"] = "SqlFunctionsInventories".ToUpper(),
		["ThirdPartyUsagesInventory.json"] = "ThirdPartyUsagesInventories".ToUpper(),
		["tool_execution.json"] = "ToolExecutions".ToUpper(),
		["DetailedReport.docx"] = "DetailedReports".ToUpper(),
		["TechnicalDiscoveryInventory.json"] = "TechnicalDiscoveryInventory".ToUpper()
	});

	private static readonly Lazy<IReadOnlyDictionary<string, string>> tables = new Lazy<IReadOnlyDictionary<string, string>>(() => new Dictionary<string, string>
	{
		["DocumentationMetadata".ToUpper()] = DocumentationMetadata,
		["ArtifactDependencyInventories".ToUpper()] = ArtifactDependencyInventories,
		["CheckpointsInventories".ToUpper()] = CheckpointsInventories,
		["DataframesInventories".ToUpper()] = DataframesInventories,
		["DbxElementsInventories".ToUpper()] = DbxElementsInventories,
		["DetailedReports".ToUpper()] = DetailedReports,
		["ExecutionFlowInventories".ToUpper()] = ExecutionFlowInventories,
		["ImportUsagesInventories".ToUpper()] = ImportUsagesInventories,
		["InputFilesInventories".ToUpper()] = InputFilesInventories,
		["IoFilesInventories".ToUpper()] = IoFilesInventories,
		["IssuesConnect".ToUpper()] = IssuesConnect,
		["JoinsInventories".ToUpper()] = JoinsInventories,
		["NotebookCellsInventories".ToUpper()] = NotebookCellsInventories,
		["NotebookSizeInventories".ToUpper()] = NotebookSizeInventories,
		["PackagesInventories".ToUpper()] = PackagesInventories,
		["PandasUsagesInventories".ToUpper()] = PandasUsagesInventories,
		["SparkUsagesInventories".ToUpper()] = SparkUsagesInventories,
		["SqlEmbeddedUsageInventories".ToUpper()] = SqlEmbeddedUsageInventories,
		["SqlFunctionsInventories".ToUpper()] = SqlFunctionsInventories,
		["ThirdPartyUsagesInventories".ToUpper()] = ThirdPartyUsagesInventories,
		["ToolExecutions".ToUpper()] = ToolExecutions,
		["TechnicalDiscoveryInventory".ToUpper()] = TechnicalDiscoveryInventory
	});

	public static IReadOnlyDictionary<string, string> AssessmentFiles => assessmentFiles.Value;

	public static IReadOnlyDictionary<string, string> Tables => tables.Value;

	public static Dictionary<string, Dictionary<string, object>> TableColumns { get; set; } = new Dictionary<string, Dictionary<string, object>>
	{
		["DOCUMENTATION_METADATA"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[3]
		{
			new Dictionary<string, object>
			{
				["name"] = "table_name",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "documentation_text",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "embedding",
				["type"] = "VECTOR(FLOAT, 768)"
			}
		} },
		["ARTIFACTDEPENDENCYINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[15]
		{
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Dependency",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Type",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Success",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "StatusDetail",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Arguments",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Location",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "IndirectDependencies",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "TotalIndirectDependencies",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "DirectParents",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "TotalDirectParents",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "IndirectParents",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "TotalIndirectParents",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["CHECKPOINTSINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[12]
		{
			new Dictionary<string, object>
			{
				["name"] = "Name",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Type",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "DataFrameName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Location",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Enabled",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Mode",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "EntryPoint",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["DATAFRAMESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[11]
		{
			new Dictionary<string, object>
			{
				["name"] = "FullName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Name",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "AssignmentNumber",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "RelevantFunction",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "RelatedDataFrames",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "EntryPoints",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["DBXELEMENTSINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[17]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Category",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Supported",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Automated",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Status",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowConvertCoreVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["DETAILEDREPORTS"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[3]
		{
			new Dictionary<string, object>
			{
				["name"] = "ID",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "EXECUTION_ID",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "REPORT_TEXT",
				["type"] = "VARCHAR"
			}
		} },
		["EXECUTIONFLOWINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[9]
		{
			new Dictionary<string, object>
			{
				["name"] = "Caller",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CallerType",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Invoked",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "InvokedType",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["IMPORTUSAGESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[22]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Alias",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "IsSnowparkAnacondaSupported",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Automated",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Status",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Statement",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowConvertCoreVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowparkVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ElementPackage",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Origin",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FullName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["INPUTFILESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[15]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Extension",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Bytes",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "CharacterLength",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "LinesOfCode",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParseResult",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Ignored",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "OriginFilePath",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			}
		} },
		["IOFILESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[15]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "IsLiteral",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Format",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FormatType",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Mode",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Supported",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "OptionSettings",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["ISSUESCONNECT"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[9]
		{
			new Dictionary<string, object>
			{
				["name"] = "Code",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Description",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Category",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "NodeType",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Url",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			}
		} },
		["JOINSINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[13]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "IsSelfJoin",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasLeftAlias",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasRightAlias",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["NOTEBOOKCELLSINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[12]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellID",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Arguments",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "LOC",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Size",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SupportedStatus",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParsingResult",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			}
		} },
		["NOTEBOOKSIZEINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[11]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PythonLOC",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ScalaLOC",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SqlLOC",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["PACKAGESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[20]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Alias",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Supported",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Automated",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Status",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Statement",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowConvertCoreVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowparkVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParametersInfo",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["PANDASUSAGESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[20]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Alias",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Supported",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Automated",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Status",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Statement",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowConvertCoreVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "PandasVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParametersInfo",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["SPARKUSAGESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[20]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Alias",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Supported",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Automated",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "Status",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Statement",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowConvertCoreVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SnowparkVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParametersInfo",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Technology",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["SQLEMBEDDEDUSAGEINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[14]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "LibraryName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasLiteral",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasVariable",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasFunction",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParsingStatus",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "HasInterpolation",
				["type"] = "BOOLEAN"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["SQLFUNCTIONSINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[10]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Category",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "MigrationStatus",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			}
		} },
		["THIRDPARTYUSAGESINVENTORIES"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[14]
		{
			new Dictionary<string, object>
			{
				["name"] = "Element",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ProjectId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FileId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Count",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "Alias",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Kind",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Line",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "PackageName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Statement",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "CellId",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ParametersInfo",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SourceFile",
				["type"] = "VARCHAR"
			}
		} },
		["TOOLEXECUTIONS"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[10]
		{
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ToolName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ToolVersion",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "AssemblyName",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "LogFile",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "FinalResult",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "ExceptionReport",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "StartTime",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "EndTime",
				["type"] = "NUMBER(38,0)"
			},
			new Dictionary<string, object>
			{
				["name"] = "SystemName",
				["type"] = "VARCHAR"
			}
		} },
		["TECHNICALDISCOVERYINVENTORY"] = new Dictionary<string, object> { ["columns"] = new Dictionary<string, object>[4]
		{
			new Dictionary<string, object>
			{
				["name"] = "ExecutionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "SessionId",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Question",
				["type"] = "VARCHAR"
			},
			new Dictionary<string, object>
			{
				["name"] = "Answer",
				["type"] = "VARCHAR"
			}
		} }
	};

	private static string GetTableColumns(string tableName)
	{
		if (!TableColumns.TryGetValue(tableName.ToUpper(), out Dictionary<string, object> value))
		{
			return string.Empty;
		}
		if (!value.TryGetValue("columns", out var value2))
		{
			return string.Empty;
		}
		return string.Join(",\n", ((Dictionary<string, object>[])value2).Select((Dictionary<string, object> columnTuple) => $"{columnTuple["name"]} {columnTuple["type"]}"));
	}
}
