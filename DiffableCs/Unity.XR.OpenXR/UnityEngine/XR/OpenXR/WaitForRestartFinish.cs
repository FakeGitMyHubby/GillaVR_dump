namespace UnityEngine.XR.OpenXR;

internal sealed class WaitForRestartFinish : CustomYieldInstruction
{
	private float m_Timeout; //Field offset: 0x10

	public override bool keepWaiting
	{
		 get { } //Length: 200
	}

	public WaitForRestartFinish(float timeout = null) { }

	public override bool get_keepWaiting() { }

}

