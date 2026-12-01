namespace UnityEngine.Bindings;

internal static class BindingsAllocator
{
	internal enum DataOwner : int
	{
		PinnedBuffer = null,
		TempAllocated = null,
		TempAllocatedCleanupRequired = null,
		ExternallyOwned = null,
		NativeOwnedMemory = null,
		Empty = null,
		Null = null,
		OutNullCollection = null,
		OutWithSize = null,
		OutWithCapacity = null,
	}


	public static void Free(void* ptr) { }

	public static void FreeNativeOwnedMemory(void* ptr) { }

	public static void* GetNativeOwnedDataPointer(void* ptr) { }

}

