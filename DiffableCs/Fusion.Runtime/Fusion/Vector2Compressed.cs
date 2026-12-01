namespace Fusion;

public struct Vector2Compressed : T, IProperty<MaterialDefinition>
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_Y_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_Y_ENCODED = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int xEncoded; //Field offset: 0x0
	public int yEncoded; //Field offset: 0x4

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

	public bool Equals(Vector2Compressed other) { }

	public override bool Equals(object obj) { }

	public float get_X() { }

	public float get_Y() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Vector2Compressed left, Vector2Compressed right) { }

	public static Vector2Compressed op_Implicit(Vector2 v) { }

	public static Vector2 op_Implicit(Vector2Compressed q) { }

	public static bool op_Inequality(Vector2Compressed left, Vector2Compressed right) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

}

