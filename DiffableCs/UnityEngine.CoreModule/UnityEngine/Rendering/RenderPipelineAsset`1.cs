namespace UnityEngine.Rendering;

public abstract class RenderPipelineAsset`1 : RenderPipelineAsset
{

	public sealed override Type pipelineType
	{
		 get { } //Length: 56
	}

	public override string renderPipelineShaderTag
	{
		 get { } //Length: 76
	}

	[Obsolete("This property is obsolete. Use pipelineType instead. #from(23.2)", False)]
	protected internal sealed override Type renderPipelineType
	{
		 get { } //Length: 56
	}

	protected RenderPipelineAsset`1() { }

	public sealed override Type get_pipelineType() { }

	public override string get_renderPipelineShaderTag() { }

	protected internal sealed override Type get_renderPipelineType() { }

}

