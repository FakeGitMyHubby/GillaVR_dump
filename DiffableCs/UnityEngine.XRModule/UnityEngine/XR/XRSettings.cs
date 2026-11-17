namespace UnityEngine.XR;

[NativeConditional("ENABLE_VR")]
[NativeHeader("Modules/XR/ScriptBindings/XR.bindings.h")]
[NativeHeader("Runtime/Interfaces/IVRDevice.h")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
public static class XRSettings
{
	private enum TrackingStateEventType : int
	{
		NodeAdded = null,
		NodeRemoved = null,
		TrackingAcquired = null,
		TrackingLost = null,
	}


	public static bool enabled
	{
		[StaticAccessor("GetIVRDeviceScripting()", 3)]
		 get { } //Length: 40
	}

	[NativeConditional("ENABLE_VR", "RenderTextureDesc()")]
	[NativeName("IntermediateEyeTextureDesc")]
	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static RenderTextureDescriptor eyeTextureDesc
	{
		 get { } //Length: 112
	}

	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static int eyeTextureHeight
	{
		 get { } //Length: 40
	}

	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static int eyeTextureWidth
	{
		 get { } //Length: 40
	}

	[NativeName("Active")]
	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static bool isDeviceActive
	{
		 get { } //Length: 40
	}

	[NativeName("DeviceName")]
	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static string loadedDeviceName
	{
		 get { } //Length: 244
	}

	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static StereoRenderingMode stereoRenderingMode
	{
		 get { } //Length: 40
	}

	public static string[] supportedDevices
	{
		 get { } //Length: 40
	}

	[StaticAccessor("GetIVRDeviceScripting()", 3)]
	public static bool get_enabled() { }

	public static RenderTextureDescriptor get_eyeTextureDesc() { }

	private static void get_eyeTextureDesc_Injected(out RenderTextureDescriptor ret) { }

	public static int get_eyeTextureHeight() { }

	public static int get_eyeTextureWidth() { }

	public static bool get_isDeviceActive() { }

	public static string get_loadedDeviceName() { }

	private static void get_loadedDeviceName_Injected(out ManagedSpanWrapper ret) { }

	public static StereoRenderingMode get_stereoRenderingMode() { }

	public static string[] get_supportedDevices() { }

}

