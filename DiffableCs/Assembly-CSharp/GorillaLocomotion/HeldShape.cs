namespace GorillaLocomotion;

public class HeldShape
{
	public readonly Vector3[] at; //Field offset: 0x10
	public readonly float[] radius; //Field offset: 0x18
	public readonly float reach; //Field offset: 0x20
	public bool goesIn; //Field offset: 0x24

	public HeldShape(Vector3[] at, float[] radius) { }

}

