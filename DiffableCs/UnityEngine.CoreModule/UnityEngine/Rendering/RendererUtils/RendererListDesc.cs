namespace UnityEngine.Rendering.RendererUtils;

public struct RendererListDesc
{
	private static readonly ShaderTagId s_EmptyName; //Field offset: 0x0
	public SortingCriteria sortingCriteria; //Field offset: 0x0
	public PerObjectData rendererConfiguration; //Field offset: 0x4
	public RenderQueueRange renderQueueRange; //Field offset: 0x8
	public Nullable<RenderStateBlock> stateBlock; //Field offset: 0x10
	public Shader overrideShader; //Field offset: 0x80
	public Material overrideMaterial; //Field offset: 0x88
	public bool excludeObjectMotionVectors; //Field offset: 0x90
	public int layerMask; //Field offset: 0x94
	public uint renderingLayerMask; //Field offset: 0x98
	private uint <batchLayerMask>k__BackingField; //Field offset: 0x9C
	public int overrideMaterialPassIndex; //Field offset: 0xA0
	public int overrideShaderPassIndex; //Field offset: 0xA4
	private CullingResults <cullingResult>k__BackingField; //Field offset: 0xA8
	private Camera <camera>k__BackingField; //Field offset: 0xB8
	private ShaderTagId <passName>k__BackingField; //Field offset: 0xC0
	private ShaderTagId[] <passNames>k__BackingField; //Field offset: 0xC8

	public uint batchLayerMask
	{
		 get { } //Length: 8
	}

	internal Camera camera
	{
		 get { } //Length: 8
	}

	internal CullingResults cullingResult
	{
		 get { } //Length: 12
	}

	internal ShaderTagId passName
	{
		 get { } //Length: 8
	}

	internal ShaderTagId[] passNames
	{
		 get { } //Length: 8
	}

	private static RendererListDesc() { }

	public static RendererListParams ConvertToParameters(in RendererListDesc desc) { }

	public uint get_batchLayerMask() { }

	internal Camera get_camera() { }

	internal CullingResults get_cullingResult() { }

	internal ShaderTagId get_passName() { }

	internal ShaderTagId[] get_passNames() { }

	public bool IsValid() { }

}

