namespace System.Text;

internal sealed class InternalDecoderBestFitFallbackBuffer : DecoderFallbackBuffer
{
	private static object s_InternalSyncObject; //Field offset: 0x0
	private char _cBestFit; //Field offset: 0x20
	private int _iCount; //Field offset: 0x24
	private int _iSize; //Field offset: 0x28
	private InternalDecoderBestFitFallback _oFallback; //Field offset: 0x30

	private static object InternalSyncObject
	{
		 get { } //Length: 148
	}

	public override int Remaining
	{
		 get { } //Length: 12
	}

	public InternalDecoderBestFitFallbackBuffer(InternalDecoderBestFitFallback fallback) { }

	public override bool Fallback(byte[] bytesUnknown, int index) { }

	private static object get_InternalSyncObject() { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	internal override int InternalFallback(byte[] bytes, byte* pBytes) { }

	public override void Reset() { }

	private char TryBestFit(byte[] bytesCheck) { }

}

