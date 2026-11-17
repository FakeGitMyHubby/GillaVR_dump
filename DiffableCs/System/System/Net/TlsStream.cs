namespace System.Net;

internal class TlsStream : NetworkStream
{
	private SslStream _sslStream; //Field offset: 0x48
	private string _host; //Field offset: 0x50
	private X509CertificateCollection _clientCertificates; //Field offset: 0x58

	public TlsStream(NetworkStream stream, Socket socket, string host, X509CertificateCollection clientCertificates) { }

	public void AuthenticateAsClient() { }

	public IAsyncResult BeginAuthenticateAsClient(AsyncCallback asyncCallback, object state) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state) { }

	public override void Close() { }

	public void EndAuthenticateAsClient(IAsyncResult asyncResult) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult result) { }

	public override int Read(byte[] buffer, int offset, int size) { }

	public override void Write(byte[] buffer, int offset, int size) { }

}

