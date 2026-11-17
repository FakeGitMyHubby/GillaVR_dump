namespace Microsoft.Win32.SafeHandles;

public abstract class SafeHandleMinusOneIsInvalid : SafeHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 56
	}

	[ReliabilityContract(3, 1)]
	protected SafeHandleMinusOneIsInvalid(bool ownsHandle) { }

	public override bool get_IsInvalid() { }

}

