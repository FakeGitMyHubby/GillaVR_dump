namespace UnityEngine.Rendering.Universal;

internal class ValidationHandler
{
	private string k_ErrorMesssageHowToResolve; //Field offset: 0x10
	private OnTileValidationLayer m_OnTileValidationLayer; //Field offset: 0x18
	private bool <active>k__BackingField; //Field offset: 0x20

	public bool active
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ValidationHandler(bool onTileValidation) { }

	public bool get_active() { }

	public void OnBeforeGBuffers(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	public void OnBeforeRendering(RenderGraph renderGraph, UniversalResourceData resourceData) { }

	public void OnBeginRenderGraphFrame() { }

	public void set_active(bool value) { }

}

