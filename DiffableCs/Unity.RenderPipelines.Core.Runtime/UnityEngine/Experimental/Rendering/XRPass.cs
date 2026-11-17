namespace UnityEngine.Experimental.Rendering;

public class XRPass
{
	private readonly List<XRView> m_Views; //Field offset: 0x10
	private readonly XROcclusionMesh m_OcclusionMesh; //Field offset: 0x18
	private readonly XRVisibleMesh m_VisibleMesh; //Field offset: 0x20
	[CompilerGenerated]
	private bool <copyDepth>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <hasMotionVectorPass>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <spaceWarpRightHandedNDC>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <isLastCameraPass>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private Vector4 <uvScales>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Vector4 <uvOffsets>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private int <multipassId>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private int <cullingPassId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private int <renderTargetScaledWidth>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private int <renderTargetScaledHeight>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private RenderTargetIdentifier <renderTarget>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private RenderTextureDescriptor <renderTargetDesc>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private RenderTargetIdentifier <motionVectorRenderTarget>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private RenderTextureDescriptor <motionVectorRenderTargetDesc>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private ScriptableCullingParameters <cullingParams>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private nint <foveatedRenderingInfo>k__BackingField; //Field offset: 0x758
	[CompilerGenerated]
	private float <occlusionMeshScale>k__BackingField; //Field offset: 0x760

	public bool copyDepth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ScriptableCullingParameters cullingParams
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public int cullingPassId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool enabled
	{
		 get { } //Length: 24
	}

	public nint foveatedRenderingInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool hasMotionVectorPass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool hasValidOcclusionMesh
	{
		 get { } //Length: 20
	}

	public bool hasValidVisibleMesh
	{
		 get { } //Length: 176
	}

	public ColorGamut hdrDisplayOutputColorGamut
	{
		 get { } //Length: 172
	}

	public HDRDisplayInformation hdrDisplayOutputInformation
	{
		 get { } //Length: 548
	}

	public bool isFirstCameraPass
	{
		 get { } //Length: 16
	}

	public bool isHDRDisplayOutputActive
	{
		 get { } //Length: 172
	}

	public bool isLastCameraPass
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RenderTargetIdentifier motionVectorRenderTarget
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public RenderTextureDescriptor motionVectorRenderTargetDesc
	{
		[CompilerGenerated]
		 get { } //Length: 36
		[CompilerGenerated]
		private set { } //Length: 36
	}

