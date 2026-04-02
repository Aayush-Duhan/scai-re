using Mobilize.Common.Contracts.AssessmentModel.Enums;

namespace Mobilize.Common.Contracts.AssessmentModel.Models;

public class LibraryElementKey
{
	public string LibraryId { get; }

	public string DeclaringTypeId { get; }

	public string ElementSignature { get; }

	public string SignatureAttribute { get; }

	public EntityKind EntityKind { get; }

	public string ReferenceTypeId { get; }

	public SupportByThen SupportByThen { get; }

	public string Domain { get; }

	public LibraryElementKey(string libraryId, string declaringTypeId, string elementSignature, string signatureAttribute, EntityKind entityKind, string referenceTypeId, SupportByThen supportByThen, string domain)
	{
		LibraryId = libraryId;
		DeclaringTypeId = declaringTypeId;
		ElementSignature = elementSignature;
		SignatureAttribute = signatureAttribute;
		EntityKind = entityKind;
		ReferenceTypeId = referenceTypeId;
		SupportByThen = supportByThen;
		Domain = domain;
	}

	public override int GetHashCode()
	{
		int num = DeclaringTypeId.GetHashCode() ^ ElementSignature.GetHashCode() ^ EntityKind.GetHashCode() ^ SupportByThen.GetHashCode();
		if (SignatureAttribute != null)
		{
			num ^= SignatureAttribute.GetHashCode();
		}
		if (ReferenceTypeId != null)
		{
			num ^= ReferenceTypeId.GetHashCode();
		}
		if (Domain != null)
		{
			num ^= Domain.GetHashCode();
		}
		return num;
	}

	public override bool Equals(object obj)
	{
		LibraryElementKey libraryElementKey = obj as LibraryElementKey;
		if (LibraryId == libraryElementKey.LibraryId && DeclaringTypeId == libraryElementKey.DeclaringTypeId && ElementSignature == libraryElementKey.ElementSignature && SignatureAttribute == libraryElementKey.SignatureAttribute && EntityKind == libraryElementKey.EntityKind && ReferenceTypeId == libraryElementKey.ReferenceTypeId && SupportByThen == libraryElementKey.SupportByThen)
		{
			return Domain == libraryElementKey.Domain;
		}
		return false;
	}
}
