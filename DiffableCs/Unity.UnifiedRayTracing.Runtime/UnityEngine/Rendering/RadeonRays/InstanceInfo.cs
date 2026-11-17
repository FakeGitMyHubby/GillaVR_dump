namespace UnityEngine.Rendering.RadeonRays;

internal struct InstanceInfo
{
	public int blasOffset; //Field offset: 0x0
	public int instanceMask; //Field offset: 0x4
	public int vertexOffset; //Field offset: 0x8
	public int indexOffset; //Field offset: 0xC
	public uint disableTriangleCulling; //Field offset: 0x10
	public uint invertTriangleCulling; //Field offset: 0x14
	public uint userInstanceID; //Field offset: 0x18
	public int isOpaque; //Field offset: 0x1C
	public Transform worldToLocalTransform; //Field offset: 0x20
	public Transform localToWorldTransform; //Field offset: 0x50

}

