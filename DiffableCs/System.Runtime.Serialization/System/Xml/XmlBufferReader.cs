namespace System.Xml;

internal class XmlBufferReader
{
	private static byte[] emptyByteArray; //Field offset: 0x0
	private static XmlBufferReader empty; //Field offset: 0x8
	private XmlDictionaryReader reader; //Field offset: 0x10
	private Stream stream; //Field offset: 0x18
	private byte[] streamBuffer; //Field offset: 0x20
	private byte[] buffer; //Field offset: 0x28
	private int offsetMin; //Field offset: 0x30
	private int offsetMax; //Field offset: 0x34
	private IXmlDictionary dictionary; //Field offset: 0x38
	private XmlBinaryReaderSession session; //Field offset: 0x40
	private byte[] guid; //Field offset: 0x48
	private int offset; //Field offset: 0x50
	private char[] chars; //Field offset: 0x58
	private int windowOffset; //Field offset: 0x60
	private int windowOffsetMax; //Field offset: 0x64
	private ValueHandle listValue; //Field offset: 0x68

	public byte[] Buffer
	{
		 get { } //Length: 8
	}

	public static XmlBufferReader Empty
	{
		 get { } //Length: 88
	}

	public bool EndOfFile
	{
		 get { } //Length: 48
	}

	public bool IsStreamed
	{
		 get { } //Length: 16
	}

	public int Offset
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static XmlBufferReader() { }

	public XmlBufferReader(XmlDictionaryReader reader) { }

	public XmlBufferReader(byte[] buffer) { }

	public void Advance(int count) { }

	public void Close() { }

	public int Compare(int offset1, int length1, int offset2, int length2) { }

	private void EnsureByte() { }

	private void EnsureBytes(int count) { }

	public bool Equals2(int key1, XmlDictionaryString xmlString2) { }

	public bool Equals2(int offset1, int length1, byte[] buffer2) { }

	public bool Equals2(int offset1, int length1, XmlBufferReader bufferReader2, int offset2, int length2) { }

	public bool Equals2(int offset1, int length1, int offset2, int length2) { }

	public bool Equals2(int offset1, int length1, string s2) { }

	public bool Equals2(int key1, int key2, XmlBufferReader bufferReader2) { }

	public byte[] get_Buffer() { }

	public static XmlBufferReader get_Empty() { }

	public bool get_EndOfFile() { }

	public bool get_IsStreamed() { }

	public int get_Offset() { }

	private int GetAmpersandCharEntity(int offset, int length) { }

	private int GetApostropheCharEntity(int offset, int length) { }

	public void GetBase64(int srcOffset, byte[] buffer, int dstOffset, int count) { }

	public byte[] GetBuffer(int count, out int offset) { }

	private byte[] GetBufferHard(int count, out int offset) { }

	public byte GetByte(int offset) { }

	public byte GetByte() { }

	private byte GetByteHard() { }

	private char[] GetCharBuffer(int count) { }

	public int GetCharEntity(int offset, int length) { }

	private int GetChars(int offset, int length, char[] chars) { }

	private int GetChars(int offset, int length, char[] chars, int charOffset) { }

	public decimal GetDecimal(int offset) { }

	private int GetDecimalCharEntity(int offset, int length) { }

	public XmlDictionaryString GetDictionaryString(int key) { }

	public double GetDouble(int offset) { }

	public int GetEscapedChars(int offset, int length, char[] chars) { }

	public string GetEscapedString(int offset, int length) { }

	public string GetEscapedString(int offset, int length, XmlNameTable nameTable) { }

	private int GetGreaterThanCharEntity(int offset, int length) { }

	public Guid GetGuid(int offset) { }

	private int GetHexCharEntity(int offset, int length) { }

	public int GetInt16(int offset) { }

	public int GetInt32(int offset) { }

	public long GetInt64(int offset) { }

	public int GetInt8(int offset) { }

	private int GetLessThanCharEntity(int offset, int length) { }

	public object[] GetList(int offset, int count) { }

	public XmlBinaryNodeType GetNodeType() { }

	private int GetQuoteCharEntity(int offset, int length) { }

	public float GetSingle(int offset) { }

	public string GetString(int offset, int length, XmlNameTable nameTable) { }

	public string GetString(int offset, int length) { }

	public ulong GetUInt64(int offset) { }

	public string GetUnicodeString(int offset, int length) { }

	public UniqueId GetUniqueId(int offset) { }

	public void InsertBytes(byte[] buffer, int offset, int count) { }

	private bool IsAttrChar(int ch) { }

	public bool IsWhitespaceKey(int key) { }

	public bool IsWhitespaceUnicode(int offset, int length) { }

	public bool IsWhitespaceUTF8(int offset, int length) { }

	public int ReadBytes(int count) { }

	public DateTime ReadDateTime() { }

	public decimal ReadDecimal() { }

	public int ReadDictionaryKey() { }

	public double ReadDouble() { }

	public Guid ReadGuid() { }

	public int ReadInt16() { }

	public int ReadInt32() { }

	public long ReadInt64() { }

	public int ReadInt8() { }

	private void ReadList(ValueHandle value) { }

	public int ReadMultiByteUInt31() { }

	public void ReadQName(ValueHandle value) { }

	public float ReadSingle() { }

	public TimeSpan ReadTimeSpan() { }

	public int ReadUInt16() { }

	public int ReadUInt31() { }

	public int ReadUInt8() { }

	private void ReadUnicodeValue(ValueHandle value, int length) { }

	public string ReadUTF8String(int length) { }

	public void ReadValue(XmlBinaryNodeType nodeType, ValueHandle value) { }

	private void ReadValue(ValueHandle value, ValueHandleType type, int length) { }

	public void set_Offset(int value) { }

	private void SetBuffer(Stream stream, byte[] buffer, int offset, int count, IXmlDictionary dictionary, XmlBinaryReaderSession session) { }

	public void SetBuffer(Stream stream, IXmlDictionary dictionary, XmlBinaryReaderSession session) { }

	public void SetWindow(int windowOffset, int windowLength) { }

	public void SkipByte() { }

	public void SkipNodeType() { }

	private bool TryEnsureByte() { }

	private bool TryEnsureBytes(int count) { }

	public void UnsafeReadArray(byte* dst, byte* dstMax) { }

	private void UnsafeReadArray(byte* dst, int length) { }

}

