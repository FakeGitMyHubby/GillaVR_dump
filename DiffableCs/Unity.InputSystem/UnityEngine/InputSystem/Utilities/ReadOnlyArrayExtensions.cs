namespace UnityEngine.InputSystem.Utilities;

public static class ReadOnlyArrayExtensions
{

	public static bool Contains(ReadOnlyArray<TValue> array, TValue value) { }

	public static bool ContainsReference(ReadOnlyArray<TValue> array, TValue value) { }

	internal static bool HaveEqualReferences(ReadOnlyArray<TValue> array1, IReadOnlyList<TValue> array2, int count = null) { }

	public static int IndexOfReference(ReadOnlyArray<TValue> array, TValue value) { }

}

