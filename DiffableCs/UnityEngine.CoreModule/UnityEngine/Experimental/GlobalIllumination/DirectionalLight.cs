namespace UnityEngine.Experimental.GlobalIllumination;

public struct DirectionalLight
{
	public EntityId entityId; //Field offset: 0x0
	public bool shadow; //Field offset: 0x8
	public LightMode mode; //Field offset: 0x9
	public Vector3 position; //Field offset: 0xC
	public Quaternion orientation; //Field offset: 0x18
	public LinearColor color; //Field offset: 0x28
	public LinearColor indirectColor; //Field offset: 0x38
	public float penumbraWidthRadian; //Field offset: 0x48
	public Vector3 direction; //Field offset: 0x4C

}

