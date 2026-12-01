namespace UnityEngine.Rendering.Universal;

public class UniversalCameraHistory : KeyValuePair<RenderTextureFormat, bool>, T, KeyValuePair<Scene, NetworkSceneManagerDefault>, T
{
	private static class TypeId`1
	{
		public static uint value; //Field offset: 0x0

		private static TypeId`1() { }

	}

	private enum Version : int
	{
		Initial = null,
		RenderingLayers = null,
		SoftShadowQuality = null,
		RenderingLayersMask = null,
		Count = null,
	}

	private const int k_ValidVersionCount = null; //Field offset: 0x0
	private static uint s_TypeCount; //Field offset: 0x0
	private Item[] m_Items; //Field offset: 0x10
	private int m_Version; //Field offset: 0x18
	private BufferedRTHandleSystem m_HistoryTextures; //Field offset: 0x20
	private HistoryRequestDelegate OnGatherHistoryRequests; //Field offset: 0x28

	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	internal UniversalCameraHistory() { }

	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public void Dispose() { }

	internal void GatherHistoryRequests() { }

	public T GetHistoryForRead() { }

	public Type GetHistoryForWrite() { }

	public bool IsAccessRequested() { }

	private bool IsValid(int i) { }

	private bool IsValidRequest(int i) { }

	public bool IsWritten() { }

	internal void ReleaseUnusedHistory() { }

	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public void RequestAccess() { }

	internal void SwapAndSetReferenceSize(int cameraWidth, int cameraHeight) { }

}

