namespace UnityEngine.Audio;

[IsReadOnly]
public struct ProcessorInstance : IEquatable<T>
{
	public struct CreationParameters
	{
		[CompilerGenerated]
		private UpdateSetting <controlUpdateSetting>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private UpdateSetting <realtimeUpdateSetting>k__BackingField; //Field offset: 0x4

	}

	[NativeHeader("Modules/Audio/Public/ScriptableProcessors/ScriptBindings/GeneratorHandle.h")]
	[RequiredByNativeCode]
	internal struct GeneratorHeader
	{
		internal ProcessorHeader Processor; //Field offset: 0x0
		internal Configuration Configuration; //Field offset: 0x38

	}

	public enum UpdateSetting : int
	{
		Default = null,
		NeverUpdate = null,
		UpdateIfDataIsAvailable = null,
		UpdateAlways = null,
	}

	internal readonly Handle Handle; //Field offset: 0x0
	internal readonly ProcessorHeader* Header; //Field offset: 0x10

	internal ProcessorInstance(Handle handle, ProcessorHeader* header) { }

	public bool Equals(ProcessorInstance other) { }

	public override bool Equals(object obj) { }

	public override int GetHashCode() { }

}

