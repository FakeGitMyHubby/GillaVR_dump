namespace UnityEngine.TextCore;

public struct GlyphMetrics : PlayFabRequestEvent<RedeemCouponRequest>
{
	private float m_Width; //Field offset: 0x0
	private float m_Height; //Field offset: 0x4
	private float m_HorizontalBearingX; //Field offset: 0x8
	private float m_HorizontalBearingY; //Field offset: 0xC
	private float m_HorizontalAdvance; //Field offset: 0x10

	public float height
	{
		 get { } //Length: 8
	}

	public float horizontalAdvance
	{
		 get { } //Length: 8
	}

	public float horizontalBearingX
	{
		 get { } //Length: 8
	}

	public float horizontalBearingY
	{
		 get { } //Length: 8
	}

	public float width
	{
		 get { } //Length: 8
	}

	public GlyphMetrics(float width, float height, float bearingX, float bearingY, float advance) { }

	public override bool Equals(object obj) { }

	public bool Equals(GlyphMetrics other) { }

	public float get_height() { }

	public float get_horizontalAdvance() { }

	public float get_horizontalBearingX() { }

	public float get_horizontalBearingY() { }

	public float get_width() { }

	public override int GetHashCode() { }

}

