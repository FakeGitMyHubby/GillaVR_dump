namespace System.Xml;

internal class PrefixHandle
{
	private static string[] prefixStrings; //Field offset: 0x0
	private static byte[] prefixBuffer; //Field offset: 0x8
	private XmlBufferReader bufferReader; //Field offset: 0x10
	private PrefixHandleType type; //Field offset: 0x18
	private int offset; //Field offset: 0x1C
	private int length; //Field offset: 0x20

	public bool IsEmpty
	{
		 get { } //Length: 16
	}

	public bool IsXml
	{
		 get { } //Length: 156
	}

	public bool IsXmlns
	{
		 get { } //Length: 212
	}

	private static PrefixHandle() { }

	public PrefixHandle(XmlBufferReader bufferReader) { }

	public int CompareTo(PrefixHandle that) { }

	public override bool Equals(object obj) { }

	private bool Equals2(XmlDictionaryString prefix2) { }

	private bool Equals2(string prefix2) { }

	private bool Equals2(PrefixHandle prefix2) { }

	public bool get_IsEmpty() { }

	public bool get_IsXml() { }

	public bool get_IsXmlns() { }

	public static PrefixHandleType GetAlphaPrefix(int index) { }

	public override int GetHashCode() { }

	public byte[] GetString(out int offset, out int length) { }

	public string GetString() { }

	public string GetString(XmlNameTable nameTable) { }

	public static byte[] GetString(PrefixHandleType type, out int offset, out int length) { }

	public static string GetString(PrefixHandleType type) { }

	public static bool op_Equality(PrefixHandle prefix1, string prefix2) { }

	public static bool op_Equality(PrefixHandle prefix1, XmlDictionaryString prefix2) { }

	public static bool op_Equality(PrefixHandle prefix1, PrefixHandle prefix2) { }

	public void SetValue(PrefixHandleType type) { }

	public void SetValue(int offset, int length) { }

	public override string ToString() { }

	public bool TryGetShortPrefix(out PrefixHandleType type) { }

}

