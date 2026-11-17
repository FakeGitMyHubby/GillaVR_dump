namespace Unity.RenderPipelines.Core.Runtime.Shared;

internal sealed class OnTileValidationLayer : RenderGraphValidationLayer
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	private const int k_InitialTextureHandleSize = null; //Field offset: 0x0
	private const string k_SetRenderAttachment = null; //Field offset: 0x0
	private const string k_UseTexture = null; //Field offset: 0x0
	private const string k_ErrorMessageHowToResolveDefault = null; //Field offset: 0x0
	private const string k_ErrorMessageValidationIssue = null; //Field offset: 0x0
	private const string k_SetRenderAttachmentDepth = null; //Field offset: 0x0
	private const string k_SetGlobalTextureAfterPass = null; //Field offset: 0x0
	private const int k_TrackedNotYetUsed = null; //Field offset: 0x0
	private const int k_NotTracked = null; //Field offset: 0x0
	private const int k_InitialGlobalTexturesAfterPass = null; //Field offset: 0x0
	private Pass m_CurrentPass; //Field offset: 0x10
	private RenderPassInfo m_LastNonRasterPassInfo; //Field offset: 0x48
	private bool m_InputAttachmentsHaveOnTileResource; //Field offset: 0x58
	private int m_NumberOfPasses; //Field offset: 0x5C
	private int m_LastNonRasterPassIndex; //Field offset: 0x60
	[CompilerGenerated]
	private RenderGraph <renderGraph>k__BackingField; //Field offset: 0x68
	private DynamicArray<int> m_HandleStates; //Field offset: 0x70
	[CompilerGenerated]
	private string <errorMessageHowToResolve>k__BackingField; //Field offset: 0x78

	public string errorMessageHowToResolve
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal RenderGraph renderGraph
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public OnTileValidationLayer() { }

	public void Add(in TextureHandle handle) { }

	private void AddFast(in TextureHandle handle) { }

	public override void Clear() { }

	public override void Dispose() { }

	private void EnsureHandleStateCapacity(in TextureHandle handle) { }

	[CompilerGenerated]
	public string get_errorMessageHowToResolve() { }

	[CompilerGenerated]
	internal RenderGraph get_renderGraph() { }

	private int GetHandleState(in TextureHandle handle) { }

	private int GetLastRasterPass(in TextureHandle handle) { }

	private bool IsTrackedOnTile(in TextureHandle handle) { }

	public override void OnPassAddedBegin(in RenderPassInfo renderPassInfo) { }

	public override void OnPassAddedDispose() { }

	public void Remove(in TextureHandle handle) { }

	[CompilerGenerated]
	public void set_errorMessageHowToResolve(string value) { }

	[CompilerGenerated]
	internal void set_renderGraph(RenderGraph value) { }

	public override void SetGlobalTextureAfterPass(in TextureHandle input, int propertyId) { }

	public override void SetInputAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	private void SetLastRasterPass(in TextureHandle handle, int lastRasterPass) { }

	public override void SetRenderAttachment(TextureHandle tex, int index, AccessFlags flags, int mipLevel, int depthSlice) { }

	public override void SetRenderAttachmentDepth(TextureHandle tex, AccessFlags flags, int mipLevel, int depthSlice) { }

	private void ThrowNoNonRasterPassInBetween(in TextureHandle input) { }

	private void ThrowNotRasterPassException(in TextureHandle input, string methodName) { }

	private void ThrowTextureSamplingException(in TextureHandle input, string methodName) { }

	public override void UseTexture(in TextureHandle input, AccessFlags flags) { }

	private void ValidateNoNonRasterPassInbetween(in TextureHandle input) { }

	private void ValidateRenderAttachment(in TextureHandle tex, string methodName) { }

}

