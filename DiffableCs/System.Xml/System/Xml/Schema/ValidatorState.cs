namespace System.Xml.Schema;

internal enum ValidatorState : int
{
	None = null,
	Start = null,
	TopLevelAttribute = null,
	TopLevelTextOrWS = null,
	Element = null,
	Attribute = null,
	EndOfAttributes = null,
	Text = null,
	Whitespace = null,
	EndElement = null,
	SkipToEndElement = null,
	Finish = null,
}

