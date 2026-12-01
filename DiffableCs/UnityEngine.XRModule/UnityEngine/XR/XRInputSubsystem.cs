namespace UnityEngine.XR;

public class XRInputSubsystem
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(XRDisplaySubsystem xrDisplaySubsystem) { }

	}

	private Action<XRInputSubsystem> trackingOriginUpdated; //Field offset: 0x20
	private Action<XRInputSubsystem> boundaryChanged; //Field offset: 0x28

	public XRInputSubsystem() { }

	public TrackingOriginModeFlags GetTrackingOriginMode() { }

	private static TrackingOriginModeFlags GetTrackingOriginMode_Injected(nint _unity_self) { }

	private static void InvokeBoundaryChangedEvent(nint internalPtr) { }

	private static void InvokeTrackingOriginUpdatedEvent(nint internalPtr) { }

}

