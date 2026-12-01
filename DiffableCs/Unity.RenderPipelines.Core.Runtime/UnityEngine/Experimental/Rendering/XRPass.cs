namespace UnityEngine.Experimental.Rendering;

public class XRPass
{
	private readonly List<XRView> m_Views; //Field offset: 0x10
	private readonly XROcclusionMesh m_OcclusionMesh; //Field offset: 0x18
	private readonly XRVisibleMesh m_VisibleMesh; //Field offset: 0x20
	private bool <copyDepth>k__BackingField; //Field offset: 0x28
	private bool <hasMotionVectorPass>k__BackingField; //Field offset: 0x29
	private bool <spaceWarpRightHandedNDC>k__BackingField; //Field offset: 0x2A
	private bool <isLastCameraPass>k__BackingField; //Field offset: 0x2B
	private Vector4 <uvScales>k__BackingField; //Field offset: 0x2C
	private Vector4 <uvOffsets>k__BackingField; //Field offset: 0x3C
	private int <multipassId>k__BackingField; //Field offset: 0x4C
	private int <cullingPassId>k__BackingField; //Field offset: 0x50
	private int <renderTargetScaledWidth>k__BackingField; //Field offset: 0x54
	private int <renderTargetScaledHeight>k__BackingField; //Field offset: 0x58
	private RenderTargetIdentifier <renderTarget>k__BackingField; //Field offset: 0x60
	private RenderTextureDescriptor <renderTargetDesc>k__BackingField; //Field offset: 0x88
	private RenderTargetIdentifier <motionVectorRenderTarget>k__BackingField; //Field offset: 0xC0
	private RenderTextureDescriptor <motionVectorRenderTargetDesc>k__BackingField; //Field offset: 0xE8
	private ScriptableCullingParameters <cullingParams>k__BackingField; //Field offset: 0x120
	private nint <foveatedRenderingInfo>k__BackingField; //Field offset: 0x758
	private float <occlusionMeshScale>k__BackingField; //Field offset: 0x760

	public bool copyDepth
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public ScriptableCullingParameters cullingParams
	{
		 get { } //Length: 16
		private set { } //Length: 12
	}

	public int cullingPassId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool enabled
	{
		 get { } //Length: 24
	}

	public nint foveatedRenderingInfo
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool hasMotionVectorPass
	{
		 get { } //Length: 8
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
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RenderTargetIdentifier motionVectorRenderTarget
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	public RenderTextureDescriptor motionVectorRenderTargetDesc
	{
		 get { } //Length: 36
		private set { } //Length: 36
	}

	public int multipassId
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public float occlusionMeshScale
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public RenderTargetIdentifier renderTarget
	{
		 get { } //Length: 20
		private set { } //Length: 20
	}

	public RenderTextureDescriptor renderTargetDesc
	{
		 get { } //Length: 32
		private set { } //Length: 32
	}

	public int renderTargetScaledHeight
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int renderTargetScaledWidth
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool singlePassEnabled
	{
		 get { } //Length: 24
	}

	public bool spaceWarpRightHandedNDC
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool supportsFoveatedRendering
	{
		 get { } //Length: 180
	}

	public Vector4 uvOffsets
	{
		 get { } //Length: 12
		private set { } //Length: 12
	}

	public Vector4 uvScales
	{
		 get { } //Length: 12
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

	public bool get_copyDepth() { }

	public ScriptableCullingParameters get_cullingParams() { }

	public int get_cullingPassId() { }

	public bool get_enabled() { }

	public nint get_foveatedRenderingInfo() { }

	public bool get_hasMotionVectorPass() { }

	public bool get_hasValidOcclusionMesh() { }

	public bool get_hasValidVisibleMesh() { }

	public ColorGamut get_hdrDisplayOutputColorGamut() { }

	public HDRDisplayInformation get_hdrDisplayOutputInformation() { }

	public bool get_isFirstCameraPass() { }

	public bool get_isHDRDisplayOutputActive() { }

	public bool get_isLastCameraPass() { }

	public RenderTargetIdentifier get_motionVectorRenderTarget() { }

	public RenderTextureDescriptor get_motionVectorRenderTargetDesc() { }

	public int get_multipassId() { }

	public float get_occlusionMeshScale() { }

	public RenderTargetIdentifier get_renderTarget() { }

	public RenderTextureDescriptor get_renderTargetDesc() { }

	public int get_renderTargetScaledHeight() { }

	public int get_renderTargetScaledWidth() { }

	public bool get_singlePassEnabled() { }

	public bool get_spaceWarpRightHandedNDC() { }

	public bool get_supportsFoveatedRendering() { }

	public Vector4 get_uvOffsets() { }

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

	private void set_copyDepth(bool value) { }

	private void set_cullingParams(ScriptableCullingParameters value) { }

	private void set_cullingPassId(int value) { }

	private void set_foveatedRenderingInfo(nint value) { }

	private void set_hasMotionVectorPass(bool value) { }

	private void set_isLastCameraPass(bool value) { }

	private void set_motionVectorRenderTarget(RenderTargetIdentifier value) { }

	private void set_motionVectorRenderTargetDesc(RenderTextureDescriptor value) { }

	private void set_multipassId(int value) { }

	private void set_occlusionMeshScale(float value) { }

	private void set_renderTarget(RenderTargetIdentifier value) { }

	private void set_renderTargetDesc(RenderTextureDescriptor value) { }

	private void set_renderTargetScaledHeight(int value) { }

	private void set_renderTargetScaledWidth(int value) { }

	private void set_spaceWarpRightHandedNDC(bool value) { }

	private void set_uvOffsets(Vector4 value) { }

	private void set_uvScales(Vector4 value) { }

	public void StartSinglePass(IRasterCommandBuffer cmd) { }

	public void StartSinglePass(CommandBuffer cmd) { }

	public void StopSinglePass(CommandBuffer cmd) { }

	public void StopSinglePass(BaseCommandBuffer cmd) { }

	internal void UpdateCombinedOcclusionMesh() { }

}

