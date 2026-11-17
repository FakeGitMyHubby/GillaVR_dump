namespace UnityEngine.InputSystem.Utilities;

[DefaultMember("Item")]
internal struct Substring : Action<float[]>, T
{
	private readonly string m_String; //Field offset: 0x0
	private readonly int m_Index; //Field offset: 0x8
	private readonly int m_Length; //Field offset: 0xC

	public int index
	{
		 get { } //Length: 8
	}

	public bool isEmpty
	{
		 get { } //Length: 16
	}

	public char Item
	{
		 get { } //Length: 128
	}

	public int length
	{
		 get { } //Length: 8
	}

	public Substring(string str) { }

	public Substring(string str, int index, int length) { }

	public Substring(string str, int index) { }

	public static int Compare(Substring left, Substring right, StringComparison comparison) { }

	public int CompareTo(Substring other) { }

	public override bool Equals(object obj) { }

	public bool Equals(string other) { }

	public bool Equals(Substring other) { }

	public bool Equals(InternedString other) { }

	public int get_index() { }

	public bool get_isEmpty() { }

	public char get_Item(int index) { }

	public int get_length() { }

	public override int GetHashCode() { }

	public static bool op_Equality(Substring a, Substring b) { }

	public static bool op_Equality(Substring a, InternedString b) { }

	public static bool op_Equality(InternedString a, Substring b) { }

	public static Substring op_Implicit(string s) { }

	public static bool op_Inequality(Substring a, Substring b) { }

	public static bool op_Inequality(Substring a, InternedString b) { }

	public static bool op_Inequality(InternedString a, Substring b) { }

	public bool StartsWith(string str) { }

	public string Substr(int index = null, int length = null) { }

	public override string ToString() { }

}

