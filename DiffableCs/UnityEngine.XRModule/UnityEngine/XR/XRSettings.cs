namespace UnityEngine.XR;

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
		 get { } //Length: 40
	}

	public static RenderTextureDescriptor eyeTextureDesc
	{
		 get { } //Length: 112
	}

	public static int eyeTextureHeight
	{
		 get { } //Length: 40
	}

	public static int eyeTextureWidth
	{
		 get { } //Length: 40
	}

	public static bool isDeviceActive
	{
		 get { } //Length: 40
	}

	public static string loadedDeviceName
	{
		 get { } //Length: 244
	}

	public static StereoRenderingMode stereoRenderingMode
	{
		 get { } //Length: 40
	}

	public static string[] supportedDevices
	{
		 get { } //Length: 40
	}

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

