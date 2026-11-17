namespace System.Security;

[ComVisible(True)]
public sealed class SecurityElement
{
	internal class EncodingByteBuffer
	{
		private byte* bytes; //Field offset: 0x10
		private byte* byteStart; //Field offset: 0x18
		private byte* byteEnd; //Field offset: 0x20
		private char* chars; //Field offset: 0x28
		private char* charStart; //Field offset: 0x30
		private char* charEnd; //Field offset: 0x38
		private int byteCountResult; //Field offset: 0x40
		private Encoding enc; //Field offset: 0x48
		private EncoderNLS encoder; //Field offset: 0x50
		internal EncoderFallbackBuffer fallbackBuffer; //Field offset: 0x58

		internal int CharsUsed
		{
			 get { } //Length: 24
		}

		internal int Count
		{
			 get { } //Length: 8
		}

		internal bool MoreData
		{
			 get { } //Length: 72
		}

		internal EncodingByteBuffer(Encoding inEncoding, EncoderNLS inEncoder, byte* inByteStart, int inByteCount, char* inCharStart, int inCharCount) { }

		internal bool AddByte(byte b, int moreBytesExpected) { }

		internal bool AddByte(byte b1) { }

		internal bool AddByte(byte b1, byte b2) { }

		internal bool AddByte(byte b1, byte b2, int moreBytesExpected) { }

		internal int get_CharsUsed() { }

		internal int get_Count() { }

		internal bool get_MoreData() { }

		internal char GetNextChar() { }

		internal void MovePrevious(bool bThrow) { }

	}

	private static readonly char[] invalid_tag_chars; //Field offset: 0x0
	private static readonly char[] invalid_text_chars; //Field offset: 0x8
	private static readonly char[] invalid_attr_name_chars; //Field offset: 0x10
	private static readonly char[] invalid_attr_value_chars; //Field offset: 0x18
	private static readonly char[] invalid_chars; //Field offset: 0x20
	private string text; //Field offset: 0x10
	private string tag; //Field offset: 0x18
	private ArrayList attributes; //Field offset: 0x20
	private ArrayList children; //Field offset: 0x28

	public ArrayList Children
	{
		 get { } //Length: 8
	}

	internal string m_strText
	{
		 set { } //Length: 8
	}

	public string Tag
	{
		 get { } //Length: 8
	}

	public string Text
	{
		 set { } //Length: 252
	}

	private static SecurityElement() { }

	public SecurityElement(string tag) { }

	public SecurityElement(string tag, string text) { }

	public void AddAttribute(string name, string value) { }

	public void AddChild(SecurityElement child) { }

	public string Attribute(string name) { }

	public static string Escape(string str) { }

	public ArrayList get_Children() { }

	public string get_Tag() { }

	internal SecurityAttribute GetAttribute(string name) { }

	public static bool IsValidAttributeName(string name) { }

	public static bool IsValidAttributeValue(string value) { }

	public static bool IsValidTag(string tag) { }

	public static bool IsValidText(string text) { }

	public SecurityElement SearchForChildByTag(string tag) { }

	internal string SearchForTextOfLocalName(string strLocalName) { }

	public string SearchForTextOfTag(string tag) { }

	internal void set_m_strText(string value) { }

	public void set_Text(string value) { }

	public override string ToString() { }

	private void ToXml(ref StringBuilder s, int level) { }

	private static string Unescape(string str) { }

}

