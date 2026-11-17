namespace System.Xml;

internal class Ucs4Encoding : Encoding
{
	internal Ucs4Decoder ucs4Decoder; //Field offset: 0x38

	public override int CodePage
	{
		 get { } //Length: 8
	}

	internal static Encoding UCS4_2143
	{
		 get { } //Length: 80
	}

	internal static Encoding UCS4_3412
	{
		 get { } //Length: 80
	}

	internal static Encoding UCS4_Bigendian
	{
		 get { } //Length: 80
	}

	internal static Encoding UCS4_Littleendian
	{
		 get { } //Length: 80
	}

	public override string WebName
	{
		 get { } //Length: 12
	}

	public Ucs4Encoding() { }

	public override int get_CodePage() { }

	internal static Encoding get_UCS4_2143() { }

	internal static Encoding get_UCS4_3412() { }

	internal static Encoding get_UCS4_Bigendian() { }

	internal static Encoding get_UCS4_Littleendian() { }

	public override string get_WebName() { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override byte[] GetBytes(string s) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public override Decoder GetDecoder() { }

	public override Encoder GetEncoder() { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

}

