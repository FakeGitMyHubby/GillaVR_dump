namespace UnityEngine.Rendering;

[Extension]
internal static class GPUResidentUtils
{

	[Extension]
	public static NativeArray<T> AsNativeArray(UnsafeList<T> list) { }

	[Extension]
	public static UnsafeBitArray AsUnsafeBitArray(in NativeBitArray section) { }

	[Extension]
	public static UnsafeList<T> AsUnsafeList(NativeArray<T> array) { }

	[Extension]
	public static UnsafeList<T> AsUnsafeListReadOnly(NativeArray<T> array) { }

	[Extension]
	public static UnsafeList<UntypedUnsafeList> AsUntypedUnsafeList(UnsafeList<UnsafeList<T>> list) { }

	[Extension]
	public static T ElementAt(NativeArray<T> array, int index) { }

	[Extension]
	public static T ElementAtRW(NativeArray<T> array, int index) { }

	[Extension]
	public static T GetRef(NativeReference<T> reference) { }

	[Extension]
	public static T GetRefRO(NativeReference<T> reference) { }

	[Extension]
	public static bool HasAnyBit(MeshRendererComponentMask mask, MeshRendererComponentMask bits) { }

	[Extension]
	public static bool HasAnyBit(LODGroupComponentMask mask, LODGroupComponentMask bits) { }

	[Extension]
	public static void RunBatchParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static void RunBatchParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static void RunParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	[Extension]
	public static void RunParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}

