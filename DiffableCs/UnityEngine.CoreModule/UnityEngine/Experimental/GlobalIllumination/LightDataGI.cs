namespace UnityEngine.Experimental.GlobalIllumination;

[UsedByNativeCode]
public struct LightDataGI
{
	public EntityId entityId; //Field offset: 0x0
	public EntityId cookieTextureEntityId; //Field offset: 0x8
	public float cookieScale; //Field offset: 0x10
	public LinearColor color; //Field offset: 0x14
	public LinearColor indirectColor; //Field offset: 0x24
	public Quaternion orientation; //Field offset: 0x34
	public Vector3 position; //Field offset: 0x44
	public float range; //Field offset: 0x50
	public float coneAngle; //Field offset: 0x54
	public float innerConeAngle; //Field offset: 0x58
	public float shape0; //Field offset: 0x5C
	public float shape1; //Field offset: 0x60
	public LightType type; //Field offset: 0x64
	public LightMode mode; //Field offset: 0x65
	public byte shadow; //Field offset: 0x66
	public FalloffType falloff; //Field offset: 0x67

	public void Init(ref DirectionalLight light, ref Cookie cookie) { }

	public void Init(ref PointLight light, ref Cookie cookie) { }

	public void Init(ref SpotLight light, ref Cookie cookie) { }

	public void Init(ref RectangleLight light, ref Cookie cookie) { }

	public void Init(ref DiscLight light, ref Cookie cookie) { }

	public void Init(ref DirectionalLight light) { }

	public void Init(ref PointLight light) { }

	public void Init(ref SpotLight light) { }

	public void InitNoBake(EntityId lightEntityId) { }

}

