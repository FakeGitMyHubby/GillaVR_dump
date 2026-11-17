namespace Oculus.Platform.Models;

[Preserve]
public class Leaderboard
{
	[CompilerGenerated]
	private string <ApiName>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Destination <DestinationOptional>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <ID>k__BackingField; //Field offset: 0x20

	[JsonProperty("api_name")]
	[Preserve]
	public string ApiName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("destination")]
	[Preserve]
	public Destination DestinationOptional
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("id")]
	[Preserve]
	public ulong ID
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Leaderboard() { }

	[CompilerGenerated]
	public string get_ApiName() { }

	[CompilerGenerated]
	public Destination get_DestinationOptional() { }

	[CompilerGenerated]
	public ulong get_ID() { }

	[CompilerGenerated]
	public void set_ApiName(string value) { }

	[CompilerGenerated]
	public void set_DestinationOptional(Destination value) { }

	[CompilerGenerated]
	public void set_ID(ulong value) { }

	public string ToJson() { }

}

