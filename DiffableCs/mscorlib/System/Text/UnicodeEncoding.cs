namespace System.Text;

public class UnicodeEncoding : Encoding
{
	private sealed class UTF8Decoder : DecoderNLS
	{
		internal int bits; //Field offset: 0x30

		internal override bool HasState
		{
			 get { } //Length: 16
		}

		public UTF8Decoder(UTF8Encoding encoding) { }

		internal override bool get_HasState() { }

		public override void Reset() { }

	}

	internal static readonly UnicodeEncoding s_bigEndianDefault; //Field offset: 0x0
	internal static readonly UnicodeEncoding s_littleEndianDefault; //Field offset: 0x8
	private static readonly byte[] s_bigEndianPreamble; //Field offset: 0x10
	private static readonly byte[] s_littleEndianPreamble; //Field offset: 0x18
	private static readonly ulong highLowPatternMask; //Field offset: 0x20
	internal bool isThrowException; //Field offset: 0x38
	internal bool bigEndian; //Field offset: 0x39
	internal bool byteOrderMark; //Field offset: 0x3A

	public override ReadOnlySpan<byte> Preamble
	{
		 get { } //Length: 360
	}

	private static UnicodeEncoding() { }

	public UnicodeEncoding(bool bigEndian, bool byteOrderMark, bool throwOnInvalidBytes) { }

	public UnicodeEncoding() { }

	public UnicodeEncoding(bool bigEndian, bool byteOrderMark) { }

	public override bool Equals(object value) { }

	public override ReadOnlySpan<byte> get_Preamble() { }

	internal override int GetByteCount(char* chars, int count, EncoderNLS encoder) { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetByteCount(string s) { }

	[CLSCompliant(False)]
	public override int GetByteCount(char* chars, int count) { }

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(False)]
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS encoder) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	[CLSCompliant(False)]
	public override int GetCharCount(byte* bytes, int count) { }

	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	[CLSCompliant(False)]
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public override Decoder GetDecoder() { }

	public override Encoder GetEncoder() { }

	public override int GetHashCode() { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

	public override byte[] GetPreamble() { }

	public override string GetString(byte[] bytes, int index, int count) { }

	internal override void SetDefaultFallbacks() { }

}

