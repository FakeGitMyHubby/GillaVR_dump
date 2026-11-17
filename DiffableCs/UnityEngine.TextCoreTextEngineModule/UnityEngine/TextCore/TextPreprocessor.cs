namespace UnityEngine.TextCore;

[Nullable(0)]
[NullableContext(1)]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEngine.IMGUIModule"})]
internal static class TextPreprocessor
{

	private static TextStyle GetStyle(TextSettings textSettings, int hashCode) { }

	[NullableContext(0)]
	private static int GetStyleHashCode(ReadOnlySpan<char> text) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void PreProcessString(ref string text, PreProcessFlags flags, TextSettings textSettings) { }

	internal static string ReplaceNobrTags(string text) { }

	internal static string ReplaceStyleTags(string text, TextSettings textSettings) { }

}

