namespace Oculus.Platform;

[Preserve]
public class RosterOptions
{
	[JsonConverter(typeof(UInt64ArrayAsStringConverter))]
	[JsonProperty("suggested_users")]
	[Preserve]
	public ulong[] SuggestedUsers; //Field offset: 0x10

	[Preserve]
	public RosterOptions() { }

	[Preserve]
	public void AddSuggestedUser(ulong userID) { }

	[Preserve]
	public void ClearSuggestedUsers() { }

	protected override void Finalize() { }

	[Preserve]
	public void SetSuggestedUsers(ulong[] value) { }

	public string ToJson() { }

}

