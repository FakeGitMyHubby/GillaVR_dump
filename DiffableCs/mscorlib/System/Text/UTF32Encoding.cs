namespace System.Text;

public sealed class UTF32Encoding : Encoding
{
	internal sealed class ASCIIEncodingSealed : ASCIIEncoding
	{

		public ASCIIEncodingSealed() { }

	}

	internal static readonly UTF32Encoding s_default; //Field offset: 0x0
	internal static readonly UTF32Encoding s_bigEndianDefault; //Field offset: 0x8
	private static readonly byte[] s_bigEndianPreamble; //Field offset: 0x10
	private static readonly byte[] s_littleEndianPreamble; //Field offset: 0x18
	private bool _emitUTF32ByteOrderMark; //Field offset: 0x38
	private bool _isThrowException; //Field offset: 0x39
	private bool _bigEndian; //Field offset: 0x3A

	public override ReadOnlySpan<byte> Preamble
	{
		 get { } //Length: 360
	}

	private static UTF32Encoding() { }

	public UTF32Encoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidCharacters) { }

	public UTF32Encoding() { }

	public UTF32Encoding(bool bigEndian, bool byteOrderMark) { }

	public override bool Equals(object value) { }

	public override ReadOnlySpan<byte> get_Preamble() { }

	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetByteCount(string s) { }

	[CLSCompliant(False)]
	public override int GetByteCount(char* chars, int count) { }

	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(False)]
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(False)]
	public override int GetCharCount(byte* bytes, int count) { }

	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	[CLSCompliant(False)]
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	public override Decoder GetDecoder() { }

	public override Encoder GetEncoder() { }

	public override int GetHashCode() { }

	private char GetHighSurrogate(uint iChar) { }

	private char GetLowSurrogate(uint iChar) { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

	public override byte[] GetPreamble() { }

	public override string GetString(byte[] bytes, int index, int count) { }

	private uint GetSurrogate(char cHigh, char cLow) { }

	internal override void SetDefaultFallbacks() { }

}

