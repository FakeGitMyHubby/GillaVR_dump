namespace UnityEngine.Bindings;

[NativeHeader("Runtime/Scripting/Marshalling/BindingsAllocator.h")]
[StaticAccessor("Marshalling::BindingsAllocator", 2)]
[VisibleToOtherModules]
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


	[NativeMethod(IsThreadSafe = True)]
	public static void Free(void* ptr) { }

	[NativeMethod(IsThreadSafe = True)]
	public static void FreeNativeOwnedMemory(void* ptr) { }

	public static void* GetNativeOwnedDataPointer(void* ptr) { }

}

