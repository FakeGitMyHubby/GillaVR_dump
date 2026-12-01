namespace Fusion;

public struct SceneRef : IReadOnlyList<JsonSchemaNode>, T
{
	public const uint FLAG_ADDRESSABLE = null; //Field offset: 0x0
	public const uint FLAG_PATH = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public uint RawValue; //Field offset: 0x0

	public int AsIndex
	{
		 get { } //Length: 136
	}

	public uint AsPathHash
	{
		 get { } //Length: 136
	}

	public bool IsIndex
	{
		 get { } //Length: 16
	}

	public bool IsValid
	{
		 get { } //Length: 16
	}

	public static SceneRef None
	{
		 get { } //Length: 8
	}

	public bool Equals(SceneRef other) { }

	public override bool Equals(object obj) { }

	public static SceneRef FromIndex(int index) { }

	public static SceneRef FromPath(string path) { }

	public static SceneRef FromRaw(uint rawValue) { }

	public int get_AsIndex() { }

	public uint get_AsPathHash() { }

	public bool get_IsIndex() { }

	public bool get_IsValid() { }

	public static SceneRef get_None() { }

	public override int GetHashCode() { }

	public bool IsPath(string path) { }

	public static bool op_Equality(SceneRef a, SceneRef b) { }

	public static bool op_Inequality(SceneRef a, SceneRef b) { }

	public static SceneRef Parse(string str) { }

	public override string ToString() { }

	public string ToString(bool brackets, bool prefix) { }

}

