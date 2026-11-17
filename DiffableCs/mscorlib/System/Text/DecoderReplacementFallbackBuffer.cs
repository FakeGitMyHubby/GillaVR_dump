namespace System.Text;

public sealed class DecoderReplacementFallbackBuffer : DecoderFallbackBuffer
{
	private string _strDefault; //Field offset: 0x20
	private int _fallbackCount; //Field offset: 0x28
	private int _fallbackIndex; //Field offset: 0x2C

	public override int Remaining
	{
		 get { } //Length: 12
	}

	public DecoderReplacementFallbackBuffer(DecoderReplacementFallback fallback) { }

	public override bool Fallback(byte[] bytesUnknown, int index) { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

	public override void Reset() { }

}

