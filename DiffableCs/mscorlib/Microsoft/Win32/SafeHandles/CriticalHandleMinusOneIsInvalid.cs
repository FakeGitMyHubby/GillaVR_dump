namespace Microsoft.Win32.SafeHandles;

public abstract class CriticalHandleMinusOneIsInvalid : CriticalHandle
{

	public override bool IsInvalid
	{
		 get { } //Length: 56
	}

	[ReliabilityContract(3, 1)]
	protected CriticalHandleMinusOneIsInvalid() { }

	public override bool get_IsInvalid() { }

}

