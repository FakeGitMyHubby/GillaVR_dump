namespace UnityEngine;

public struct WebCamDevice
{
	internal string m_Name; //Field offset: 0x0
	internal string m_DepthCameraName; //Field offset: 0x8
	internal int m_Flags; //Field offset: 0x10
	internal WebCamKind m_Kind; //Field offset: 0x14
	internal Resolution[] m_Resolutions; //Field offset: 0x18

	private static void ReconstructArrayElementRaw(WebCamDevice[] array, int i, object name, object depthCameraName, int flags, WebCamKind kind, Resolution[] resolutions) { }

}

