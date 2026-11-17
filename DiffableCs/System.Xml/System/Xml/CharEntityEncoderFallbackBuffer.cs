namespace System.Xml;

internal class CharEntityEncoderFallbackBuffer : EncoderFallbackBuffer
{
	private CharEntityEncoderFallback parent; //Field offset: 0x30
	private string charEntity; //Field offset: 0x38
	private int charEntityIndex; //Field offset: 0x40

	public override int Remaining
	{
		 get { } //Length: 48
	}

	internal CharEntityEncoderFallbackBuffer(CharEntityEncoderFallback parent) { }

	public override bool Fallback(char charUnknown, int index) { }

	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	public override bool MovePrevious() { }

	public override void Reset() { }

	private int SurrogateCharToUtf32(char highSurrogate, char lowSurrogate) { }

}

