namespace UnityEngine;

public struct FrameTiming
{
	public double cpuFrameTime; //Field offset: 0x0
	public double cpuMainThreadFrameTime; //Field offset: 0x8
	public double cpuMainThreadPresentWaitTime; //Field offset: 0x10
	public double cpuRenderThreadFrameTime; //Field offset: 0x18
	public double gpuFrameTime; //Field offset: 0x20
	public ulong frameStartTimestamp; //Field offset: 0x28
	public ulong firstSubmitTimestamp; //Field offset: 0x30
	public ulong cpuTimePresentCalled; //Field offset: 0x38
	public ulong cpuTimeFrameComplete; //Field offset: 0x40
	public float heightScale; //Field offset: 0x48
	public float widthScale; //Field offset: 0x4C
	public uint syncInterval; //Field offset: 0x50

}

