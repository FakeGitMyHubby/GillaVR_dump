namespace UnityEngine.UIElements.StyleSheets.Syntax;

internal struct StyleSyntaxToken
{
	public StyleSyntaxTokenType type; //Field offset: 0x0
	public string text; //Field offset: 0x8
	public float number; //Field offset: 0x10

	public StyleSyntaxToken(StyleSyntaxTokenType t) { }

	public StyleSyntaxToken(StyleSyntaxTokenType type, string text) { }

	public StyleSyntaxToken(StyleSyntaxTokenType type, float number) { }

}

