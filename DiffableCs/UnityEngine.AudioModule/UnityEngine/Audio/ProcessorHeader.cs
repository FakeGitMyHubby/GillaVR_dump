namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptableProcessor.h")]
[RequiredByNativeCode]
internal struct ProcessorHeader
{
	private void* m_Control; //Field offset: 0x0
	internal Handle DualThreadHandle; //Field offset: 0x8
	internal nint NativeProcessorFunction; //Field offset: 0x18
	internal nint NativeControlFunction; //Field offset: 0x20
	internal nint ProcessorReflectionData; //Field offset: 0x28
	internal nint ControlReflectionData; //Field offset: 0x30

}

