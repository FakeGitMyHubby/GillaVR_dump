namespace Fusion;

[NetworkStructWeaved(1)]
public struct SceneRef : T, Action<PressKey>
{
	[Obsolete("Use FLAG_PATH")]
	public const uint FLAG_ADDRESSABLE = null; //Field offset: 0x0
	public const uint FLAG_PATH = null; //Field offset: 0x0
	public const int SIZE = null; //Field offset: 0x0
	public const int WORD_COUNT = null; //Field offset: 0x0
	internal const int BYTE_OF_RAW_VALUE = null; //Field offset: 0x0
	internal const int BYTE_COUNT_OF_RAW_VALUE = null; //Field offset: 0x0
	private const uint __STATIC_ASSERT_ENSURE_PERFECT_FIT = null; //Field offset: 0x0
	public uint RawValue; //Field offset: 0x0

	[IgnoreDataMember]
	public int AsIndex
	{
		[IsReadOnly]
		 get { } //Length: 136
	}

	[IgnoreDataMember]
	public uint AsPathHash
	{
		[IsReadOnly]
		 get { } //Length: 136
	}

	public bool IsIndex
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 16
	}

	public static SceneRef None
	{
		 get { } //Length: 8
	}

	[IsReadOnly]
	public bool Equals(SceneRef other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	public static SceneRef FromIndex(int index) { }

	public static SceneRef FromPath(string path) { }

	public static SceneRef FromRaw(uint rawValue) { }

	[IsReadOnly]
	public int get_AsIndex() { }

	[IsReadOnly]
	public uint get_AsPathHash() { }

	[IsReadOnly]
	public bool get_IsIndex() { }

	[IsReadOnly]
	public bool get_IsValid() { }

	public static SceneRef get_None() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public bool IsPath(string path) { }

	public static bool op_Equality(SceneRef a, SceneRef b) { }

	public static bool op_Inequality(SceneRef a, SceneRef b) { }

	public static SceneRef Parse(string str) { }

	[IsReadOnly]
	public override string ToString() { }

	[IsReadOnly]
	public string ToString(bool brackets, bool prefix) { }

}

