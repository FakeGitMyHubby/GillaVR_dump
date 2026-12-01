namespace UnityEngine.InputSystem.XR;

public class XRController : TrackedDevice
{

	public static XRController leftHand
	{
		 get { } //Length: 160
	}

	public static XRController rightHand
	{
		 get { } //Length: 160
	}

	public XRController() { }

	protected override void FinishSetup() { }

	public static XRController get_leftHand() { }

	public static XRController get_rightHand() { }

}

