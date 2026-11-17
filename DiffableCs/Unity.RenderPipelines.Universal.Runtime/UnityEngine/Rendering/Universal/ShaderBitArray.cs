namespace UnityEngine.Rendering.Universal;

[DefaultMember("Item")]
internal struct ShaderBitArray
{
	private const int k_BitsPerElement = null; //Field offset: 0x0
	private const int k_ElementShift = null; //Field offset: 0x0
	private const int k_ElementMask = null; //Field offset: 0x0
	private float[] m_Data; //Field offset: 0x0

	public int bitCapacity
	{
		 get { } //Length: 28
	}

	public float[] data
	{
		 get { } //Length: 8
	}

	public int elemLength
	{
		 get { } //Length: 24
	}

	public bool Item
	{
		 get { } //Length: 44
		 set { } //Length: 64
	}

	public void Clear() { }

	public int get_bitCapacity() { }

	public float[] get_data() { }

	public int get_elemLength() { }

	public bool get_Item(int index) { }

	private void GetElementIndexAndBitOffset(int index, out int elemIndex, out int bitOffset) { }

	public void Resize(int bitCount) { }

	public void set_Item(int index, bool value) { }

	public override string ToString() { }

}

