namespace UnityEngine.Experimental.GlobalIllumination;

public struct Cookie
{
	public EntityId entityId; //Field offset: 0x0
	public float scale; //Field offset: 0x8
	public Vector2 sizes; //Field offset: 0xC

	public static Cookie Defaults() { }

}

