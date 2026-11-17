namespace System.Text;

public abstract class Decoder
{
	internal DecoderFallback _fallback; //Field offset: 0x10
	internal DecoderFallbackBuffer _fallbackBuffer; //Field offset: 0x18

	public DecoderFallback Fallback
	{
		 get { } //Length: 8
	}

	public DecoderFallbackBuffer FallbackBuffer
	{
		 get { } //Length: 76
	}

	internal bool InternalHasFallbackBuffer
	{
		 get { } //Length: 16
	}

	protected Decoder() { }

	public virtual void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	[CLSCompliant(False)]
	public virtual void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	public DecoderFallback get_Fallback() { }

	public DecoderFallbackBuffer get_FallbackBuffer() { }

	internal bool get_InternalHasFallbackBuffer() { }

	public abstract int GetCharCount(byte[] bytes, int index, int count) { }

	public virtual int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	[CLSCompliant(False)]
	public virtual int GetCharCount(byte* bytes, int count, bool flush) { }

	public abstract int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public virtual int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	[CLSCompliant(False)]
	public virtual int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	public virtual int GetChars(ReadOnlySpan<byte> bytes, Span<char> chars, bool flush) { }

	public virtual void Reset() { }

}

