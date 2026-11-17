namespace UnityEngine.UIElements;

[Extension]
internal static class StyleValueExtensions
{

	[Extension]
	internal static string DebugString(IStyleValue<T> styleValue) { }

	[Extension]
	internal static Length ToLength(StyleKeyword keyword) { }

	[Extension]
	internal static Length ToLength(StyleLength styleLength) { }

	[Extension]
	internal static Rotate ToRotate(StyleKeyword keyword) { }

	[Extension]
	internal static Scale ToScale(StyleKeyword keyword) { }

	[Extension]
	internal static StyleRatio ToStyleRatio(StyleKeyword keyword) { }

	[Extension]
	internal static TextAutoSize ToTextAutoSize(StyleKeyword keyword) { }

	[Extension]
	internal static Translate ToTranslate(StyleKeyword keyword) { }

}

