namespace System.Security.Util;

internal sealed class Tokenizer
{
	internal interface ITokenReader
	{

		public int Read() { }

	}

	internal class SecurityAttribute
	{
		private string _name; //Field offset: 0x10
		private string _value; //Field offset: 0x18

		public string Name
		{
			 get { } //Length: 8
		}

		public string Value
		{
			 get { } //Length: 8
		}

		public SecurityAttribute(string name, string value) { }

		public string get_Name() { }

		public string get_Value() { }

	}

	internal sealed class StringMaker
	{
		private string[] aStrings; //Field offset: 0x10
		private uint cStringsMax; //Field offset: 0x18
		private uint cStringsUsed; //Field offset: 0x1C
		public StringBuilder _outStringBuilder; //Field offset: 0x20
		public char[] _outChars; //Field offset: 0x28
		public int _outIndex; //Field offset: 0x30

		public StringMaker() { }

		private bool CompareStringAndChars(string str, char[] a, int l) { }

		private static uint HashCharArray(char[] a, int l) { }

		private static uint HashString(string str) { }

		public string MakeString() { }

	}

	private enum TokenSource : int
	{
		UnicodeByteArray = null,
		UTF8ByteArray = null,
		ASCIIByteArray = null,
		CharArray = null,
		String = null,
		NestedStrings = null,
		Other = null,
	}

	public int LineNo; //Field offset: 0x10
	private int _inProcessingTag; //Field offset: 0x14
	private byte[] _inBytes; //Field offset: 0x18
	private char[] _inChars; //Field offset: 0x20
	private string _inString; //Field offset: 0x28
	private int _inIndex; //Field offset: 0x30
	private int _inSize; //Field offset: 0x34
	private int _inSavedCharacter; //Field offset: 0x38
	private TokenSource _inTokenSource; //Field offset: 0x3C
	private ITokenReader _inTokenReader; //Field offset: 0x40
	private StringMaker _maker; //Field offset: 0x48
	private string[] _searchStrings; //Field offset: 0x50
	private string[] _replaceStrings; //Field offset: 0x58
	private int _inNestedIndex; //Field offset: 0x60
	private int _inNestedSize; //Field offset: 0x64
	private string _inNestedString; //Field offset: 0x68

	internal Tokenizer(string input) { }

	internal void BasicInitialization() { }

	internal void ChangeFormat(Encoding encoding) { }

	private string GetStringToken() { }

	internal void GetTokens(TokenizerStream stream, int maxNum, bool endAfterKet) { }

	public void Recycle() { }

}

