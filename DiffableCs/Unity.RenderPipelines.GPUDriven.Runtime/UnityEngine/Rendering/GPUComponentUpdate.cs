namespace UnityEngine.Rendering;

internal struct GPUComponentUpdate
{
	private UnsafeList<byte> m_Data; //Field offset: 0x0
	private GPUComponent m_Component; //Field offset: 0x18

	public GPUComponent Component
	{
		 get { } //Length: 8
	}

	public NativeArray<byte> Data
	{
		 get { } //Length: 100
	}

	public int PropertyID
	{
		 get { } //Length: 8
	}

	public int StrideInBytes
	{
		 get { } //Length: 8
	}

	public GPUComponentUpdate(GPUComponent component, NativeArray<byte> data) { }

	public static GPUComponentUpdate FromArray(GPUComponent component, NativeArray<T> data) { }

	public GPUComponent get_Component() { }

	public NativeArray<byte> get_Data() { }

	public int get_PropertyID() { }

	public int get_StrideInBytes() { }

}

