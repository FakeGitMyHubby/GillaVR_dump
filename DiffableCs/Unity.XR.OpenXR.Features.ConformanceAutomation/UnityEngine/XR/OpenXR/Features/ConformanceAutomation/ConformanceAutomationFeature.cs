namespace UnityEngine.XR.OpenXR.Features.ConformanceAutomation;

public class ConformanceAutomationFeature : OpenXRFeature
{
	public const string featureId = null; //Field offset: 0x0
	private static ulong xrInstance; //Field offset: 0x0
	private const string ExtLib = null; //Field offset: 0x0
	private static ulong xrSession; //Field offset: 0x8

	public ConformanceAutomationFeature() { }

	public static bool ConformanceAutomationSetActive(string interactionProfile, string topLevelPath, bool isActive) { }

	public static bool ConformanceAutomationSetBool(string topLevelPath, string inputSourcePath, bool state) { }

	public static bool ConformanceAutomationSetFloat(string topLevelPath, string inputSourcePath, float state) { }

	public static bool ConformanceAutomationSetPose(string topLevelPath, string inputSourcePath, Vector3 position, Quaternion orientation) { }

	public static bool ConformanceAutomationSetVec2(string topLevelPath, string inputSourcePath, Vector2 state) { }

	public static bool ConformanceAutomationSetVelocity(string topLevelPath, string inputSourcePath, bool linearValid, Vector3 linear, bool angularValid, Vector3 angular) { }

	private static void initialize(nint xrGetInstanceProcAddr, ulong xrInstance) { }

	protected internal override bool OnInstanceCreate(ulong instance) { }

	protected internal override void OnInstanceDestroy(ulong xrInstance) { }

	protected internal override void OnSessionCreate(ulong xrSessionId) { }

	protected internal override void OnSessionDestroy(ulong xrSessionId) { }

	private static bool xrSetInputDeviceActiveEXT(ulong xrSession, ulong interactionProfile, ulong topLevelPath, bool isActive) { }

	private static bool xrSetInputDeviceLocationEXT(ulong xrSession, ulong topLevelPath, ulong inputSourcePath, ulong space, XrPosef pose) { }

	private static bool xrSetInputDeviceStateBoolEXT(ulong xrSession, ulong topLevelPath, ulong inputSourcePath, bool state) { }

	private static bool xrSetInputDeviceStateFloatEXT(ulong xrSession, ulong topLevelPath, ulong inputSourcePath, float state) { }

	private static bool xrSetInputDeviceStateVector2fEXT(ulong xrSession, ulong topLevelPath, ulong inputSourcePath, XrVector2f state) { }

	private static bool xrSetInputDeviceVelocityUNITY(ulong xrSession, ulong topLevelPath, ulong inputSourcePath, bool linearValid, XrVector3f linear, bool angularValid, XrVector3f angular) { }

}

