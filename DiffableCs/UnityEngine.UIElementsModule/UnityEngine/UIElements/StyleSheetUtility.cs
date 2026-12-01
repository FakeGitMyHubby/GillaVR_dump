namespace UnityEngine.UIElements;

internal static class StyleSheetUtility
{
	private static readonly Dictionary<string, string> SpecialEnumToStringCases; //Field offset: 0x0
	private static readonly Dictionary<string, string> SpecialStringToEnumCases; //Field offset: 0x8

	private static StyleSheetUtility() { }

	public static string ConvertCamelToDash(string camel) { }

	public static string ConvertDashToHungarian(string dash) { }

	public static string ConvertDashToUpperNoSpace(string dash, bool firstCase, bool addSpace) { }

	public static StyleSheet CreateInstanceWithHideFlags() { }

	public static string GetDimensionUnitExportString(Unit unit) { }

	public static string GetEnumExportString(Enum value) { }

	public static Dimension ToDimension(Length length) { }

	public static Dimension ToDimension(Angle angle) { }

	public static Dimension ToDimension(TimeValue timeValue) { }

	public static Unit ToDimensionUnit(LengthUnit unit) { }

	public static Unit ToDimensionUnit(AngleUnit unit) { }

	public static Unit ToDimensionUnit(TimeUnit unit) { }

	public static void TransferStylePropertyHandles(StyleSheet fromStyleSheet, StyleProperty fromStyleProperty, StyleSheet toStyleSheet, StyleProperty toStyleProperty) { }

}

