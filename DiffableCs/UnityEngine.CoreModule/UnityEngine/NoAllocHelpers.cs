namespace UnityEngine;

[VisibleToOtherModules]
internal static class NoAllocHelpers
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(Coroutine coroutine) { }

	}


	public static ReadOnlySpan<T> CreateReadOnlySpan(List<T> list) { }

	public static void EnsureListElemCount(List<T> list, int count) { }

	public static T[] ExtractArrayFromList(List<T> list) { }

	public static void InvalidateListEnumerators(List<T> list) { }

	[RequiredByNativeCode]
	private static Array PrepareListForNativeFill(object list, Type elementType, int newSize) { }

	public static void ResetListSize(List<T> list, int size) { }

	public static int SafeLength(Array values) { }

	public static int SafeLength(List<T> values) { }

}

