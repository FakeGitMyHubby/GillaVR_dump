namespace Oculus.Platform.Models;

[Preserve]
public class ConsentStatusResult
{
	[CompilerGenerated]
	private ConsentStatus <Status>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <ConsentType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <DecisionTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Version>k__BackingField; //Field offset: 0x28

	[JsonProperty("consent_type")]
	[Preserve]
	public string ConsentType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("decision_time")]
	[Preserve]
	public long DecisionTime
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.ConsentStatus>))]
	[JsonProperty("status")]
	[Preserve]
	public ConsentStatus Status
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("version")]
	[Preserve]
	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ConsentStatusResult() { }

	[CompilerGenerated]
	public string get_ConsentType() { }

	[CompilerGenerated]
	public long get_DecisionTime() { }

	[CompilerGenerated]
	public ConsentStatus get_Status() { }

	[CompilerGenerated]
	public string get_Version() { }

	[CompilerGenerated]
	public void set_ConsentType(string value) { }

	[CompilerGenerated]
	public void set_DecisionTime(long value) { }

	[CompilerGenerated]
	public void set_Status(ConsentStatus value) { }

	[CompilerGenerated]
	public void set_Version(string value) { }

	public string ToJson() { }

}

