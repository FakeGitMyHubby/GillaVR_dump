namespace UnityEngine.Rendering;

[BurstCompile(DisableSafetyChecks = True, OptimizeFor = 1)]
internal static class NativeHandleAllocatorBurst
{

	public static void TrimLength(NativeHandleAllocator* allocator) { }

}

