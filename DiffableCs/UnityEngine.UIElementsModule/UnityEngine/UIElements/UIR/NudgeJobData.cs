namespace UnityEngine.UIElements.UIR;

internal struct NudgeJobData
{
	public nint headSrc; //Field offset: 0x0
	public nint headDst; //Field offset: 0x8
	public int headCount; //Field offset: 0x10
	public nint tailSrc; //Field offset: 0x18
	public nint tailDst; //Field offset: 0x20
	public int tailCount; //Field offset: 0x28
	public Matrix4x4 transform; //Field offset: 0x2C
	public int keepZ; //Field offset: 0x6C

}

