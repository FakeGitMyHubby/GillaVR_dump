namespace UnityEngine.Rendering;

public struct VisibleLight : KeyValuePair<byte[], Encoding>
{
	private LightType m_LightType; //Field offset: 0x0
	private Color m_FinalColor; //Field offset: 0x4
	private Rect m_ScreenRect; //Field offset: 0x14
	private Matrix4x4 m_LocalToWorldMatrix; //Field offset: 0x24
	private float m_Range; //Field offset: 0x64
	private float m_SpotAngle; //Field offset: 0x68
	private float m_InnerSpotAngle; //Field offset: 0x6C
	private Vector2 m_AreaSize; //Field offset: 0x70
	private float m_ShapeRadius; //Field offset: 0x78
	private EntityId m_EntityId; //Field offset: 0x80
	private VisibleLightFlags m_Flags; //Field offset: 0x88

	public Color finalColor
	{
		 get { } //Length: 12
	}

	public Light light
	{
		 get { } //Length: 140
	}

	public LightType lightType
	{
		 get { } //Length: 8
	}

	public Matrix4x4 localToWorldMatrix
	{
		 get { } //Length: 28
	}

	public float range
	{
		 get { } //Length: 8
	}

	public float spotAngle
	{
		 get { } //Length: 8
	}

	public bool Equals(VisibleLight other) { }

	public override bool Equals(object obj) { }

	public Color get_finalColor() { }

	public Light get_light() { }

	public LightType get_lightType() { }

	public Matrix4x4 get_localToWorldMatrix() { }

	public float get_range() { }

	public float get_spotAngle() { }

	public override int GetHashCode() { }

}

