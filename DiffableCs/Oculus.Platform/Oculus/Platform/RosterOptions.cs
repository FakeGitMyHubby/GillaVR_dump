namespace Oculus.Platform;

public class RosterOptions
{
	public ulong[] SuggestedUsers; //Field offset: 0x10

	public RosterOptions() { }

	public void AddSuggestedUser(ulong userID) { }

	public void ClearSuggestedUsers() { }

	protected override void Finalize() { }

	public void SetSuggestedUsers(ulong[] value) { }

	public string ToJson() { }

}

