namespace UnityEngine.Experimental.GlobalIllumination;

public struct SpotLight
{
	public EntityId entityId; //Field offset: 0x0
	public bool shadow; //Field offset: 0x8
	public LightMode mode; //Field offset: 0x9
	public Vector3 position; //Field offset: 0xC
	public Quaternion orientation; //Field offset: 0x18
	public LinearColor color; //Field offset: 0x28
	public LinearColor indirectColor; //Field offset: 0x38
	public float range; //Field offset: 0x48
	public float sphereRadius; //Field offset: 0x4C
	public float coneAngle; //Field offset: 0x50
	public float innerConeAngle; //Field offset: 0x54
	public FalloffType falloff; //Field offset: 0x58
	public AngularFalloffType angularFalloff; //Field offset: 0x59

}

