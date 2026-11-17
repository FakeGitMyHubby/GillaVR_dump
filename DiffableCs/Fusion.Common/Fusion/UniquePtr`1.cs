namespace Fusion;

[IsReadOnly]
public struct UniquePtr`1
{
	public readonly T* Pointer; //Field offset: 0x0

	public UniquePtr`1(T* ptr) { }

	public static bool op_Implicit(UniquePtr<T> ptr) { }

}