	public int multipassId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public float occlusionMeshScale
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public RenderTargetIdentifier renderTarget
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		private set { } //Length: 20
	}

	public RenderTextureDescriptor renderTargetDesc
	{
		[CompilerGenerated]
		 get { } //Length: 32
		[CompilerGenerated]
		private set { } //Length: 32
	}

	public int renderTargetScaledHeight
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public int renderTargetScaledWidth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool singlePassEnabled
	{
		 get { } //Length: 24
	}

	public bool spaceWarpRightHandedNDC
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public bool supportsFoveatedRendering
	{
		 get { } //Length: 180
	}

	public Vector4 uvOffsets
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public Vector4 uvScales
	{
		[CompilerGenerated]
		 get { } //Length: 12
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public int viewCount
	{
		 get { } //Length: 72
	}

	public XRPass() { }

	internal void AddView(XRView xrView) { }

	public Vector4 ApplyXRViewCenterOffset(Vector2 center) { }

	internal void AssignCullingParams(int cullingPassId, ScriptableCullingParameters cullingParams) { }

	internal void AssignView(int viewId, XRView xrView) { }

	public static XRPass CreateDefault(XRPassCreateInfo createInfo) { }

	[CompilerGenerated]
	public bool get_copyDepth() { }

	[CompilerGenerated]
	public ScriptableCullingParameters get_cullingParams() { }

	[CompilerGenerated]
	public int get_cullingPassId() { }

	public bool get_enabled() { }

	[CompilerGenerated]
	public nint get_foveatedRenderingInfo() { }

	[CompilerGenerated]
	public bool get_hasMotionVectorPass() { }

	public bool get_hasValidOcclusionMesh() { }

	public bool get_hasValidVisibleMesh() { }

	public ColorGamut get_hdrDisplayOutputColorGamut() { }

	public HDRDisplayInformation get_hdrDisplayOutputInformation() { }

	public bool get_isFirstCameraPass() { }

	public bool get_isHDRDisplayOutputActive() { }

	[CompilerGenerated]
	public bool get_isLastCameraPass() { }

	[CompilerGenerated]
	public RenderTargetIdentifier get_motionVectorRenderTarget() { }

	[CompilerGenerated]
	public RenderTextureDescriptor get_motionVectorRenderTargetDesc() { }

	[CompilerGenerated]
	public int get_multipassId() { }

	[CompilerGenerated]
	public float get_occlusionMeshScale() { }

	[CompilerGenerated]
	public RenderTargetIdentifier get_renderTarget() { }

	[CompilerGenerated]
	public RenderTextureDescriptor get_renderTargetDesc() { }

	[CompilerGenerated]
	public int get_renderTargetScaledHeight() { }

	[CompilerGenerated]
	public int get_renderTargetScaledWidth() { }

	public bool get_singlePassEnabled() { }

	[CompilerGenerated]
	public bool get_spaceWarpRightHandedNDC() { }

	public bool get_supportsFoveatedRendering() { }

	[CompilerGenerated]
	public Vector4 get_uvOffsets() { }

	[CompilerGenerated]
	public Vector4 get_uvScales() { }

	public int get_viewCount() { }

	public Mesh GetOcclusionMesh(int viewIndex = null) { }

	public Matrix4x4 GetPrevViewMatrix(int viewIndex = null) { }

	public bool GetPrevViewValid(int viewIndex = null) { }

	public Matrix4x4 GetProjMatrix(int viewIndex = null) { }

	public int GetTextureArraySlice(int viewIndex = null) { }

	public Matrix4x4 GetViewMatrix(int viewIndex = null) { }

	public Rect GetViewport(int viewIndex = null) { }

	public Mesh GetVisibleMesh(int viewIndex = null) { }

	public void InitBase(XRPassCreateInfo createInfo) { }

	public virtual void Release() { }

	public void RenderDebugXRViewsFrustum() { }

	public void RenderOcclusionMesh(RasterCommandBuffer cmd, bool renderIntoTexture = null) { }

	public void RenderOcclusionMesh(CommandBuffer cmd, bool renderIntoTexture = null) { }

	public void RenderVisibleMeshCustomMaterial(CommandBuffer cmd, float occlusionMeshScale, Material material, MaterialPropertyBlock materialBlock, int shaderPass = null, bool renderIntoTexture = null) { }

	public void RenderVisibleMeshCustomMaterial(RasterCommandBuffer cmd, float occlusionMeshScale, Material material, MaterialPropertyBlock materialBlock, int shaderPass, bool renderIntoTexture = null) { }

	[CompilerGenerated]
	private void set_copyDepth(bool value) { }

	[CompilerGenerated]
	private void set_cullingParams(ScriptableCullingParameters value) { }

	[CompilerGenerated]
	private void set_cullingPassId(int value) { }

	[CompilerGenerated]
	private void set_foveatedRenderingInfo(nint value) { }

	[CompilerGenerated]
	private void set_hasMotionVectorPass(bool value) { }

	[CompilerGenerated]
	private void set_isLastCameraPass(bool value) { }

	[CompilerGenerated]
	private void set_motionVectorRenderTarget(RenderTargetIdentifier value) { }

	[CompilerGenerated]
	private void set_motionVectorRenderTargetDesc(RenderTextureDescriptor value) { }

	[CompilerGenerated]
	private void set_multipassId(int value) { }

	[CompilerGenerated]
	private void set_occlusionMeshScale(float value) { }

	[CompilerGenerated]
	private void set_renderTarget(RenderTargetIdentifier value) { }

	[CompilerGenerated]
	private void set_renderTargetDesc(RenderTextureDescriptor value) { }

	[CompilerGenerated]
	private void set_renderTargetScaledHeight(int value) { }

	[CompilerGenerated]
	private void set_renderTargetScaledWidth(int value) { }

	[CompilerGenerated]
	private void set_spaceWarpRightHandedNDC(bool value) { }

	[CompilerGenerated]
	private void set_uvOffsets(Vector4 value) { }

	[CompilerGenerated]
	private void set_uvScales(Vector4 value) { }

	public void StartSinglePass(IRasterCommandBuffer cmd) { }

	public void StartSinglePass(CommandBuffer cmd) { }

	public void StopSinglePass(CommandBuffer cmd) { }

	public void StopSinglePass(BaseCommandBuffer cmd) { }

	internal void UpdateCombinedOcclusionMesh() { }

}

