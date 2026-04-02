using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.AssessmentModel.Models;

public class LibraryElementEntry
{
	public string LibraryId { get; }

	public string DeclaringTypeId { get; }

	public string ElementSignature { get; }

	public string SignatureAttribute { get; }

	public EntityKind EntityKind { get; }

	public string ReferenceTypeId { get; }

	public SupportByThen SupportByThen { get; }

	public string Domain { get; }

	public int Count { get; set; }

	public LibraryElementEntry(string libraryId, string declaringTypeId, string elementSignature, EntityKind entityKind, SupportByThen supportByThen, int count, string signatureAttribute = null, string referenceTypeId = null, string domain = null)
	{
		LibraryId = libraryId;
		DeclaringTypeId = declaringTypeId;
		ElementSignature = elementSignature;
		SignatureAttribute = signatureAttribute;
		EntityKind = entityKind;
		ReferenceTypeId = referenceTypeId;
		SupportByThen = supportByThen;
		Domain = domain;
		Count = count;
	}
}
