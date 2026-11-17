namespace System.Text;

internal class Base64Encoding : Encoding
{
	private static byte[] char2val; //Field offset: 0x0
	private static string val2char; //Field offset: 0x8
	private static byte[] val2byte; //Field offset: 0x10

	private static Base64Encoding() { }

	public Base64Encoding() { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public virtual int GetBytes(byte[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public int GetChars(byte[] bytes, int byteIndex, int byteCount, byte[] chars, int charIndex) { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

	private bool IsValidLeadBytes(int v1, int v2, int v3, int v4) { }

	private bool IsValidTailBytes(int v3, int v4) { }

}

