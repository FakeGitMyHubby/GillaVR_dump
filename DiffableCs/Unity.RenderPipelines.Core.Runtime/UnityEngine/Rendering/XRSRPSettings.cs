namespace UnityEngine.Rendering;

public class XRSRPSettings
{

	public static bool enabled
	{
		 get { } //Length: 8
	}

	public static RenderTextureDescriptor eyeTextureDesc
	{
		 get { } //Length: 120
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
		 get { } //Length: 80
	}

	public static int mirrorViewMode
	{
		 get { } //Length: 96
		 set { } //Length: 112
	}

	public static float occlusionMeshScale
	{
		 get { } //Length: 152
		 set { } //Length: 160
	}

	public static string[] supportedDevices
	{
		 get { } //Length: 84
	}

	public static bool useVisibilityMesh
	{
		 get { } //Length: 164
		 set { } //Length: 156
	}

	public XRSRPSettings() { }

	public static bool get_enabled() { }

	public static RenderTextureDescriptor get_eyeTextureDesc() { }

	public static int get_eyeTextureHeight() { }

	public static int get_eyeTextureWidth() { }

	public static bool get_isDeviceActive() { }

	public static string get_loadedDeviceName() { }

	public static int get_mirrorViewMode() { }

	public static float get_occlusionMeshScale() { }

	public static string[] get_supportedDevices() { }

	public static bool get_useVisibilityMesh() { }

	public static void set_mirrorViewMode(int value) { }

	public static void set_occlusionMeshScale(float value) { }

	public static void set_useVisibilityMesh(bool value) { }

}

