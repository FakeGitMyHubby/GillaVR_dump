namespace UnityEngine;

[IsReadOnly]
[NativeClass("GfxBufferID")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
public struct GraphicsBufferHandle : T
{
	public readonly uint value; //Field offset: 0x0

	public override bool Equals(object obj) { }

	public bool Equals(GraphicsBufferHandle other) { }

	public override int GetHashCode() { }

}

