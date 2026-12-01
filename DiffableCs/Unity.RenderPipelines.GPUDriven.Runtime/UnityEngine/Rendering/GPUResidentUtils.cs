namespace UnityEngine.Rendering;

internal static class GPUResidentUtils
{

	public static NativeArray<T> AsNativeArray(UnsafeList<T> list) { }

	public static UnsafeBitArray AsUnsafeBitArray(in NativeBitArray section) { }

	public static UnsafeList<T> AsUnsafeList(NativeArray<T> array) { }

	public static UnsafeList<T> AsUnsafeListReadOnly(NativeArray<T> array) { }

	public static UnsafeList<UntypedUnsafeList> AsUntypedUnsafeList(UnsafeList<UnsafeList<T>> list) { }

	public static T ElementAt(NativeArray<T> array, int index) { }

	public static T ElementAtRW(NativeArray<T> array, int index) { }

	public static T GetRef(NativeReference<T> reference) { }

	public static T GetRefRO(NativeReference<T> reference) { }

	public static bool HasAnyBit(MeshRendererComponentMask mask, MeshRendererComponentMask bits) { }

	public static bool HasAnyBit(LODGroupComponentMask mask, LODGroupComponentMask bits) { }

	public static void RunBatchParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	public static void RunBatchParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	public static void RunParallel(T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

	public static void RunParallelByRef(ref T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = null) { }

}

