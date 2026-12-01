namespace System.Dynamic.Utils;

internal static class CollectionExtensions
{

	public static TrueReadOnlyCollection<TKey> AddFirst(ReadOnlyCollection<TKey> list, TKey item) { }

	public static TValue[] AddLast(TValue[] array, TValue item) { }

	public static T[] RemoveFirst(T[] array) { }

	public static T[] RemoveLast(T[] array) { }

	public static ReadOnlyCollection<T> ToReadOnly(IEnumerable<T> enumerable) { }

}

