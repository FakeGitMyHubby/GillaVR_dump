namespace UnityEngine.Audio;

public struct ControlContext
{
	private ControlHeader* m_Header; //Field offset: 0x0
	internal Handle m_Handle; //Field offset: 0x8

	internal ControlHeader* Header
	{
		 get { } //Length: 8
	}

	internal ControlContext(void* headerThatShouldBeOfResourceType) { }

	internal static void CleanupHeader(ref ControlHeader header) { }

	public bool Exists(ProcessorInstance processorInstance) { }

	internal ControlHeader* get_Header() { }

	public Configuration GetConfiguration(GeneratorInstance generatorInstance) { }

}

