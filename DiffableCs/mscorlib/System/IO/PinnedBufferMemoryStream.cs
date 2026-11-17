namespace System.IO;

internal sealed class PinnedBufferMemoryStream : UnmanagedMemoryStream
{
	private byte[] _array; //Field offset: 0x68
	private GCHandle _pinningHandle; //Field offset: 0x70

	internal PinnedBufferMemoryStream(byte[] array) { }

	protected override void Dispose(bool disposing) { }

	protected override void Finalize() { }

	public override int Read(Span<byte> buffer) { }

	public override void Write(ReadOnlySpan<byte> buffer) { }

}

