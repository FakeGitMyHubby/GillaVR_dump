namespace Fusion;

public struct NetworkString`1 : IReadOnlyDictionary<TKey, TValue>, T, IReadOnlyList<TValue>, T, IReadOnlyList<IMatchmakingCallbacks>, T
{
	internal int _length; //Field offset: 0x0
	internal TOtherSize _data; //Field offset: 0x0

	public int Capacity
	{
		 get { } //Length: 8
	}

	private ReadOnlySpan<uint> DataSpan
	{
		 get { } //Length: 144
	}

	private Span<uint> DataSpanMut
	{
		 get { } //Length: 6924
	}

	public uint Item
	{
		 get { } //Length: 148
	}

	public int Length
	{
		 get { } //Length: 8
	}

	private int SafeLength
	{
		 get { } //Length: 188
	}

	public string Value
	{
		 get { } //Length: 72
		 set { } //Length: 72
	}

	public NetworkString`1(string value) { }

	public NetworkString`1(int length, uint[] data) { }

	public void Assign(string value) { }

	public int Compare(ref NetworkString<TOtherSize> other) { }

	public int Compare(NetworkString<TOtherSize> other) { }

	public int Compare(ref NetworkString<TOtherSize> s) { }

	public int Compare(NetworkString<TOtherSize> s) { }

	public int Compare(string s) { }

	public bool Contains(NetworkString<TOtherSize> str) { }

	public bool Contains(string str) { }

	public bool Contains(uint codePoint) { }

	public bool Contains(char c) { }

	public bool Contains(ref NetworkString<TOtherSize> str) { }

	public bool EndsWith(ref NetworkString<TOtherSize> other) { }

	public bool EndsWith(string s) { }

	public bool Equals(string s) { }

	public override bool Equals(object obj) { }

	public bool Equals(NetworkString<TOtherSize> other) { }

	public bool Equals(ref NetworkString<TOtherSize> other) { }

	public bool Equals(NetworkString<TOtherSize> other) { }

	public bool Equals(ref NetworkString<TOtherSize> other) { }

	private void Fusion.IReadOnlySpanAssignable.Set(ReadOnlySpan<uint> values) { }

	public bool Get(ref string cache) { }

	public int get_Capacity() { }

	private ReadOnlySpan<uint> get_DataSpan() { }

	private Span<uint> get_DataSpanMut() { }

	public uint get_Item(int index) { }

	public int get_Length() { }

	private int get_SafeLength() { }

	public string get_Value() { }

	public int GetCharCount() { }

	public CharEnumerator GetEnumerator() { }

	public override int GetHashCode() { }

	public int IndexOf(ref NetworkString<TOtherSize> str, int startIndex, int count) { }

	public int IndexOf(NetworkString<T> str, int startIndex = null) { }

	public int IndexOf(char c, int startIndex = null) { }

	public int IndexOf(char c, int startIndex, int count) { }

	public int IndexOf(string str, int startIndex = null) { }

	public int IndexOf(NetworkString<TOtherSize> str, int startIndex, int count) { }

	public int IndexOf(uint codePoint, int startIndex = null) { }

	public int IndexOf(uint codePoint, int startIndex, int count) { }

	public int IndexOf(ref NetworkString<TOtherSize> str, int startIndex = null) { }

	public int IndexOf(string str, int startIndex, int count) { }

	public static bool op_Equality(string a, NetworkString<TOtherSize> b) { }

	public static bool op_Equality(NetworkString<TOtherSize> a, NetworkString<TOtherSize> b) { }

	public static bool op_Equality(NetworkString<TOtherSize> a, string b) { }

	public static string op_Explicit(NetworkString<TOtherSize> str) { }

	public static NetworkString<TOtherSize> op_Implicit(string str) { }

	public static bool op_Inequality(NetworkString<TOtherSize> a, NetworkString<TOtherSize> b) { }

	public static bool op_Inequality(NetworkString<TOtherSize> a, string b) { }

	public static bool op_Inequality(string a, NetworkString<TOtherSize> b) { }

	private int SafeIndex(int index) { }

	public bool Set(string value) { }

	public void set_Value(string value) { }

	public bool StartsWith(string s) { }

	public bool StartsWith(ref NetworkString<TOtherSize> other) { }

	public NetworkString<TOtherSize> Substring(int startIndex) { }

	public NetworkString<TOtherSize> Substring(int startIndex, int length) { }

	private IEnumerator<char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NetworkString<TOtherSize> ToLower() { }

	public override string ToString() { }

	public NetworkString<TOtherSize> ToUpper() { }

}

