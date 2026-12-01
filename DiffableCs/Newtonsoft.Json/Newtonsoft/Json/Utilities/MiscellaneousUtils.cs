namespace Newtonsoft.Json.Utilities;

internal static class MiscellaneousUtils
{

	public static void Assert(bool condition, string message = null) { }

	public static int ByteArrayCompare(byte[] a1, byte[] a2) { }

	public static ArgumentOutOfRangeException CreateArgumentOutOfRangeException(string paramName, object actualValue, string message) { }

	public static string GetLocalName(string qualifiedName) { }

	public static string GetPrefix(string qualifiedName) { }

	public static void GetQualifiedNameParts(string qualifiedName, out string prefix, out string localName) { }

	internal static RegexOptions GetRegexOptions(string optionsText) { }

	public static string ToString(object value) { }

	public static bool ValueEquals(object objA, object objB) { }

}

