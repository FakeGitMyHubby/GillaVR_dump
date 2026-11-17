namespace Microsoft.Win32.SafeHandles;

internal class SafeGssCredHandle : SafeHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 16
	}

	private SafeGssCredHandle() { }

	public static SafeGssCredHandle Create(string username, string password, bool isNtlmOnly) { }

	public override bool get_IsInvalid() { }

	protected override bool ReleaseHandle() { }

}

