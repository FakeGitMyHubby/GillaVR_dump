namespace UnityEngine;

[Flags]
[NativeHeader("Runtime/Export/Graphics/GraphicsBuffer.bindings.h")]
public enum ComputeBufferType : int
{
	Default = null,
	Raw = null,
	Append = null,
	Counter = null,
	Constant = null,
	Structured = null,
	DrawIndirect = null,
	IndirectArguments = null,
	GPUMemory = null,
}

