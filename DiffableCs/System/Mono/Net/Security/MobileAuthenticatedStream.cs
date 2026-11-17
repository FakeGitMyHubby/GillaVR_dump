namespace Mono.Net.Security;

internal abstract class MobileAuthenticatedStream : AuthenticatedStream, TValue
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public MonoTlsSettings settings; //Field offset: 0x10

		public <>c__DisplayClass11_0() { }

		internal bool <GetValidationCallback>b__0(object s, X509Certificate c, X509Chain ch, SslPolicyErrors e) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x10
		public int len; //Field offset: 0x18

		public <>c__DisplayClass66_0() { }

		internal int <InnerRead>b__0() { }

	}

	[CompilerGenerated]
	private struct <InnerRead>d__66 : TKey
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public int requestedSize; //Field offset: 0x30
		public bool sync; //Field offset: 0x34
		private ConfiguredTaskAwaiter<int> <>u__1; //Field offset: 0x38

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ProcessAuthentication>d__48 : TKey
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public MonoSslAuthenticationOptions options; //Field offset: 0x20
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x28
		public bool runSynchronously; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter<AsyncProtocolResult> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <StartOperation>d__57 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<int> <>t__builder; //Field offset: 0x8
		public MobileAuthenticatedStream <>4__this; //Field offset: 0x20
		public OperationType type; //Field offset: 0x28
		public AsyncProtocolRequest asyncRequest; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter<AsyncProtocolResult> <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private enum Operation : int
	{
		None = null,
		Handshake = null,
		Authenticated = null,
		Renegotiate = null,
		Read = null,
		Write = null,
		Close = null,
	}

	private enum OperationType : int
	{
		Read = null,
		Write = null,
		Renegotiate = null,
		Shutdown = null,
	}

	private static int uniqueNameInteger; //Field offset: 0x0
	private static int nextId; //Field offset: 0x4
	private MobileTlsContext xobileTlsContext; //Field offset: 0x38
	private ExceptionDispatchInfo lastException; //Field offset: 0x40
	private AsyncProtocolRequest asyncHandshakeRequest; //Field offset: 0x48
	private AsyncProtocolRequest asyncReadRequest; //Field offset: 0x50
	private AsyncProtocolRequest asyncWriteRequest; //Field offset: 0x58
	private BufferOffsetSize2 readBuffer; //Field offset: 0x60
	private BufferOffsetSize2 writeBuffer; //Field offset: 0x68
	private object ioLock; //Field offset: 0x70
	private int closeRequested; //Field offset: 0x78
	private bool shutdown; //Field offset: 0x7C
	private Operation operation; //Field offset: 0x80
	[CompilerGenerated]
	private readonly SslStream <SslStream>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly MonoTlsSettings <Settings>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly MobileTlsProvider <Provider>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <TargetHost>k__BackingField; //Field offset: 0xA0
	internal readonly int ID; //Field offset: 0xA8

	public override bool CanRead
	{
		 get { } //Length: 68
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
		 get { } //Length: 100
	}

	public X509Certificate InternalLocalCertificate
	{
		 get { } //Length: 288
	}

	public override bool IsAuthenticated
	{
		 get { } //Length: 268
	}

	public override long Length
	{
		 get { } //Length: 28
	}

	public X509Certificate LocalCertificate
	{
		 get { } //Length: 260
	}

	public override long Position
	{
		 get { } //Length: 28
		 set { } //Length: 56
	}

	public MobileTlsProvider Provider
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public override int ReadTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	public MonoTlsSettings Settings
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SslStream SslStream
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal string TargetHost
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public override int WriteTimeout
	{
		 get { } //Length: 32
		 set { } //Length: 32
	}

	private static MobileAuthenticatedStream() { }

	public MobileAuthenticatedStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider) { }

	[CompilerGenerated]
	private void <InnerWrite>b__67_0() { }

	public void AuthenticateAsClient(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public Task AuthenticateAsClientAsync(string targetHost, X509CertificateCollection clientCertificates, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	public void AuthenticateAsServer(X509Certificate serverCertificate, bool clientCertificateRequired, SslProtocols enabledSslProtocols, bool checkCertificateRevocation) { }

	internal void CheckThrow(bool authSuccessCheck, bool shutdownCheck = null) { }

	protected abstract MobileTlsContext CreateContext(MonoSslAuthenticationOptions options) { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	public override bool get_CanRead() { }

	public override bool get_CanSeek() { }

	public override bool get_CanTimeout() { }

	public override bool get_CanWrite() { }

	public X509Certificate get_InternalLocalCertificate() { }

	public override bool get_IsAuthenticated() { }

	public override long get_Length() { }

	public X509Certificate get_LocalCertificate() { }

	public override long get_Position() { }

	[CompilerGenerated]
	public MobileTlsProvider get_Provider() { }

	public override int get_ReadTimeout() { }

	[CompilerGenerated]
	public MonoTlsSettings get_Settings() { }

	[CompilerGenerated]
	public SslStream get_SslStream() { }

	[CompilerGenerated]
	internal string get_TargetHost() { }

	public override int get_WriteTimeout() { }

	internal static Exception GetInternalError() { }

	internal static Exception GetInvalidNestedCallException() { }

	internal static Exception GetIOException(Exception e, string message) { }

	internal static Exception GetSSPIException(Exception e) { }

	[AsyncStateMachine(typeof(<InnerRead>d__66))]
	internal Task<int> InnerRead(bool sync, int requestedSize, CancellationToken cancellationToken) { }

	[AsyncStateMachine(typeof(<InnerWrite>d__67))]
	internal Task InnerWrite(bool sync, CancellationToken cancellationToken) { }

	private ValueTuple<int, bool> InternalRead(AsyncProtocolRequest asyncRequest, BufferOffsetSize internalBuffer, byte[] buffer, int offset, int size) { }

	internal int InternalRead(byte[] buffer, int offset, int size, out bool outWantMore) { }

	private bool InternalWrite(AsyncProtocolRequest asyncRequest, BufferOffsetSize2 internalBuffer, byte[] buffer, int offset, int size) { }

	internal bool InternalWrite(byte[] buffer, int offset, int size) { }

	[AsyncStateMachine(typeof(<ProcessAuthentication>d__48))]
	private Task ProcessAuthentication(bool runSynchronously, MonoSslAuthenticationOptions options, CancellationToken cancellationToken) { }

	internal AsyncOperationStatus ProcessHandshake(AsyncOperationStatus status, bool renegotiate) { }

	internal ValueTuple<int, bool> ProcessRead(BufferOffsetSize userBuffer) { }

	internal ValueTuple<int, bool> ProcessWrite(BufferOffsetSize userBuffer) { }

	public override int Read(byte[] buffer, int offset, int count) { }

	public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

	public override long Seek(long offset, SeekOrigin origin) { }

	public override void set_Position(long value) { }

	public override void set_ReadTimeout(int value) { }

	[CompilerGenerated]
	private void set_TargetHost(string value) { }

	public override void set_WriteTimeout(int value) { }

	internal ExceptionDispatchInfo SetException(Exception e) { }

	public override void SetLength(long value) { }

	[AsyncStateMachine(typeof(<StartOperation>d__57))]
	private Task<int> StartOperation(OperationType type, AsyncProtocolRequest asyncRequest, CancellationToken cancellationToken) { }

	public override void Write(byte[] buffer, int offset, int count) { }

	public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken) { }

}

