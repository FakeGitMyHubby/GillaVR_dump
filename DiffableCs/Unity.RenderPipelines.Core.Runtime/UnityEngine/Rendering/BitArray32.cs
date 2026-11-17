namespace UnityEngine.Rendering;

[DebuggerDisplay("{this.GetType().Name} {humanizedData}")]
[DefaultMember("Item")]
public struct BitArray32 : T9
{
	[SerializeField]
	private uint data; //Field offset: 0x0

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

	private string humanizedVersion
	{
		 get { } //Length: 96
	}

	public bool Item
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public BitArray32(IEnumerable<uint> bitIndexTrue) { }

	public BitArray32(uint initValue) { }

	public IBitArray BitAnd(IBitArray other) { }

	public IBitArray BitNot() { }

	public IBitArray BitOr(IBitArray other) { }

	public override bool Equals(object obj) { }

	public bool get_allFalse() { }

	public bool get_allTrue() { }

	public uint get_capacity() { }

	public string get_humanizedData() { }

	private string get_humanizedVersion() { }

	public bool get_Item(uint index) { }

	public override int GetHashCode() { }

	public static BitArray32 op_BitwiseAnd(BitArray32 a, BitArray32 b) { }

	public static BitArray32 op_BitwiseOr(BitArray32 a, BitArray32 b) { }

	public static bool op_Equality(BitArray32 a, BitArray32 b) { }

	public static bool op_Inequality(BitArray32 a, BitArray32 b) { }

	public static BitArray32 op_OnesComplement(BitArray32 a) { }

	public void set_Item(uint index, bool value) { }

}

