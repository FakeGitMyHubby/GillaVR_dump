namespace Unity.Burst;

[IsReadOnly]
public struct FunctionPointer`1 : IElementReaderWriter<TValueType>
{
	[NativeDisableUnsafePtrRestriction]
	private readonly nint _ptr; //Field offset: 0x0

	public T Invoke
	{
		 get { } //Length: 128
	}

	public bool IsCreated
	{
		 get { } //Length: 16
	}

	public nint Value
	{
		 get { } //Length: 8
	}

	public FunctionPointer`1(nint ptr) { }

	[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
	private void CheckIsCreated() { }

	public T get_Invoke() { }

	public bool get_IsCreated() { }

	public nint get_Value() { }

	private IFunctionPointer Unity.Burst.IFunctionPointer.FromIntPtr(nint ptr) { }

}

