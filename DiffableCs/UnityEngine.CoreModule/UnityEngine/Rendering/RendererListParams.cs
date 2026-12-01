namespace UnityEngine.Rendering;

public struct RendererListParams : KeyValuePair<ValueTuple<__Canon, __Il2CppByteEnum>, __Canon>
{
	public static readonly RendererListParams Invalid; //Field offset: 0x0
	public CullingResults cullingResults; //Field offset: 0x0
	public DrawingSettings drawSettings; //Field offset: 0x10
	public FilteringSettings filteringSettings; //Field offset: 0xF0
	public ShaderTagId tagName; //Field offset: 0x110
	public bool isPassTagName; //Field offset: 0x114
	public Nullable<NativeArray<ShaderTagId>> tagValues; //Field offset: 0x118
	public Nullable<NativeArray<RenderStateBlock>> stateBlocks; //Field offset: 0x130

	internal int numStateBlocks
	{
		 get { } //Length: 108
	}

	internal nint stateBlocksPtr
	{
		 get { } //Length: 128
	}

	internal nint tagsValuePtr
	{
		 get { } //Length: 128
	}

	public RendererListParams(CullingResults cullingResults, DrawingSettings drawSettings, FilteringSettings filteringSettings) { }

	public bool Equals(RendererListParams other) { }

	public override bool Equals(object obj) { }

	internal int get_numStateBlocks() { }

	internal nint get_stateBlocksPtr() { }

	internal nint get_tagsValuePtr() { }

	public override int GetHashCode() { }

	internal void Validate() { }

}

