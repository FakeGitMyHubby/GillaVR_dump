namespace System.Xml.Schema;

internal enum AttributeMatchState : int
{
	AttributeFound = null,
	AnyIdAttributeFound = null,
	UndeclaredElementAndAttribute = null,
	UndeclaredAttribute = null,
	AnyAttributeLax = null,
	AnyAttributeSkip = null,
	ProhibitedAnyAttribute = null,
	ProhibitedAttribute = null,
	AttributeNameMismatch = null,
	ValidateAttributeInvalidCall = null,
}

