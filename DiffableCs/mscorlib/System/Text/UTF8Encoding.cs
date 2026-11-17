namespace System.Text;

public class UTF8Encoding : Encoding
{
	private sealed class DecoderUTF7FallbackBuffer : DecoderFallbackBuffer
	{
		private char cFallback; //Field offset: 0x20
		private int iCount; //Field offset: 0x24
		private int iSize; //Field offset: 0x28

		public override int Remaining
		{
			 get { } //Length: 12
		}

		public DecoderUTF7FallbackBuffer(DecoderUTF7Fallback fallback) { }

		public override bool Fallback(byte[] bytesUnknown, int index) { }

		public override int get_Remaining() { }

		public override char GetNextChar() { }

		internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

		public override void Reset() { }

	}

	private sealed class UTF8Encoder : EncoderNLS
	{
		internal int surrogateChar; //Field offset: 0x38

		internal override bool HasState
		{
			 get { } //Length: 16
		}

		public UTF8Encoder(UTF8Encoding encoding) { }

		internal override bool get_HasState() { }

		public override void Reset() { }

	}

	internal sealed class UTF8EncodingSealed : UTF8Encoding
	{

		public override ReadOnlySpan<byte> Preamble
		{
			 get { } //Length: 204
		}

		public UTF8EncodingSealed(bool encoderShouldEmitUTF8Identifier) { }

		public override ReadOnlySpan<byte> get_Preamble() { }

	}

	internal static readonly UTF8EncodingSealed s_default; //Field offset: 0x0
	internal static readonly byte[] s_preamble; //Field offset: 0x8
	internal readonly bool _emitUTF8Identifier; //Field offset: 0x38
	private bool _isThrowException; //Field offset: 0x39

	public override ReadOnlySpan<byte> Preamble
	{
		 get { } //Length: 328
	}

	private static UTF8Encoding() { }

	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier, bool throwOnInvalidBytes) { }

	public UTF8Encoding() { }

	public UTF8Encoding(bool encoderShouldEmitUTF8Identifier) { }

	public override bool Equals(object value) { }

	private bool FallbackInvalidByteSequence(ref byte* pSrc, int ch, DecoderFallbackBuffer fallback, ref char* pTarget) { }

	private int FallbackInvalidByteSequence(byte* pSrc, int ch, DecoderFallbackBuffer fallback) { }

	public override ReadOnlySpan<byte> get_Preamble() { }

	public override int GetByteCount(char[] chars, int index, int count) { }

	public override int GetByteCount(string chars) { }

	[CLSCompliant(False)]
	public override int GetByteCount(char* chars, int count) { }

	internal override int GetByteCount(char* chars, int count, EncoderNLS baseEncoder) { }

	public override int GetBytes(string s, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	public override int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex) { }

	[CLSCompliant(False)]
	public override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount) { }

	internal override int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, EncoderNLS baseEncoder) { }

	private byte[] GetBytesUnknown(ref byte* pSrc, int ch) { }

	[CLSCompliant(False)]
	public override int GetCharCount(byte* bytes, int count) { }

	internal override int GetCharCount(byte* bytes, int count, DecoderNLS baseDecoder) { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	internal override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, DecoderNLS baseDecoder) { }

	[CLSCompliant(False)]
	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount) { }

	public override Decoder GetDecoder() { }

	public override Encoder GetEncoder() { }

	public override int GetHashCode() { }

	public override int GetMaxByteCount(int charCount) { }

	public override int GetMaxCharCount(int byteCount) { }

	public override byte[] GetPreamble() { }

	public override string GetString(byte[] bytes, int index, int count) { }

	private static bool InRange(int ch, int start, int end) { }

	private static int PtrDiff(char* a, char* b) { }

	private static int PtrDiff(byte* a, byte* b) { }

	internal override void SetDefaultFallbacks() { }

}

