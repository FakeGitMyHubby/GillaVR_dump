namespace UnityEngine.UIElements.UIR;

internal class CommandList : T2
{
	private static readonly MemoryLabel k_MemoryLabel; //Field offset: 0x0
	public VisualElement m_Owner; //Field offset: 0x10
	public UIRenderer m_UIRenderer; //Field offset: 0x18
	public PanelRenderer m_PanelRenderer; //Field offset: 0x20
	private readonly nint m_VertexDecl; //Field offset: 0x28
	private readonly nint m_StencilState; //Field offset: 0x30
	public MaterialPropertyBlock constantProps; //Field offset: 0x38
	public GCHandle handle; //Field offset: 0x40
	public Material m_Material; //Field offset: 0x48
	public CommandFlags flags; //Field offset: 0x50
	private NativeList<SerializedCommand> m_Commands; //Field offset: 0x58
	private Vector4[] m_GpuTextureData; //Field offset: 0x60
	private NativeList<DrawBufferRange> m_DrawRanges; //Field offset: 0x68
	private List<MaterialPropertyBlock> m_UserPropBlocks; //Field offset: 0x70
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x78

	public NativeList<DrawBufferRange> ActiveDrawRanges
	{
		 get { } //Length: 8
	}

	public NativeList<SerializedCommand> Commands
	{
		 get { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public nint stencilState
	{
		 get { } //Length: 8
	}

	private static CommandList() { }

	public CommandList(nint vertexDecl, nint stencilState) { }

	public void ApplyBatchProps() { }

	public void ApplyUserProps(MaterialPropertyBlock userProps) { }

	public void Dispose() { }

	protected void Dispose(bool disposing) { }

	public void DrawRanges(GPUBuffer<ushort> ib, GPUBuffer<Vertex> vb, NativeSlice<DrawBufferRange> ranges) { }

	public NativeList<DrawBufferRange> get_ActiveDrawRanges() { }

	public NativeList<SerializedCommand> get_Commands() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	public nint get_stencilState() { }

	public void Init(VisualElement owner, Material material, CommandFlags commandFlags) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	public void SetTexture(int name, Texture texture, int gpuDataOffset, Vector4 gpuData0, Vector4 gpuData1) { }

}

