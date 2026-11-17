namespace UnityEngine.Audio;

[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/ScriptableProcessor.bindings.h")]
[RequiredByNativeCode]
public struct ControlContext
{
	private ControlHeader* m_Header; //Field offset: 0x0
	internal Handle m_Handle; //Field offset: 0x8

	internal ControlHeader* Header
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	internal ControlContext(void* headerThatShouldBeOfResourceType) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	internal static void CleanupHeader(ref ControlHeader header) { }

	public bool Exists(ProcessorInstance processorInstance) { }

	[IsReadOnly]
	internal ControlHeader* get_Header() { }

	public Configuration GetConfiguration(GeneratorInstance generatorInstance) { }

}

