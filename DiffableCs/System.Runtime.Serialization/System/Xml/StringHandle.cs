namespace System.Xml;

internal class StringHandle
{
	private static string[] constStrings; //Field offset: 0x0
	private XmlBufferReader bufferReader; //Field offset: 0x10
	private StringHandleType type; //Field offset: 0x18
	private int key; //Field offset: 0x1C
	private int offset; //Field offset: 0x20
	private int length; //Field offset: 0x24

	public bool IsEmpty
	{
		 get { } //Length: 52
	}

	private static StringHandle() { }

	public StringHandle(XmlBufferReader bufferReader) { }

	public int CompareTo(StringHandle that) { }

	public override bool Equals(object obj) { }

	private bool Equals2(string s2) { }

	private bool Equals2(StringHandle s2) { }

	private bool Equals2(int offset2, int length2, XmlBufferReader bufferReader2) { }

	private bool Equals2(int key2, XmlBufferReader bufferReader2) { }

	private bool Equals2(XmlDictionaryString xmlString2) { }

	public bool get_IsEmpty() { }

	public override int GetHashCode() { }

	public byte[] GetString(out int offset, out int length) { }

	public string GetString() { }

	public string GetString(XmlNameTable nameTable) { }

	public static bool op_Equality(StringHandle s1, XmlDictionaryString xmlString2) { }

	public static bool op_Equality(StringHandle s1, string s2) { }

	public static bool op_Equality(StringHandle s1, StringHandle s2) { }

	public static bool op_Inequality(StringHandle s1, string s2) { }

	public void SetValue(int offset, int length) { }

	public void SetValue(int key) { }

	public override string ToString() { }

	public bool TryGetDictionaryString(out XmlDictionaryString value) { }

}

