namespace Fusion;

[IsReadOnly]
public struct UniquePtr
{
	public readonly void* Pointer; //Field offset: 0x0
	public readonly uint TypeId; //Field offset: 0x8

	public UniquePtr(void* ptr, uint typeId) { }

	public static void FreeNative(ref UniquePtr memory) { }

	public static void FreeNative(ref UniquePtr<T> memory) { }

	[Obsolete("Should not be used directly. Generator should create a type-specific method")]
	public static UniquePtr MakeUniquePtr(ref T* ptr) { }

	public static UniquePtr<T> MakeUniquePtrT(ref T* ptr) { }

	public static UniquePtr MoveUniquePtr(ref UniquePtr ptr) { }

	public static UniquePtr<T> MoveUniquePtr(ref UniquePtr<T> ptr) { }

	public static bool op_Implicit(UniquePtr ptr) { }

	[Obsolete("Should not be used directly. Generator should create a type-specific method")]
	public static bool ReleaseUniquePtr(ref UniquePtr ptr, out T* result) { }

	public static bool ReleaseUniquePtr(ref UniquePtr<T> ptr, out T* result) { }

}

