namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
internal static class UINumericFieldsUtils
{
	public static readonly string k_AllowedCharactersForFloat; //Field offset: 0x0
	public static readonly string k_AllowedCharactersForFloat_NoExpressions; //Field offset: 0x8
	public static readonly string k_AllowedCharactersForInt; //Field offset: 0x10
	public static readonly string k_AllowedCharactersForInt_NoExpressions; //Field offset: 0x18
	public static readonly string k_AllowedCharactersForUInt_NoExpressions; //Field offset: 0x20
	public static readonly string k_DoubleFieldFormatString; //Field offset: 0x28
	public static readonly string k_FloatFieldFormatString; //Field offset: 0x30
	public static readonly string k_IntFieldFormatString; //Field offset: 0x38

	private static UINumericFieldsUtils() { }

	public static bool TryConvertStringToDouble(string str, out double value, out Expression expr) { }

	public static bool TryConvertStringToDouble(string str, string initialValueAsString, out double value, out Expression expression) { }

	public static bool TryConvertStringToFloat(string str, string initialValueAsString, out float value, out Expression expression) { }

}

