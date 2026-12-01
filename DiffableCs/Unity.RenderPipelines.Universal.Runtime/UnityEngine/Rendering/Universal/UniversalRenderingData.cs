namespace UnityEngine.Rendering.Universal;

public class UniversalRenderingData : ContextItem
{
	public CullingResults cullResults; //Field offset: 0x10
	public bool supportsDynamicBatching; //Field offset: 0x20
	public PerObjectData perObjectData; //Field offset: 0x24
	private RenderingMode <renderingMode>k__BackingField; //Field offset: 0x28
	private LayerMask <prepassLayerMask>k__BackingField; //Field offset: 0x2C
	private LayerMask <opaqueLayerMask>k__BackingField; //Field offset: 0x30
	private LayerMask <transparentLayerMask>k__BackingField; //Field offset: 0x34
	private bool <stencilLodCrossFadeEnabled>k__BackingField; //Field offset: 0x38

	public LayerMask opaqueLayerMask
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public LayerMask prepassLayerMask
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public RenderingMode renderingMode
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public bool stencilLodCrossFadeEnabled
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public LayerMask transparentLayerMask
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public UniversalRenderingData() { }

	public LayerMask get_opaqueLayerMask() { }

	public LayerMask get_prepassLayerMask() { }

	public RenderingMode get_renderingMode() { }

	public bool get_stencilLodCrossFadeEnabled() { }

	public LayerMask get_transparentLayerMask() { }

	public override void Reset() { }

	internal void set_opaqueLayerMask(LayerMask value) { }

	internal void set_prepassLayerMask(LayerMask value) { }

	internal void set_renderingMode(RenderingMode value) { }

	internal void set_stencilLodCrossFadeEnabled(bool value) { }

	internal void set_transparentLayerMask(LayerMask value) { }

}

