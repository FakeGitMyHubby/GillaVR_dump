namespace Fusion;

public class StartGameResult
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private ShutdownReason <ShutdownReason>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <ErrorMessage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <StackTrace>k__BackingField; //Field offset: 0x20

	public string ErrorMessage
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool Ok
	{
		 get { } //Length: 16
	}

	public ShutdownReason ShutdownReason
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string StackTrace
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal StartGameResult(ShutdownReason reason = null, string message = null, string stackTrace = null) { }

	internal static StartGameResult BuildGameResultFromException(Exception e) { }

	[CompilerGenerated]
	public string get_ErrorMessage() { }

	public bool get_Ok() { }

	[CompilerGenerated]
	public ShutdownReason get_ShutdownReason() { }

	[CompilerGenerated]
	public string get_StackTrace() { }

	[CompilerGenerated]
	private void set_ErrorMessage(string value) { }

	[CompilerGenerated]
	private void set_ShutdownReason(ShutdownReason value) { }

	[CompilerGenerated]
	private void set_StackTrace(string value) { }

	public override string ToString() { }

}

