namespace System.Text;

internal class InternalEncoderBestFitFallback : EncoderFallback
{
	internal Encoding _encoding; //Field offset: 0x10
	internal char[] _arrayBestFit; //Field offset: 0x18

	public override int MaxCharCount
	{
		 get { } //Length: 8
	}

	internal InternalEncoderBestFitFallback(Encoding encoding) { }

	public override EncoderFallbackBuffer CreateFallbackBuffer() { }

	public override bool Equals(object value) { }

	public override int get_MaxCharCount() { }

	public override int GetHashCode() { }

}

