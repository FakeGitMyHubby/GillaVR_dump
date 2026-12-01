namespace UnityEngine;

public struct RenderBuffer
{
	internal EntityId m_RenderTextureInstanceID; //Field offset: 0x0
	internal nint m_BufferPtr; //Field offset: 0x8

	public nint GetNativeRenderBufferPtr() { }

}

