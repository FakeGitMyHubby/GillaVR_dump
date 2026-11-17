namespace UnityEngine.UIElements;

[Extension]
internal static class TextUtilities
{

	internal static FontAsset GetFontAssetFromStyle_MainThreadOnly(VisualElement ve) { }

	internal static TextCoreSettings GetTextCoreSettingsForElement(TextElement te, bool ignoreColors) { }

	internal static TextSettings GetTextSettingsFrom(VisualElement ve) { }

	internal static bool IsAdvancedTextEnabledForElement(VisualElement ve) { }

	internal static bool IsFontAssigned(VisualElement ve) { }

	internal static Vector2 MeasureVisualElementTextSize(TextElement te, string textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	internal static Vector2 MeasureVisualElementTextSize(TextElement te, in RenderedText textToMeasure, float width, MeasureMode widthMode, float height, MeasureMode heightMode, Nullable<float> fontsize = null) { }

	private static Vector2 PostProcessMeasuredSize(TextElement te, Vector2 measuredSize, float width, MeasureMode widthMode, float height, MeasureMode heightMode, float pixelsPerPoint) { }

	[Extension]
	public static TextOverflow toTextCore(TextOverflow textOverflow, OverflowInternal overflow, TextOverflowPosition position) { }

	[Extension]
	public static TextWrappingMode toTextWrappingMode(WhiteSpace whiteSpace, bool isSingleLineInputField) { }

}

