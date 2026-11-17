namespace Oculus.Platform.Models;

[Preserve]
public class MicrophoneAvailabilityState
{
	[CompilerGenerated]
	private bool <MicrophoneAvailable>k__BackingField; //Field offset: 0x10

	[JsonProperty("microphone_available")]
	[Preserve]
	public bool MicrophoneAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MicrophoneAvailabilityState() { }

	[CompilerGenerated]
	public bool get_MicrophoneAvailable() { }

	[CompilerGenerated]
	public void set_MicrophoneAvailable(bool value) { }

	public string ToJson() { }

}

