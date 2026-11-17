namespace System.Text;

internal sealed class InternalDecoderBestFitFallback : DecoderFallback
{
	internal Encoding _encoding; //Field offset: 0x10
	internal char[] _arrayBestFit; //Field offset: 0x18
	internal char _cReplacement; //Field offset: 0x20

	public override int MaxCharCount
	{
		 get { } //Length: 8
	}

	internal InternalDecoderBestFitFallback(Encoding encoding) { }

	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	public override bool Equals(object value) { }

	public override int get_MaxCharCount() { }

	public override int GetHashCode() { }

}

