namespace Fusion;

public class StartGameResult
{
	private ShutdownReason <ShutdownReason>k__BackingField; //Field offset: 0x10
	private string <ErrorMessage>k__BackingField; //Field offset: 0x18
	private string <StackTrace>k__BackingField; //Field offset: 0x20

	public string ErrorMessage
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool Ok
	{
		 get { } //Length: 16
	}

	public ShutdownReason ShutdownReason
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public string StackTrace
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	internal StartGameResult(ShutdownReason reason = null, string message = null, string stackTrace = null) { }

	internal static StartGameResult BuildGameResultFromException(Exception e) { }

	public string get_ErrorMessage() { }

	public bool get_Ok() { }

	public ShutdownReason get_ShutdownReason() { }

	public string get_StackTrace() { }

	private void set_ErrorMessage(string value) { }

	private void set_ShutdownReason(ShutdownReason value) { }

	private void set_StackTrace(string value) { }

	public override string ToString() { }

}

