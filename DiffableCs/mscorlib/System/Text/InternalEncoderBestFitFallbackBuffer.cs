namespace System.Text;

internal sealed class InternalEncoderBestFitFallbackBuffer : EncoderFallbackBuffer
{
	private static object s_InternalSyncObject; //Field offset: 0x0
	private char _cBestFit; //Field offset: 0x30
	private InternalEncoderBestFitFallback _oFallback; //Field offset: 0x38
	private int _iCount; //Field offset: 0x40
	private int _iSize; //Field offset: 0x44

	private static object InternalSyncObject
	{
		 get { } //Length: 148
	}

	public override int Remaining
	{
		 get { } //Length: 12
	}

	public InternalEncoderBestFitFallbackBuffer(InternalEncoderBestFitFallback fallback) { }

	public override bool Fallback(char charUnknown, int index) { }

	public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index) { }

	private static object get_InternalSyncObject() { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	public override bool MovePrevious() { }

	public override void Reset() { }

	private char TryBestFit(char cUnknown) { }

}

