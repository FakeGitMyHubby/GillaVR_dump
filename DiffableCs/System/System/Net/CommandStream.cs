namespace System.Net;

internal class CommandStream : NetworkStreamWrapper
{
	[Flags]
	internal enum PipelineEntryFlags : int
	{
		UserCommand = null,
		GiveDataStream = null,
		CreateDataConnection = null,
		DontLogParameter = null,
	}

	internal enum PipelineInstruction : int
	{
		Abort = null,
		Advance = null,
		Pause = null,
		Reread = null,
		GiveStream = null,
	}

	private sealed class ReadOnlyIPAddress : IPAddress
	{

		public ReadOnlyIPAddress(long newAddress) { }

	}

	private static readonly AsyncCallback s_writeCallbackDelegate; //Field offset: 0x0
	private const int CompletedPipeline = null; //Field offset: 0x0
	private const int WaitingForPipeline = null; //Field offset: 0x0
	private static readonly AsyncCallback s_readCallbackDelegate; //Field offset: 0x8
	private bool _recoverableFailure; //Field offset: 0x38
	protected WebRequest _request; //Field offset: 0x40
	protected bool _isAsync; //Field offset: 0x48
	private bool _aborted; //Field offset: 0x49
	protected PipelineEntry[] _commands; //Field offset: 0x50
	protected int _index; //Field offset: 0x58
	private bool _doRead; //Field offset: 0x5C
	private bool _doSend; //Field offset: 0x5D
	private ResponseDescription _currentResponseDescription; //Field offset: 0x60
	protected string _abortReason; //Field offset: 0x68
	private string _buffer; //Field offset: 0x70
	private Encoding _encoding; //Field offset: 0x78
	private Decoder _decoder; //Field offset: 0x80

	protected Encoding Encoding
	{
		 get { } //Length: 8
		 set { } //Length: 80
	}

	internal bool RecoverableFailure
	{
		 get { } //Length: 8
	}

	private static CommandStream() { }

	internal CommandStream(TcpClient client) { }

	internal virtual void Abort(Exception e) { }

	protected virtual PipelineEntry[] BuildCommandsList(WebRequest request) { }

	internal void CheckContinuePipeline() { }

	protected virtual bool CheckValid(ResponseDescription response, ref int validThrough, ref int completeLength) { }

	protected virtual void ClearState() { }

	protected Stream ContinueCommandPipeline() { }

	protected override void Dispose(bool disposing) { }

	protected Exception GenerateException(string message, WebExceptionStatus status, Exception innerException) { }

	protected Exception GenerateException(FtpStatusCode code, string statusDescription, Exception innerException) { }

	protected Encoding get_Encoding() { }

	internal bool get_RecoverableFailure() { }

	protected void InitCommandPipeline(WebRequest request, PipelineEntry[] commands, bool isAsync) { }

	protected void InvokeRequestCallback(object obj) { }

	protected void MarkAsRecoverableFailure() { }

	protected virtual PipelineInstruction PipelineCallback(PipelineEntry entry, ResponseDescription response, bool timeout, ref Stream stream) { }

	private bool PostReadCommandProcessing(ref Stream stream) { }

	private bool PostSendCommandProcessing(ref Stream stream) { }

	private static void ReadCallback(IAsyncResult asyncResult) { }

	private ResponseDescription ReceiveCommandResponse() { }

	private void ReceiveCommandResponseCallback(ReceiveState state, int bytesRead) { }

	protected void set_Encoding(Encoding value) { }

	internal Stream SubmitRequest(WebRequest request, bool isAsync, bool readInitalResponseOnConnect) { }

	private static void WriteCallback(IAsyncResult asyncResult) { }

}

