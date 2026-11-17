namespace UnityEngine.Rendering.Universal;

internal class ValidationHandler
{
	private string k_ErrorMesssageHowToResolve; //Field offset: 0x10
	private OnTileValidationLayer m_OnTileValidationLayer; //Field offset: 0x18
	[CompilerGenerated]
	private bool <active>k__BackingField; //Field offset: 0x20

	public bool active
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ValidationHandler(bool onTileValidation) { }

	[CompilerGenerated]
	public bool get_active() { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void OnBeforeGBuffers(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void OnBeforeRendering(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	[Conditional("DEVELOPMENT_BUILD")]
	[Conditional("UNITY_EDITOR")]
	public void OnBeginRenderGraphFrame() { }

	[CompilerGenerated]
	public void set_active(bool value) { }

}

