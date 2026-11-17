namespace System.Net;

internal class FtpControlStream : CommandStream
{
	private enum GetPathOption : int
	{
		Normal = null,
		AssumeFilename = null,
		AssumeNoFilename = null,
	}

	internal class PipelineEntry
	{
		internal string Command; //Field offset: 0x10
		internal PipelineEntryFlags Flags; //Field offset: 0x18

		internal PipelineEntry(string command) { }

		internal PipelineEntry(string command, PipelineEntryFlags flags) { }

		internal bool HasFlag(PipelineEntryFlags flags) { }

	}

	private static readonly AsyncCallback s_acceptCallbackDelegate; //Field offset: 0x0
	private static readonly AsyncCallback s_connectCallbackDelegate; //Field offset: 0x8
	private static readonly AsyncCallback s_SSLHandshakeCallback; //Field offset: 0x10
	private Socket _dataSocket; //Field offset: 0x88
	private IPEndPoint _passiveEndPoint; //Field offset: 0x90
	private TlsStream _tlsStream; //Field offset: 0x98
	private StringBuilder _bannerMessage; //Field offset: 0xA0
	private StringBuilder _welcomeMessage; //Field offset: 0xA8
	private StringBuilder _exitMessage; //Field offset: 0xB0
	private WeakReference _credentials; //Field offset: 0xB8
	private string _currentTypeSetting; //Field offset: 0xC0
	private long _contentLength; //Field offset: 0xC8
	private DateTime _lastModified; //Field offset: 0xD0
	private bool _dataHandshakeStarted; //Field offset: 0xD8
	private string _loginDirectory; //Field offset: 0xE0
	private string _establishedServerDirectory; //Field offset: 0xE8
	private string _requestedServerDirectory; //Field offset: 0xF0
	private Uri _responseUri; //Field offset: 0xF8
	private FtpLoginState _loginState; //Field offset: 0x100
	internal FtpStatusCode StatusCode; //Field offset: 0x104
	internal string StatusLine; //Field offset: 0x108

	internal string BannerMessage
	{
		 get { } //Length: 24
	}

	internal long ContentLength
	{
		 get { } //Length: 8
	}

	internal NetworkCredential Credentials
	{
		 get { } //Length: 168
		 set { } //Length: 140
	}

	internal string ExitMessage
	{
		 get { } //Length: 24
	}

	internal DateTime LastModified
	{
		 get { } //Length: 8
	}

	internal Uri ResponseUri
	{
		 get { } //Length: 8
	}

	internal string WelcomeMessage
	{
		 get { } //Length: 24
	}

	private static FtpControlStream() { }

	internal FtpControlStream(TcpClient client) { }

	internal void AbortConnect() { }

	private static void AcceptCallback(IAsyncResult asyncResult) { }

	protected override PipelineEntry[] BuildCommandsList(WebRequest req) { }

	protected override bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength) { }

	protected override void ClearState() { }

	private static void ConnectCallback(IAsyncResult asyncResult) { }

	protected Socket CreateFtpDataSocket(FtpWebRequest request, Socket templateSocket) { }

	private void CreateFtpListenerSocket(FtpWebRequest request) { }

	private string FormatAddress(IPAddress address, int Port) { }

	private string FormatAddressV6(IPAddress address, int port) { }

	private string FormatFtpCommand(string command, string parameter) { }

	internal string get_BannerMessage() { }

	internal long get_ContentLength() { }

	internal NetworkCredential get_Credentials() { }

	internal string get_ExitMessage() { }

	internal DateTime get_LastModified() { }

	internal Uri get_ResponseUri() { }

	internal string get_WelcomeMessage() { }

	private long GetContentLengthFrom213Response(string responseString) { }

	private DateTime GetLastModifiedFrom213Response(string str) { }

	private string GetLoginDirectory(string str) { }

	private static void GetPathInfo(GetPathOption pathOption, Uri uri, out string path, out string directory, out string filename) { }

	private string GetPortCommandLine(FtpWebRequest request) { }

	private int GetPortV4(string responseString) { }

	private int GetPortV6(string responseString) { }

	private TriState IsFtpDataStreamWriteable() { }

	protected override PipelineInstruction PipelineCallback(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream) { }

	private PipelineInstruction QueueOrCreateDataConection(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream, out bool isSocketReady) { }

	private PipelineInstruction QueueOrCreateFtpDataStream(ref Stream stream) { }

	internal void set_Credentials(NetworkCredential value) { }

	private static void SSLHandshakeCallback(IAsyncResult asyncResult) { }

	private void TryUpdateContentLength(string str) { }

	private void TryUpdateResponseUri(string str, FtpWebRequest request) { }

}

