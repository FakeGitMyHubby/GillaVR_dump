namespace UnityEngine.TextCore;

internal static class TextPreprocessor
{

	private static TextStyle GetStyle(TextSettings textSettings, int hashCode) { }

	private static int GetStyleHashCode(ReadOnlySpan<char> text) { }

	internal static void PreProcessString(ref string text, PreProcessFlags flags, TextSettings textSettings) { }

	internal static string ReplaceNobrTags(string text) { }

	internal static string ReplaceStyleTags(string text, TextSettings textSettings) { }

}

