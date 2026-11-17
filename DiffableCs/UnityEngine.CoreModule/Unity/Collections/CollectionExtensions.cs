namespace Unity.Collections;

[Extension]
[VisibleToOtherModules]
internal static class CollectionExtensions
{

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void AddToArray(ref T[] array, T item) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void InsertIntoArray(ref T[] array, int index, T item) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule", "UnityEditor.UIBuilderModule"})]
	internal static void RemoveFromArray(ref T[] array, int index) { }

	[Extension]
	internal static string SerializedView(IEnumerable<T> collection, Func<T, string> serializeElement) { }

}

