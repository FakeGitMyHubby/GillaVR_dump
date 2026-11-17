namespace UnityEngine.Experimental.Rendering;

public class XRLayout
{
	private struct Axes
	{
		public Vector3 up; //Field offset: 0x0
		public Vector3 right; //Field offset: 0xC
		public Vector3 forward; //Field offset: 0x18

	}

	private readonly List<ValueTuple<Camera, XRPass>> m_ActivePasses; //Field offset: 0x10
	public QuadViewState quadView; //Field offset: 0x18

	public XRLayout() { }

	public void AddCamera(Camera camera, bool enableXR) { }

	internal void AddPass(Camera camera, XRPass xrPass) { }

	internal void Clear() { }

	public List<ValueTuple<Camera, XRPass>> GetActivePasses() { }

	internal void LogDebugInfo() { }

	public void ReconfigurePass(XRPass xrPass, Camera camera) { }

}

