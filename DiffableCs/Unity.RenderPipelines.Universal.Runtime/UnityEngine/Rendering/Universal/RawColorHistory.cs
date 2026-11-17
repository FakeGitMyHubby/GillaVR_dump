namespace UnityEngine.Rendering.Universal;

public sealed class RawColorHistory : CameraHistoryItem
{
	private static readonly string[] m_Names; //Field offset: 0x0
	private int[] m_Ids; //Field offset: 0x20
	private RenderTextureDescriptor m_Descriptor; //Field offset: 0x28
	private Hash128 m_DescKey; //Field offset: 0x60

	private static RawColorHistory() { }

	public RawColorHistory() { }

	private void Alloc(ref RenderTextureDescriptor desc, bool xrMultipassEnabled) { }

	public RTHandle GetCurrentTexture(int eyeIndex = null) { }

	internal RenderTextureDescriptor GetHistoryDescriptor(ref RenderTextureDescriptor cameraDesc) { }

	public RTHandle GetPreviousTexture(int eyeIndex = null) { }

	private bool IsAllocated() { }

	private bool IsDirty(ref RenderTextureDescriptor desc) { }

	public override void OnCreate(BufferedRTHandleSystem owner, uint typeId) { }

	public override void Reset() { }

	internal bool Update(ref RenderTextureDescriptor cameraDesc, bool xrMultipassEnabled = null) { }

}

