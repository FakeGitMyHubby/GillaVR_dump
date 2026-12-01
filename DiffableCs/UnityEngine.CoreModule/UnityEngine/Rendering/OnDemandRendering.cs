namespace UnityEngine.Rendering;

public class OnDemandRendering
{
	private static int m_RenderFrameInterval; //Field offset: 0x0

	public static int renderFrameInterval
	{
		 get { } //Length: 88
	}

	private static OnDemandRendering() { }

	public static int get_renderFrameInterval() { }

	internal static void GetRenderFrameInterval(out int frameInterval) { }

}

