namespace UnityEngine.Rendering.Universal;

public class UniversalCameraHistory : T, AlignOfHelper<SplitInfo>, T, AlignOfHelper<GeoPoolEntrySlot>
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
	[CompilerGenerated]
	private HistoryRequestDelegate OnGatherHistoryRequests; //Field offset: 0x28

	public event HistoryRequestDelegate OnGatherHistoryRequests
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	internal UniversalCameraHistory() { }

	[CompilerGenerated]
	public void add_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public void Dispose() { }

	internal void GatherHistoryRequests() { }

	public Type GetHistoryForRead() { }

	public Type GetHistoryForWrite() { }

	public bool IsAccessRequested() { }

	private bool IsValid(int i) { }

	private bool IsValidRequest(int i) { }

	public bool IsWritten() { }

	internal void ReleaseUnusedHistory() { }

	[CompilerGenerated]
	public void remove_OnGatherHistoryRequests(HistoryRequestDelegate value) { }

	public void RequestAccess() { }

	internal void SwapAndSetReferenceSize(int cameraWidth, int cameraHeight) { }

}

