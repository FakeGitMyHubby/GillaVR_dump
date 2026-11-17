namespace UnityEngine.UIElements;

[Extension]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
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

	[Extension]
	public static Dimension ToDimension(Length length) { }

	[Extension]
	public static Dimension ToDimension(Angle angle) { }

	[Extension]
	public static Dimension ToDimension(TimeValue timeValue) { }

	[Extension]
	public static Unit ToDimensionUnit(LengthUnit unit) { }

	[Extension]
	public static Unit ToDimensionUnit(AngleUnit unit) { }

	[Extension]
	public static Unit ToDimensionUnit(TimeUnit unit) { }

	public static void TransferStylePropertyHandles(StyleSheet fromStyleSheet, StyleProperty fromStyleProperty, StyleSheet toStyleSheet, StyleProperty toStyleProperty) { }

}

