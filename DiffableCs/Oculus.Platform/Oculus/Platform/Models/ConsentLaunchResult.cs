namespace Oculus.Platform.Models;

[Preserve]
public class ConsentLaunchResult
{
	[CompilerGenerated]
	private ConsentLaunchOutcome <Outcome>k__BackingField; //Field offset: 0x10

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ConsentLaunchOutcome>))]
	[JsonProperty("outcome")]
	[Preserve]
	public ConsentLaunchOutcome Outcome
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ConsentLaunchResult() { }

	[CompilerGenerated]
	public ConsentLaunchOutcome get_Outcome() { }

	[CompilerGenerated]
	public void set_Outcome(ConsentLaunchOutcome value) { }

	public string ToJson() { }

}

