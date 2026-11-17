namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
public struct BitArray16 : T
{
	[SerializeField]
	private ushort data; //Field offset: 0x0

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
		 get { } //Length: 368
	}

	public bool Item
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public BitArray16(ushort initValue) { }

	public BitArray16(IEnumerable<uint> bitIndexTrue) { }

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

	public static BitArray16 op_BitwiseAnd(BitArray16 a, BitArray16 b) { }

	public static BitArray16 op_BitwiseOr(BitArray16 a, BitArray16 b) { }

	public static bool op_Equality(BitArray16 a, BitArray16 b) { }

	public static bool op_Inequality(BitArray16 a, BitArray16 b) { }

	public static BitArray16 op_OnesComplement(BitArray16 a) { }

	public void set_Item(uint index, bool value) { }

}

