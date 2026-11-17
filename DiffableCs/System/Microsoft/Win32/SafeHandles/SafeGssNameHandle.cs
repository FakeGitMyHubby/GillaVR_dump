namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeGssNameHandle : SafeHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 16
	}

	public static SafeGssNameHandle CreatePrincipal(string name) { }

	public static SafeGssNameHandle CreateUser(string name) { }

	public override bool get_IsInvalid() { }

	protected override bool ReleaseHandle() { }

}

