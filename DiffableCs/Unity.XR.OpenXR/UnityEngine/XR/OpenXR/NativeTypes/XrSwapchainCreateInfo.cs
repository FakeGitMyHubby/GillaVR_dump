namespace UnityEngine.XR.OpenXR.NativeTypes;

public struct XrSwapchainCreateInfo
{
	public uint Type; //Field offset: 0x0
	public void* Next; //Field offset: 0x8
	public ulong CreateFlags; //Field offset: 0x10
	public ulong UsageFlags; //Field offset: 0x18
	public long Format; //Field offset: 0x20
	public uint SampleCount; //Field offset: 0x28
	public uint Width; //Field offset: 0x2C
	public uint Height; //Field offset: 0x30
	public uint FaceCount; //Field offset: 0x34
	public uint ArraySize; //Field offset: 0x38
	public uint MipCount; //Field offset: 0x3C

}

