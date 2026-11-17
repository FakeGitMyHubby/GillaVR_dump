namespace System.Net.Security;

internal abstract class SafeDeleteContext : SafeHandle
{
	private SafeFreeCredentials _credential; //Field offset: 0x20

	public override bool IsInvalid
	{
		 get { } //Length: 16
	}

	protected SafeDeleteContext(SafeFreeCredentials credential) { }

	public override bool get_IsInvalid() { }

	protected override bool ReleaseHandle() { }

}

