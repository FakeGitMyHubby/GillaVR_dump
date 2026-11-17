//Type is in global namespace

public struct PieceKey : TValue
{
	public const byte Half = null; //Field offset: 0x0
	public const byte Part = null; //Field offset: 0x0
	public const byte Sawn = null; //Field offset: 0x0
	public const byte SawnBody = null; //Field offset: 0x0
	public byte kind; //Field offset: 0x0
	public byte part; //Field offset: 0x1
	public int id; //Field offset: 0x4
	public int path; //Field offset: 0x8

	public int Depth
	{
		 get { } //Length: 48
	}

	public bool Valid
	{
		 get { } //Length: 44
	}

	public PieceKey(byte kind, int id, byte part, int path) { }

	public PieceKey Child(int side) { }

	public bool Equals(PieceKey o) { }

	public override bool Equals(object o) { }

	public int get_Depth() { }

	public bool get_Valid() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

