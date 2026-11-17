namespace Fusion;

[NetworkStructWeaved(3)]
public struct Vector3Compressed : Action<ListEventHubFunctionsResult>, T
{
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_X_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_Y_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_Y_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_OF_Z_ENCODED = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_Z_ENCODED = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public int xEncoded; //Field offset: 0x0
	public int yEncoded; //Field offset: 0x4
	public int zEncoded; //Field offset: 0x8

	public float X
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public float Y
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 144
	}

	public float Z
	{
		[IsReadOnly]
		 get { } //Length: 96
		 set { } //Length: 144
	}

	[IsReadOnly]
	public bool Equals(Vector3Compressed other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public float get_X() { }

	[IsReadOnly]
	public float get_Y() { }

	[IsReadOnly]
	public float get_Z() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public static bool op_Equality(Vector3Compressed left, Vector3Compressed right) { }

	public static Vector3Compressed op_Implicit(Vector3 v) { }

	public static Vector3 op_Implicit(Vector3Compressed q) { }

	public static Vector3Compressed op_Implicit(Vector2 v) { }

	public static Vector2 op_Implicit(Vector3Compressed q) { }

	public static bool op_Inequality(Vector3Compressed left, Vector3Compressed right) { }

	public void set_X(float value) { }

	public void set_Y(float value) { }

	public void set_Z(float value) { }

}

