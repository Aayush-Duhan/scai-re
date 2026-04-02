using System;
using System.Collections.Generic;
using Mobilize.Common.Contracts.AssessmentModel.Enums;
using Mobilize.Common.Contracts.Fingerprint;

namespace Mobilize.Common.Contracts.AssessmentModel;

public interface ICodeModelWriter : IDisposable
{
	IPostDisposeCodeModelWriter PostDisposeCodeModelWriter { get; }

	string Path { get; }

	void AddFile(string filePath, string technology, FileKind fileKind, FileBinaryKind binaryKind, int bytes, SupportedStatus supportedStatus = SupportedStatus.DoesNotApply, ProcessedStatus processed = ProcessedStatus.DoesNotApply);

	void AddProject(string path, string name, ProjectKind projectKind, SupportedStatus supported, ProcessedStatus processed);

	void AddFingerprint(IFingerprint fingerprint);

	void AddProjectReference(string sourceId, string targetId);

	void AddInventory(string inventoryName, params string[] additionalFieldsNames);

	void AddInventoryEntry(string inventoryName, string element, string projectId, string fileId, int count, params string[] additionalFieldsValues);

	void AddNotification(string code, string[] args, string projectId = null, string fileId = null, int? line = null, int? column = null);

	void AddNotification(string code, string projectId = null, string fileId = null, int? line = null, int? column = null);

	void AddLibraryElement(string libraryId, string declaringTypeId, string elementSignature, EntityKind entityKind, SupportByThen supportByThen, int count, string signatureAttribute = null, string referenceTypeId = null, string domain = null);

	void AddCustomDataset(string name, string sourceFile);

	void AddParseErrorEntry(string errorMessage, string file, int line, int column, int charCount, string nodeType = null);

	void AddConversionRateEntry(string nodeType, ConversionResult conversionResult, int charCount, int occurrences = 1, ConversionResult? accumulatedResult = null, int? accumulatedCharCount = null);

	void AddElement(string id, EntityKind kind, string fileId, string projectId, params KeyValuePair<string, string>[] elementProperties);

	void AddElementProperty(string elementId, string name, string value);

	void AddRelationship(string elementId1, string elementId2, RelationshipKind relKind, params KeyValuePair<string, string>[] relationshipProperties);

	void AddRelationshipProperty(int relationshipId, string name, string value);

	void AddWordCounts(string fileId, string keyword, int count);

	void AddLineCounts(string fileId, LineKind lineKind, int count);

	void AddFileInProjectEntry(string fileId, string projectId);

	void AddExternalLibrary(string libraryId, string version, string friendlyName, string binaryName, LibraryKind kind);

	void AddExternalLibraryReferences(string projectId, string externalLibraryId);

	void AddCustomProperty(string name, string value);

	void SetAdditionalOutputPaths(List<string> paths);

	void CopyFingerprintOnAdditionalOutputPaths();
}
