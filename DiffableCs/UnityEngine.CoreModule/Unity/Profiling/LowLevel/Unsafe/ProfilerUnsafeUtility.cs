namespace Unity.Profiling.LowLevel.Unsafe;

public static class ProfilerUnsafeUtility
{

	public static void BeginSample(nint markerPtr) { }

	internal static ushort CreateCategory(string name, ProfilerCategoryColor colorIndex) { }

	internal static ushort CreateCategory__Unmanaged(byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	private static ushort CreateCategory_Injected(ref ManagedSpanWrapper name, ProfilerCategoryColor colorIndex) { }

	public static void* CreateCounterValue(out nint counterPtr, string name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	internal static void* CreateCounterValue__Unmanaged(out nint counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	private static void* CreateCounterValue_Injected(out nint counterPtr, ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	public static nint CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	internal static nint CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	private static nint CreateMarker_Injected(ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	public static void EndSample(nint markerPtr) { }

	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }

	internal static nint GetOrCreateMemLabel(string areaName, string objectName) { }

	internal static nint GetOrCreateMemLabel__Unmanaged(byte* areaName, int areaNameLen, byte* objectName, int objectNameLen) { }

	private static nint GetOrCreateMemLabel_Injected(ref ManagedSpanWrapper areaName, ref ManagedSpanWrapper objectName) { }

	internal static void SetMarkerMetadata__Unmanaged(nint markerPtr, int index, byte* name, int nameLen, byte type, byte unit) { }

	internal static string Utf8ToString(byte* chars, int charsLen) { }

}

