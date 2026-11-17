namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
public struct RenderBuffer
{
	internal EntityId m_RenderTextureInstanceID; //Field offset: 0x0
	internal nint m_BufferPtr; //Field offset: 0x8

	[FreeFunction(Name = "RenderBufferScripting::GetNativeRenderBufferPtr", HasExplicitThis = True)]
	public nint GetNativeRenderBufferPtr() { }

}

