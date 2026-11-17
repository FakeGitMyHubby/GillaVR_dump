namespace System.Text;

internal class BinHexEncoding : Encoding
{
	private static byte[] char2val; //Field offset: 0x0
	private static string val2char; //Field offset: 0x8

	private static BinHexEncoding() { }

	public BinHexEncoding() { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

}

