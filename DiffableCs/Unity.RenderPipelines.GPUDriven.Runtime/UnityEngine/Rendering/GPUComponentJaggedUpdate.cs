namespace UnityEngine.Rendering;

internal struct GPUComponentJaggedUpdate : IEnumerable<T>
{
	private JaggedSpan<byte> m_Data; //Field offset: 0x0
	private GPUComponent m_Component; //Field offset: 0x20

	public JaggedSpan<byte> Data
	{
		 get { } //Length: 12
	}

	public int PropertyID
	{
		 get { } //Length: 8
	}

	public int StrideInBytes
	{
		 get { } //Length: 8
	}

	public GPUComponentJaggedUpdate(int initialCapacity, Allocator allocator, GPUComponent component) { }

	public void Append(in GPUComponentUpdate section) { }

	public void Dispose() { }

	public JaggedSpan<byte> get_Data() { }

	public int get_PropertyID() { }

	public int get_StrideInBytes() { }

}

