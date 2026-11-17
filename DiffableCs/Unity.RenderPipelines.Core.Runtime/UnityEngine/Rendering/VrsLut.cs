namespace UnityEngine.Rendering;

[DefaultMember("Item")]
public class VrsLut
{
	private const uint Rate1x = null; //Field offset: 0x0
	private const uint Rate2x = null; //Field offset: 0x0
	private const uint Rate4x = null; //Field offset: 0x0
	[SerializeField]
	private Color[] m_Data; //Field offset: 0x10

	public Color Item
	{
		 get { } //Length: 52
		 set { } //Length: 52
	}

	public VrsLut() { }

	public GraphicsBuffer CreateBuffer(bool forVisualization = null) { }

	public static VrsLut CreateDefault() { }

	private uint EncodeShadingRate(uint x, uint y) { }

	public Color get_Item(ShadingRateFragmentSize fragmentSize) { }

	private uint MapFragmentShadingRateToBinary(ShadingRateFragmentSize fs) { }

	public void set_Item(ShadingRateFragmentSize fragmentSize, Color value) { }

}

