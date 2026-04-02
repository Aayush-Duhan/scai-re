using System.Collections.Generic;
using Mobilize.Common.AssessmentModel.Models;
using Mobilize.Common.Contracts.AssessmentModel.Models;
using Mobilize.Common.Contracts.Fingerprint;

namespace Mobilize.Common.Contracts.AssessmentModel;

public interface ICodeModelReader
{
	ToolExecution ReadToolExecution();

	IEnumerable<AstConversionRateEntry> ReadAstConversions();

	IEnumerable<FileInfoEntry> ReadFileEntries();

	IEnumerable<InventoryEntry> ReadInventory(string inventoryName);

	IEnumerable<string> ReadAdditionalFieldsOfInventory(string inventoryName);

	IEnumerable<LibraryElementEntry> ReadLibraryElements();

	IEnumerable<ProjectInfoEntry> ReadProjects();

	IEnumerable<NotificationEntry> ReadNotifications();

	IEnumerable<ParseErrorEntry> ReadParseErrors();

	IEnumerable<ElementEntry> ReadElements();

	IEnumerable<ElementPropertyEntry> ReadElementProperties();

	IEnumerable<RelationshipEntry> ReadRelationships();

	IEnumerable<RelationshipPropertyEntry> ReadRelationshipProperties();

	IEnumerable<WordCountsEntry> ReadWordCounts();

	IEnumerable<LineCountsEntry> ReadLineCounts();

	IEnumerable<InternalProjectReference> ReadProjectReferences();

	IEnumerable<string> ReadInventoryNames();

	IEnumerable<FileInProjectEntry> ReadFileInProjectEntries();

	IEnumerable<ExternalLibraryEntry> ReadExternalLibraries();

	IEnumerable<ExternalLibraryReferenceEntry> ReadExternalLibrariesReferences();

	IEnumerable<CustomProperty> ReadCustomProperties();

	IFingerprint ReadFingerprint();
}
