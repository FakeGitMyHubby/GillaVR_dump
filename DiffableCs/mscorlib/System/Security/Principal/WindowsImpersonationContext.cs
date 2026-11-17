namespace System.Security.Principal;

[ComVisible(True)]
public class WindowsImpersonationContext : T
{
	private nint _token; //Field offset: 0x10
	private bool undo; //Field offset: 0x18

	internal WindowsImpersonationContext(nint token) { }

	private static bool CloseToken(nint token) { }

	[ComVisible(False)]
	public void Dispose() { }

	private static nint DuplicateToken(nint token) { }

	private static bool RevertToSelf() { }

	private static bool SetCurrentToken(nint token) { }

	public void Undo() { }

}

