namespace UnityEngine.XR.OpenXR.Input;

[InputControlLayout(displayName = "OpenXR Action Map")]
[Preserve]
public abstract class OpenXRDevice : InputDevice
{

	protected OpenXRDevice() { }

	protected override void FinishSetup() { }

}

