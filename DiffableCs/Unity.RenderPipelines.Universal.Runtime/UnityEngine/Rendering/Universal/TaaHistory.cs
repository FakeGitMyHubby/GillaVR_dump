namespace UnityEngine.Rendering.Universal;

public sealed class TaaHistory : CameraHistoryItem
{
	private static readonly string[] m_TaaAccumulationNames; //Field offset: 0x0
	private int[] m_TaaAccumulationTextureIds; //Field offset: 0x20
	private int[] m_TaaAccumulationVersions; //Field offset: 0x28
	private RenderTextureDescriptor m_Descriptor; //Field offset: 0x30
	private Hash128 m_DescKey; //Field offset: 0x68

	private static TaaHistory() { }

	public TaaHistory() { }

	private void Alloc(ref RenderTextureDescriptor desc, bool xrMultipassEnabled) { }

	public RTHandle GetAccumulationTexture(int eyeIndex = null) { }

	public int GetAccumulationVersion(int eyeIndex = null) { }

	private bool IsDirty(ref RenderTextureDescriptor desc) { }

	private bool IsValid() { }

	public override void OnCreate(BufferedRTHandleSystem owner, uint typeId) { }

	public override void Reset() { }

	internal void SetAccumulationVersion(int eyeIndex, int version) { }

	internal bool Update(UniversalCameraData cameraData, bool xrMultipassEnabled = null) { }

}

