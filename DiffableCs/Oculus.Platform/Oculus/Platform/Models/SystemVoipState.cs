namespace Oculus.Platform.Models;

[Preserve]
public class SystemVoipState
{
	[CompilerGenerated]
	private VoipMuteState <MicrophoneMuted>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <Passthrough>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private int <SharedMemoryHandle>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private SystemVoipStatus <Status>k__BackingField; //Field offset: 0x1C

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.VoipMuteState>))]
	[JsonProperty("microphone_muted")]
	[Preserve]
	public VoipMuteState MicrophoneMuted
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("passthrough")]
	[Preserve]
	public bool Passthrough
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("shared_memory_handle")]
	[Preserve]
	public int SharedMemoryHandle
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.SystemVoipStatus>))]
	[JsonProperty("status")]
	[Preserve]
	public SystemVoipStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SystemVoipState() { }

	[CompilerGenerated]
	public VoipMuteState get_MicrophoneMuted() { }

	[CompilerGenerated]
	public bool get_Passthrough() { }

	[CompilerGenerated]
	public int get_SharedMemoryHandle() { }

	[CompilerGenerated]
	public SystemVoipStatus get_Status() { }

	[CompilerGenerated]
	public void set_MicrophoneMuted(VoipMuteState value) { }

	[CompilerGenerated]
	public void set_Passthrough(bool value) { }

	[CompilerGenerated]
	public void set_SharedMemoryHandle(int value) { }

	[CompilerGenerated]
	public void set_Status(SystemVoipStatus value) { }

	public string ToJson() { }

}

