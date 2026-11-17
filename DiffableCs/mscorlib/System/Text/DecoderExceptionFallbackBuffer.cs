namespace System.Text;

public sealed class DecoderExceptionFallbackBuffer : DecoderFallbackBuffer
{

	public override int Remaining
	{
		 get { } //Length: 8
	}

	public DecoderExceptionFallbackBuffer() { }

	public override bool Fallback(byte[] bytesUnknown, int index) { }

	public override int get_Remaining() { }

	public override char GetNextChar() { }

	private void Throw(byte[] bytesUnknown, int index) { }

}

