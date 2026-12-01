namespace UnityEngine.Rendering;

public struct RenderStateBlock : KeyValuePair<ValueTuple<__Canon, __Canon>, __Canon>
{
	private BlendState m_BlendState; //Field offset: 0x0
	private RasterState m_RasterState; //Field offset: 0x44
	private DepthState m_DepthState; //Field offset: 0x54
	private StencilState m_StencilState; //Field offset: 0x56
	private int m_StencilReference; //Field offset: 0x64
	private RenderStateMask m_Mask; //Field offset: 0x68

	public BlendState blendState
	{
		 set { } //Length: 8
	}

	public DepthState depthState
	{
		 set { } //Length: 8
	}

	public RenderStateMask mask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RasterState rasterState
	{
		 set { } //Length: 12
	}

	public int stencilReference
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public StencilState stencilState
	{
		 get { } //Length: 16
		 set { } //Length: 12
	}

	public RenderStateBlock(RenderStateMask mask) { }

	public bool Equals(RenderStateBlock other) { }

	public override bool Equals(object obj) { }

	public RenderStateMask get_mask() { }

	public int get_stencilReference() { }

	public StencilState get_stencilState() { }

	public override int GetHashCode() { }

	public void set_blendState(BlendState value) { }

	public void set_depthState(DepthState value) { }

	public void set_mask(RenderStateMask value) { }

	public void set_rasterState(RasterState value) { }

	public void set_stencilReference(int value) { }

	public void set_stencilState(StencilState value) { }

}

