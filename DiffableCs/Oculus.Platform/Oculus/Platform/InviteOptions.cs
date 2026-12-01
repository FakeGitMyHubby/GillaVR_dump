namespace Oculus.Platform;

public class InviteOptions
{
	public ulong[] SuggestedUsers; //Field offset: 0x10

	public InviteOptions() { }

	public void AddSuggestedUser(ulong userID) { }

	public void ClearSuggestedUsers() { }

	protected override void Finalize() { }

	public void SetSuggestedUsers(ulong[] value) { }

	public string ToJson() { }

}

