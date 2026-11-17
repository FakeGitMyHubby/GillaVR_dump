namespace UnityEngine;

[NativeHeader("Runtime/Math/ColorUtility.h")]
public class ColorUtility
{

	private static ReadOnlySpan<string> HtmlColorNames
	{
		 get { } //Length: 1352
	}

	private static ReadOnlySpan<Color32> HtmlColorValues
	{
		 get { } //Length: 504
	}

	[FreeFunction("TryParseHtmlColor", True)]
	internal static bool DoTryParseHtmlColor(string htmlString, out Color32 color) { }

	private static bool DoTryParseHtmlColor_Injected(ref ManagedSpanWrapper htmlString, out Color32 color) { }

	private static ReadOnlySpan<string> get_HtmlColorNames() { }

	private static ReadOnlySpan<Color32> get_HtmlColorValues() { }

	private static int HexDigitValue(char c) { }

	private static bool IsHexString(ReadOnlySpan<char> span) { }

	private static bool TryHexToByte(ReadOnlySpan<char> span, out byte result) { }

	private static bool TryParseHexColor(ReadOnlySpan<char> hex, out Color color) { }

	public static bool TryParseHtmlString(string htmlString, out Color color) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.TextCoreTextEngineModule"})]
	internal static bool TryParseHtmlString(ReadOnlySpan<char> input, out Color color) { }

}

