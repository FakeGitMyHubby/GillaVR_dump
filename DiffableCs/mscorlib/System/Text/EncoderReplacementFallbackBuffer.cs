namespace System.Text;

public sealed class EncoderReplacementFallbackBuffer : EncoderFallbackBuffer
{
	private string _strDefault; //Field offset: 0x30
	private int _fallbackCount; //Field offset: 0x38
	private int _fallbackIndex; //Field offset: 0x3C

	public override int Remaining
	{
		 get { } //Length: 12
	}

	public EncoderReplacementFallbackBuffer(EncoderReplacementFallback fallback) { }

	public override bool Fallback(char charUnknown, int index) { }

	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	public override bool MovePrevious() { }

	public override void Reset() { }

}

