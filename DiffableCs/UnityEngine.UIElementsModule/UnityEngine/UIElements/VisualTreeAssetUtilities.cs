namespace UnityEngine.UIElements;

internal static class VisualTreeAssetUtilities
{
	internal struct SerializedDataOverrideRange
	{
		internal readonly VisualTreeAsset sourceAsset; //Field offset: 0x0
		internal readonly int templateId; //Field offset: 0x8
		internal readonly List<UxmlSerializedDataOverride> attributeOverrides; //Field offset: 0x10

	}


	public static IEnumerable<string> EnumerateEnclosingNamespaces(string fullTypeName) { }

	public static UxmlNamespaceDefinition FindUxmlNamespaceDefinitionForTypeName(VisualTreeAsset vta, UxmlAsset asset, string fullTypeName) { }

}

