namespace System.Net;

internal class BufferedReadStream : WebReadStream
{
	private class CallbackContext
	{
		internal readonly object request; //Field offset: 0x10
		internal readonly X509Certificate certificate; //Field offset: 0x18
		internal readonly X509Chain chain; //Field offset: 0x20
		internal readonly SslPolicyErrors sslPolicyErrors; //Field offset: 0x28
		internal bool result; //Field offset: 0x2C

		internal CallbackContext(object request, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { }

	}

	private readonly BufferOffsetSize readBuffer; //Field offset: 0x40

	public BufferedReadStream(WebOperation operation, Stream innerStream, BufferOffsetSize readBuffer) { }

	[AsyncStateMachine(typeof(<ProcessReadAsync>d__2))]
	protected override Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken) { }

	internal bool TryReadFromBuffer(byte[] buffer, int offset, int size, out int result) { }

}

