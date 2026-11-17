namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
public struct BitArray8 : T9
{
	[SerializeField]
	private byte data; //Field offset: 0x0

	public bool allFalse
	{
		 get { } //Length: 16
	}

	public bool allTrue
	{
		 get { } //Length: 16
	}

	public uint capacity
	{
		 get { } //Length: 8
	}

	public string humanizedData
	{
		 get { } //Length: 248
	}

	public bool Item
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public BitArray8(byte initValue) { }

	public BitArray8(IEnumerable<uint> bitIndexTrue) { }

	public IBitArray BitAnd(IBitArray other) { }

	public IBitArray BitNot() { }

	public IBitArray BitOr(IBitArray other) { }

	public override bool Equals(object obj) { }

	public bool get_allFalse() { }

	public bool get_allTrue() { }

	public uint get_capacity() { }

	public string get_humanizedData() { }

	public bool get_Item(uint index) { }

	public override int GetHashCode() { }

	public static BitArray8 op_BitwiseAnd(BitArray8 a, BitArray8 b) { }

	public static BitArray8 op_BitwiseOr(BitArray8 a, BitArray8 b) { }

	public static bool op_Equality(BitArray8 a, BitArray8 b) { }

	public static bool op_Inequality(BitArray8 a, BitArray8 b) { }

	public static BitArray8 op_OnesComplement(BitArray8 a) { }

	public void set_Item(uint index, bool value) { }

}

