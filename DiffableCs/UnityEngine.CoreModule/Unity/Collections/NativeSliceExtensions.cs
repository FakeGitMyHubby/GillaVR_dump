namespace Unity.Collections;

public static class NativeSliceExtensions
{

	public static NativeSlice<T> Slice(NativeArray<T> thisArray, int start, int length) { }

	public static NativeSlice<T> Slice(NativeSlice<T> thisSlice, int start, int length) { }

}

