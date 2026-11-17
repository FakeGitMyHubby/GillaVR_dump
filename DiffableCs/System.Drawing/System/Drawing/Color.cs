namespace System.Drawing;

[DebuggerDisplay("{NameAndARGBValue}")]
[IsReadOnly]
public struct Color : IEquatable<T>
{
	private readonly string name; //Field offset: 0x0
	private readonly long value; //Field offset: 0x8
	private readonly short knownColor; //Field offset: 0x10
	private readonly short state; //Field offset: 0x12

	public byte A
	{
		 get { } //Length: 20
	}

	public byte B
	{
		 get { } //Length: 16
	}

	public byte G
	{
		 get { } //Length: 20
	}

	public bool IsKnownColor
	{
		 get { } //Length: 12
	}

	public string Name
	{
		 get { } //Length: 140
	}

	public byte R
	{
		 get { } //Length: 20
	}

	private long Value
	{
		 get { } //Length: 52
	}

	public override bool Equals(object obj) { }

	public bool Equals(Color other) { }

	public byte get_A() { }

	public byte get_B() { }

	public byte get_G() { }

	public bool get_IsKnownColor() { }

	public string get_Name() { }

	public byte get_R() { }

	private long get_Value() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Color left, Color right) { }

	public override string ToString() { }

}

