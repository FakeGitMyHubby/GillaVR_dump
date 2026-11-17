namespace UnityEngine.Rendering;

public abstract class RenderPipelineGlobalSettings`2 : RenderPipelineGlobalSettings
{
	private enum Version : int
	{
		Initial = null,
		Count = null,
		Last = null,
	}

	private static Lazy<TGlobalRenderPipelineSettings> s_Instance; //Field offset: 0x0

	public static TGlobalRenderPipelineSettings instance
	{
		 get { } //Length: 140
	}

	private static RenderPipelineGlobalSettings`2() { }

	protected RenderPipelineGlobalSettings`2() { }

	public static TGlobalRenderPipelineSettings get_instance() { }

	public virtual void Reset() { }

}

