namespace UnityEngine.Rendering;

public struct RenderTargetBlendState : AlignOfHelper<UnsafeList<PassOutputData>>
{
	private byte m_WriteMask; //Field offset: 0x0
	private byte m_SourceColorBlendMode; //Field offset: 0x1
	private byte m_DestinationColorBlendMode; //Field offset: 0x2
	private byte m_SourceAlphaBlendMode; //Field offset: 0x3
	private byte m_DestinationAlphaBlendMode; //Field offset: 0x4
	private byte m_ColorBlendOperation; //Field offset: 0x5
	private byte m_AlphaBlendOperation; //Field offset: 0x6
	private byte m_Padding; //Field offset: 0x7

	public static RenderTargetBlendState defaultValue
	{
		 get { } //Length: 12
	}

	public RenderTargetBlendState(ColorWriteMask writeMask = null, BlendMode sourceColorBlendMode = null, BlendMode destinationColorBlendMode = null, BlendMode sourceAlphaBlendMode = null, BlendMode destinationAlphaBlendMode = null, BlendOp colorBlendOperation = null, BlendOp alphaBlendOperation = null) { }

	public bool Equals(RenderTargetBlendState other) { }

	public override bool Equals(object obj) { }

	public static RenderTargetBlendState get_defaultValue() { }

	public override int GetHashCode() { }

}

