namespace UnityEngine.UIElements;

[Extension]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule", "UnityEditor.UIToolkitAuthoringModule"})]
internal static class VisualTreeAssetUtilities
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal struct SerializedDataOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly int templateId; //Field offset: 0x8
		internal readonly List<UxmlSerializedDataOverride> attributeOverrides; //Field offset: 0x10

	}


	[IteratorStateMachine(typeof(<EnumerateEnclosingNamespaces>d__0))]
	public static IEnumerable<string> EnumerateEnclosingNamespaces(string fullTypeName) { }

	[Extension]
	public static UxmlNamespaceDefinition FindUxmlNamespaceDefinitionForTypeName(VisualTreeAsset vta, UxmlAsset asset, string fullTypeName) { }

}

