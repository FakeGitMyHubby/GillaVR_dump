namespace Unity.Collections;

internal static class CollectionExtensions
{

	internal static void AddToArray(ref ResultT[] array, ResultT item) { }

	internal static void InsertIntoArray(ref T[] array, int index, T item) { }

	internal static void RemoveFromArray(ref T[] array, int index) { }

	internal static string SerializedView(IEnumerable<T> collection, Func<T, string> serializeElement) { }

}

