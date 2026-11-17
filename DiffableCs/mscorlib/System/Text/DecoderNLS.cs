namespace System.Text;

internal class DecoderNLS : Decoder
{
	private Encoding _encoding; //Field offset: 0x20
	private bool _mustFlush; //Field offset: 0x28
	internal bool _throwOnOverflow; //Field offset: 0x29
	internal int _bytesUsed; //Field offset: 0x2C

	internal virtual bool HasState
	{
		 get { } //Length: 8
	}

	public bool MustFlush
	{
		 get { } //Length: 8
	}

	internal DecoderNLS(Encoding encoding) { }

	internal void ClearMustFlush() { }

	public override void Convert(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	public override void Convert(byte* bytes, int byteCount, char* chars, int charCount, bool flush, out int bytesUsed, out int charsUsed, out bool completed) { }

	internal virtual bool get_HasState() { }

	public bool get_MustFlush() { }

	public override int GetCharCount(byte[] bytes, int index, int count) { }

	public override int GetCharCount(byte[] bytes, int index, int count, bool flush) { }

	public override int GetCharCount(byte* bytes, int count, bool flush) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex) { }

	public override int GetChars(byte[] bytes, int byteIndex, int byteCount, char[] chars, int charIndex, bool flush) { }

	public override int GetChars(byte* bytes, int byteCount, char* chars, int charCount, bool flush) { }

	public override void Reset() { }

}

