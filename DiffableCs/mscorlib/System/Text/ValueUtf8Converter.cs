namespace System.Text;

internal struct ValueUtf8Converter
{
	private byte[] _arrayToReturnToPool; //Field offset: 0x0
	private Span<byte> _bytes; //Field offset: 0x8

	public ValueUtf8Converter(Span<byte> initialBuffer) { }

	public Span<byte> ConvertAndTerminateString(ReadOnlySpan<char> value) { }

	public void Dispose() { }

}

