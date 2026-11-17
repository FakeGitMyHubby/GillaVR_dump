namespace Unity.Profiling.LowLevel.Unsafe;

[IgnoredByDeepProfiler]
[NativeHeader("Runtime/Profiler/ScriptBindings/ProfilerUnsafeUtility.bindings.h")]
[UsedByNativeCode]
public static class ProfilerUnsafeUtility
{

	[NativeMethod(IsThreadSafe = True)]
	public static void BeginSample(nint markerPtr) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static ushort CreateCategory(string name, ProfilerCategoryColor colorIndex) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static ushort CreateCategory__Unmanaged(byte* name, int nameLen, ProfilerCategoryColor colorIndex) { }

	private static ushort CreateCategory_Injected(ref ManagedSpanWrapper name, ProfilerCategoryColor colorIndex) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void* CreateCounterValue(out nint counterPtr, string name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void* CreateCounterValue__Unmanaged(out nint counterPtr, byte* name, int nameLen, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	private static void* CreateCounterValue_Injected(out nint counterPtr, ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, byte dataType, byte dataUnit, int dataSize, ProfilerCounterOptions counterOptions) { }

	[NativeMethod(IsThreadSafe = True)]
	public static nint CreateMarker(string name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static nint CreateMarker__Unmanaged(byte* name, int nameLen, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	private static nint CreateMarker_Injected(ref ManagedSpanWrapper name, ushort categoryId, MarkerFlags flags, int metadataCount) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void EndSample(nint markerPtr) { }

	[NativeMethod(IsThreadSafe = True)]
	public static ProfilerCategoryDescription GetCategoryDescription(ushort categoryId) { }

	private static void GetCategoryDescription_Injected(ushort categoryId, out ProfilerCategoryDescription ret) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[NativeMethod(IsThreadSafe = True)]
	internal static nint GetOrCreateMemLabel(string areaName, string objectName) { }

	[NativeConditional("ENABLE_MEM_PROFILER")]
	[NativeMethod(IsThreadSafe = True)]
	internal static nint GetOrCreateMemLabel__Unmanaged(byte* areaName, int areaNameLen, byte* objectName, int objectNameLen) { }

	private static nint GetOrCreateMemLabel_Injected(ref ManagedSpanWrapper areaName, ref ManagedSpanWrapper objectName) { }

	[NativeMethod(IsThreadSafe = True)]
	internal static void SetMarkerMetadata__Unmanaged(nint markerPtr, int index, byte* name, int nameLen, byte type, byte unit) { }

	internal static string Utf8ToString(byte* chars, int charsLen) { }

}

