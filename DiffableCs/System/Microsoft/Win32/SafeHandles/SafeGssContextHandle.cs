namespace Microsoft.Win32.SafeHandles;

internal sealed class SafeGssContextHandle : SafeHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 16
	}

	public SafeGssContextHandle() { }

	public override bool get_IsInvalid() { }

	protected override bool ReleaseHandle() { }

}

