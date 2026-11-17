namespace UnityEngine.UIElements.StyleSheets;

[Extension]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal static class StylePropertyUtil
{
	internal static readonly Dictionary<string, StylePropertyId> s_NameToId; //Field offset: 0x0
	internal static readonly Dictionary<StylePropertyId, string> s_IdToName; //Field offset: 0x8
	internal static readonly Dictionary<string, string> s_UssNameToCSharpName; //Field offset: 0x10
	internal static readonly Dictionary<string, string> s_CSharpNameToUssName; //Field offset: 0x18
	internal static readonly HashSet<StylePropertyId> s_AnimatableProperties; //Field offset: 0x20
	internal static readonly Dictionary<StylePropertyId, UsageHints> s_AnimatableWithUsageHintProperties; //Field offset: 0x28
	internal static readonly VersionChangeType[] s_PropertyToChangeType; //Field offset: 0x30

	internal static Dictionary<string, StylePropertyId> propertyNameToStylePropertyId
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 88
	}

	internal static Dictionary<StylePropertyId, string> stylePropertyIdToPropertyName
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
		 get { } //Length: 88
	}

	private static StylePropertyUtil() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal static Dictionary<string, StylePropertyId> get_propertyNameToStylePropertyId() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
	internal static Dictionary<StylePropertyId, string> get_stylePropertyIdToPropertyName() { }

	public static bool IsAnimatable(StylePropertyId id) { }

	public static bool IsMatchingShorthand(StylePropertyId shorthand, StylePropertyId id) { }

	public static bool TryGetEnumIntValue(StyleEnumType enumType, string value, out int intValue) { }

}

