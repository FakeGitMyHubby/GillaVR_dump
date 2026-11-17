namespace System.Net.Security;

public class SslStream : AuthenticatedStream
{
	[CompilerGenerated]
	private struct <ReadResponseHeaderLineAsync>d__32 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<string> <>t__builder; //Field offset: 0x8
		public Stream stream; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		private StringBuilder <sb>5__2; //Field offset: 0x30
		private byte[] <arr>5__3; //Field offset: 0x38
		private char <prevChar>5__4; //Field offset: 0x40
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private MobileTlsProvider provider; //Field offset: 0x38
	private MonoTlsSettings settings; //Field offset: 0x40
	private RemoteCertificateValidationCallback validationCallback; //Field offset: 0x48
	private LocalCertificateSelectionCallback selectionCallback; //Field offset: 0x50
	private MobileAuthenticatedStream impl; //Field offset: 0x58
	private bool explicitSettings; //Field offset: 0x60

	public override bool CanRead
	{
		 get { } //Length: 24
	}

	public override bool CanSeek
	{
		 get { } //Length: 8
	}

	public override bool CanTimeout
	{
		 get { } //Length: 28
	}

	public override bool CanWrite
	{
		 get { } //Length: 24
	}

	internal MobileAuthenticatedStream Impl
	{
		 get { } //Length: 24
	}

	internal string InternalTargetHost
	{
		 get { } //Length: 36
	}

	public override bool IsAuthenticated
	{
		 get { } //Length: 44
	}

	public override long Length
	{
		 get { } //Length: 40
	}

	public virtual X509Certificate LocalCertificate
	{
		 get { } //Length: 36
	}

	public override long Position
	{
		 get { } //Length: 40
		 set { } //Length: 88
	}

	public override int ReadTimeout
	{
		 get { } //Length: 44
		 set { } //Length: 60
	}

	public override int WriteTimeout
	{
		 get { } //Length: 44
		 set { } //Length: 60
	}

	public SslStream(Stream innerStream) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback) { }

	public SslStream(Stream innerStream, bool leaveInnerStreamOpen, RemoteCertificateValidationCallback userCertificateValidationCallback, LocalCertificateSelectionCallback userCertificateSelectionCallback) { }

	internal SslStream(Stream innerStream, bool leaveInnerStreamOpen, MonoTlsProvider provider, MonoTlsSettings settings) { }

	public virtual void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public virtual IAsyncResult BeginAuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation, AsyncCallback asyncCallback, object asyncState) { }

	public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state) { }

	private void CheckDisposed() { }

	protected override void Dispose(bool disposing) { }

	public virtual void EndAuthenticateAsClient(IAsyncResult asyncResult) { }

	public override int EndRead(IAsyncResult asyncResult) { }

	public override void EndWrite(IAsyncResult asyncResult) { }

	public override void Flush() { }

	public override Task FlushAsync(CancellationToken cancellationToken) { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	internal MobileAuthenticatedStream get_Impl() { }

	internal string get_InternalTargetHost() { }

	public override bool get_IsAuthenticated() { }

	public override long get_Length() { }

	public virtual X509Certificate get_LocalCertificate() { }

	public override long get_Position() { }

	public override int get_ReadTimeout() { }

	public override int get_WriteTimeout() { }

	private static MobileTlsProvider GetProvider() { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	public override void set_WriteTimeout(int value) { }

	private void SetAndVerifySelectionCallback(LocalCertificateSelectionCallback callback) { }

	private void SetAndVerifyValidationCallback(RemoteCertificateValidationCallback callback) { }

	public override void SetLength(long value) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

