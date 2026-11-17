namespace UnityEngine.Rendering.RadeonRays;

internal struct Instance
{
	public uint meshAccelStructOffset; //Field offset: 0x0
	public uint instanceMask; //Field offset: 0x4
	public uint vertexOffset; //Field offset: 0x8
	public uint meshAccelStructLeavesOffset; //Field offset: 0xC
	public bool triangleCullingEnabled; //Field offset: 0x10
	public bool invertTriangleCulling; //Field offset: 0x11
	public uint userInstanceID; //Field offset: 0x14
	public bool isOpaque; //Field offset: 0x18
	public Transform localToWorldTransform; //Field offset: 0x1C

}

