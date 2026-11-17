namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
public struct BitArray256 : T
{
	[SerializeField]
	private ulong data1; //Field offset: 0x0
	[SerializeField]
	private ulong data2; //Field offset: 0x8
	[SerializeField]
	private ulong data3; //Field offset: 0x10
	[SerializeField]
	private ulong data4; //Field offset: 0x18

	public bool allFalse
	{
		 get { } //Length: 48
	}

	public bool allTrue
	{
		 get { } //Length: 60
	}

	public uint capacity
	{
		 get { } //Length: 8
	}

	public string humanizedData
	{
		 get { } //Length: 768
	}

	public bool Item
	{
		 get { } //Length: 68
		 set { } //Length: 32
	}

	public BitArray256(ulong initValue1, ulong initValue2, ulong initValue3, ulong initValue4) { }

	public BitArray256(IEnumerable<uint> bitIndexTrue) { }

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

	public static BitArray256 op_BitwiseAnd(BitArray256 a, BitArray256 b) { }

	public static BitArray256 op_BitwiseOr(BitArray256 a, BitArray256 b) { }

	public static bool op_Equality(BitArray256 a, BitArray256 b) { }

	public static bool op_Inequality(BitArray256 a, BitArray256 b) { }

	public static BitArray256 op_OnesComplement(BitArray256 a) { }

	public void set_Item(uint index, bool value) { }

}

