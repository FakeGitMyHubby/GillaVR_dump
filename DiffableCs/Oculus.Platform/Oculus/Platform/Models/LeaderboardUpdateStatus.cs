namespace Oculus.Platform.Models;

[Preserve]
public class LeaderboardUpdateStatus
{
	[CompilerGenerated]
	private bool <DidUpdate>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong[] <UpdatedChallengeIds>k__BackingField; //Field offset: 0x18

	[JsonProperty("did_update")]
	[Preserve]
	public bool DidUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("updated_challenge_ids")]
	[Preserve]
	public ulong[] UpdatedChallengeIds
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public LeaderboardUpdateStatus() { }

	[CompilerGenerated]
	public bool get_DidUpdate() { }

	[CompilerGenerated]
	public ulong[] get_UpdatedChallengeIds() { }

	[CompilerGenerated]
	public void set_DidUpdate(bool value) { }

	[CompilerGenerated]
	public void set_UpdatedChallengeIds(ulong[] value) { }

	public string ToJson() { }

}

