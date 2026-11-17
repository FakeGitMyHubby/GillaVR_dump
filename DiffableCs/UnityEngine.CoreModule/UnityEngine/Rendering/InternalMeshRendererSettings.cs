namespace UnityEngine.Rendering;

[UsedByNativeCode]
internal struct InternalMeshRendererSettings
{
	public static readonly InternalMeshRendererSettings Default; //Field offset: 0x0
	private uint m_RenderingLayerMask; //Field offset: 0x0
	private ushort m_Data; //Field offset: 0x4
	private byte m_ObjectLayer; //Field offset: 0x6

	internal bool HasTree
	{
		 get { } //Length: 12
	}

	public bool IsPartOfStaticBatch
	{
		 get { } //Length: 12
	}

	public LightProbeUsage LightProbeUsage
	{
		 get { } //Length: 12
	}

	public MotionVectorGenerationMode MotionVectorGenerationMode
	{
		 get { } //Length: 12
	}

	public byte ObjectLayer
	{
		 get { } //Length: 8
	}

	public uint RenderingLayerMask
	{
		 get { } //Length: 8
	}

	public ShadowCastingMode ShadowCastingMode
	{
		 get { } //Length: 12
	}

	public bool SmallMeshCulling
	{
		 get { } //Length: 12
	}

	public bool StaticShadowCaster
	{
		 get { } //Length: 12
	}

	private static InternalMeshRendererSettings() { }

	public InternalMeshRendererSettings(uint renderingLayerMask, byte objectLayer, bool receiveShadows, bool staticShadowCaster, ShadowCastingMode shadowCastingMode, LightProbeUsage lightProbeUsage, MotionVectorGenerationMode motionMode, bool smallMeshCulling, bool isPartOfStaticBatch) { }

	internal bool get_HasTree() { }

	public bool get_IsPartOfStaticBatch() { }

	public LightProbeUsage get_LightProbeUsage() { }

	public MotionVectorGenerationMode get_MotionVectorGenerationMode() { }

	public byte get_ObjectLayer() { }

	public uint get_RenderingLayerMask() { }

	public ShadowCastingMode get_ShadowCastingMode() { }

	public bool get_SmallMeshCulling() { }

	public bool get_StaticShadowCaster() { }

}

