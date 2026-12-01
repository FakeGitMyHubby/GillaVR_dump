namespace Mono;

internal struct SafeGPtrArrayHandle : Func<Task<Task[]>, object, TArg1>
{
	private RuntimeGPtrArrayHandle handle; //Field offset: 0x0

	internal nint Item
	{
		 get { } //Length: 4
	}

	internal int Length
	{
		 get { } //Length: 24
	}

	internal SafeGPtrArrayHandle(nint ptr) { }

	public void Dispose() { }

	internal nint get_Item(int i) { }

	internal int get_Length() { }

}

