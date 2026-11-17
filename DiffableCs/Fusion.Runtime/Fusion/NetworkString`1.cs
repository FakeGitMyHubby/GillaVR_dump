namespace Fusion;

[DebuggerDisplay("{Value}")]
[DefaultMember("Item")]
[NetworkStructWeaved(1, True)]
public struct NetworkString`1 : T, Action<OpenXRLoaderBase>, T, Action<OperationResponse>, T, Action<OperationResponse>
{
	[SerializeField]
	internal int _length; //Field offset: 0x0
	[SerializeField]
	internal TSize _data; //Field offset: 0x0

	public int Capacity
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	private ReadOnlySpan<uint> DataSpan
	{
		[IsReadOnly]
		 get { } //Length: 144
	}

	private Span<uint> DataSpanMut
	{
		 get { } //Length: 124
	}

	public uint Item
	{
		 get { } //Length: 148
	}

	public int Length
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	private int SafeLength
	{
		[IsReadOnly]
		 get { } //Length: 188
	}

	public string Value
	{
		[IsReadOnly]
		 get { } //Length: 72
		 set { } //Length: 72
	}

	public NetworkString`1(string value) { }

	public NetworkString`1(int length, uint[] data) { }

	public void Assign(string value) { }

	[IsReadOnly]
	public int Compare(ref NetworkString<TOtherSize> other) { }

	[IsReadOnly]
	public int Compare(NetworkString<TOtherSize> other) { }

	[IsReadOnly]
	public int Compare(ref NetworkString<TSize> s) { }

	[IsReadOnly]
	public int Compare(NetworkString<TSize> s) { }

	[IsReadOnly]
	public int Compare(string s) { }

	public bool Contains(NetworkString<TOtherSize> str) { }

	public bool Contains(string str) { }

	public bool Contains(uint codePoint) { }

	public bool Contains(char c) { }

	public bool Contains(ref NetworkString<TOtherSize> str) { }

	public bool EndsWith(ref NetworkString<TOtherSize> other) { }

	public bool EndsWith(string s) { }

	[IsReadOnly]
	public bool Equals(string s) { }

	[CanMutate]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool Equals(NetworkString<TSize> other) { }

	[IsReadOnly]
	public bool Equals(ref NetworkString<TSize> other) { }

	[IsReadOnly]
	public bool Equals(NetworkString<TOtherSize> other) { }

	[IsReadOnly]
	public bool Equals(ref NetworkString<TOtherSize> other) { }

	private void Fusion.IReadOnlySpanAssignable.Set(ReadOnlySpan<uint> values) { }

	[IsReadOnly]
	public bool Get(ref string cache) { }

	[IsReadOnly]
	public int get_Capacity() { }

	[IsReadOnly]
	private ReadOnlySpan<uint> get_DataSpan() { }

	private Span<uint> get_DataSpanMut() { }

	public uint get_Item(int index) { }

	[IsReadOnly]
	public int get_Length() { }

	[IsReadOnly]
	private int get_SafeLength() { }

	[IsReadOnly]
	public string get_Value() { }

	public int GetCharCount() { }

	public CharEnumerator GetEnumerator() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	public int IndexOf(ref NetworkString<TOtherSize> str, int startIndex, int count) { }

	public int IndexOf(NetworkString<TOtherSize> str, int startIndex = null) { }

	public int IndexOf(char c, int startIndex = null) { }

	public int IndexOf(char c, int startIndex, int count) { }

	public int IndexOf(string str, int startIndex = null) { }

	public int IndexOf(NetworkString<TOtherSize> str, int startIndex, int count) { }

	public int IndexOf(uint codePoint, int startIndex = null) { }

	public int IndexOf(uint codePoint, int startIndex, int count) { }

	public int IndexOf(ref NetworkString<TOtherSize> str, int startIndex = null) { }

	public int IndexOf(string str, int startIndex, int count) { }

	public static bool op_Equality(string a, NetworkString<TSize> b) { }

	public static bool op_Equality(NetworkString<TSize> a, NetworkString<TSize> b) { }

	public static bool op_Equality(NetworkString<TSize> a, string b) { }

	public static string op_Explicit(NetworkString<TSize> str) { }

	public static NetworkString<TSize> op_Implicit(string str) { }

	public static bool op_Inequality(NetworkString<TSize> a, NetworkString<TSize> b) { }

	public static bool op_Inequality(NetworkString<TSize> a, string b) { }

	public static bool op_Inequality(string a, NetworkString<TSize> b) { }

	private int SafeIndex(int index) { }

	public bool Set(string value) { }

	public void set_Value(string value) { }

	public bool StartsWith(string s) { }

	public bool StartsWith(ref NetworkString<TOtherSize> other) { }

	public NetworkString<TSize> Substring(int startIndex) { }

	public NetworkString<TSize> Substring(int startIndex, int length) { }

	private IEnumerator<char> System.Collections.Generic.IEnumerable<System.Char>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	public NetworkString<TSize> ToLower() { }

	[IsReadOnly]
	public override string ToString() { }

	public NetworkString<TSize> ToUpper() { }

}

