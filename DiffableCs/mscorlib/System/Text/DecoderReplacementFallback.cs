namespace System.Text;

public sealed class DecoderReplacementFallback : DecoderFallback, T
{
	private string _strDefault; //Field offset: 0x10

	public string DefaultString
	{
		 get { } //Length: 8
	}

	public override int MaxCharCount
	{
		 get { } //Length: 24
	}

	public DecoderReplacementFallback() { }

	internal DecoderReplacementFallback(SerializationInfo info, StreamingContext context) { }

	public DecoderReplacementFallback(string replacement) { }

	public override DecoderFallbackBuffer CreateFallbackBuffer() { }

	public override bool Equals(object value) { }

	public string get_DefaultString() { }

	public override int get_MaxCharCount() { }

	public override int GetHashCode() { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

