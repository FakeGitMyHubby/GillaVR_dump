namespace System.Text;

public abstract class Encoder
{
	internal EncoderFallback _fallback; //Field offset: 0x10
	internal EncoderFallbackBuffer _fallbackBuffer; //Field offset: 0x18

	public EncoderFallback Fallback
	{
		 get { } //Length: 8
	}

	public EncoderFallbackBuffer FallbackBuffer
	{
		 get { } //Length: 76
	}

	internal bool InternalHasFallbackBuffer
	{
		 get { } //Length: 16
	}

	protected Encoder() { }

	public virtual void Convert(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	[CLSCompliant(False)]
	public virtual void Convert(char* chars, int charCount, byte* bytes, int byteCount, bool flush, out int charsUsed, out int bytesUsed, out bool completed) { }

	public EncoderFallback get_Fallback() { }

	public EncoderFallbackBuffer get_FallbackBuffer() { }

	internal bool get_InternalHasFallbackBuffer() { }

	public abstract int GetByteCount(char[] chars, int index, int count, bool flush) { }

	[CLSCompliant(False)]
	public virtual int GetByteCount(char* chars, int count, bool flush) { }

	public abstract int GetBytes(char[] chars, int charIndex, int charCount, byte[] bytes, int byteIndex, bool flush) { }

	[CLSCompliant(False)]
	public virtual int GetBytes(char* chars, int charCount, byte* bytes, int byteCount, bool flush) { }

	public virtual void Reset() { }

}

