namespace UnityEngine.UIElements.StyleSheets;

internal static class CSSSpec
{
	private static readonly Regex rgx; //Field offset: 0x0

	private static CSSSpec() { }

	public static int GetSelectorSpecificity(string selector) { }

	public static Specificity GetSelectorSpecificity(StyleSelectorPart[] parts) { }

	public static bool ParseSelector(string selector, out StyleSelectorPart[] parts) { }

}

