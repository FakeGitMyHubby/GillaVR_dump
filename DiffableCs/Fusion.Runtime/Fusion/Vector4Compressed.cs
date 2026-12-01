namespace Fusion;

public struct Vector4Compressed : T, IProperty<Rotate>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_Y_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_Y_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_Z_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_Z_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_W_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_W_ENCODED = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int xEncoded; //Field offset: 0x0
	public int yEncoded; //Field offset: 0x4
	public int zEncoded; //Field offset: 0x8
	public int wEncoded; //Field offset: 0xC

	public float W
	{
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public float X
	{
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public float Y
	{
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public float Z
	{
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public bool Equals(Vector4Compressed other) { }

	public override bool Equals(object obj) { }

	public float get_W() { }

	public float get_X() { }

	public float get_Y() { }

	public float get_Z() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Vector4Compressed left, Vector4Compressed right) { }

	public static Vector4Compressed op_Implicit(Vector4 v) { }

	public static Vector4 op_Implicit(Vector4Compressed q) { }

	public static bool op_Inequality(Vector4Compressed left, Vector4Compressed right) { }

	public void set_W(float value) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

	public void set_Z(float value) { }

}

