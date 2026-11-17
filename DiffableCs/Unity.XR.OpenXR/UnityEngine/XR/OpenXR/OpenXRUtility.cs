namespace UnityEngine.XR.OpenXR;

public static class OpenXRUtility
{
	private static readonly List<XRDisplaySubsystem> s_DisplaySubsystems; //Field offset: 0x0
	private const string LibraryName = null; //Field offset: 0x0

	public static bool IsSessionFocused
	{
		 get { } //Length: 76
	}

	public static bool IsUserPresent
	{
		 get { } //Length: 76
	}

	private static OpenXRUtility() { }

	public static Pose ComputePoseToWorldSpace(Transform t, Camera camera) { }

	public static bool get_IsSessionFocused() { }

	public static bool get_IsUserPresent() { }

	internal static XRDisplaySubsystem GetFirstDisplaySubsystem() { }

	private static bool Internal_GetUserPresence() { }

	private static bool Internal_IsSessionFocused() { }

	private static Pose Inverse(Pose p) { }

}

