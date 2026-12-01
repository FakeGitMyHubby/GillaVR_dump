namespace Oculus.Platform.Models;

public class LeaderboardUpdateStatus
{
	private bool <DidUpdate>k__BackingField; //Field offset: 0x10
	private ulong[] <UpdatedChallengeIds>k__BackingField; //Field offset: 0x18

	public bool DidUpdate
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong[] UpdatedChallengeIds
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public LeaderboardUpdateStatus() { }

	public bool get_DidUpdate() { }

	public ulong[] get_UpdatedChallengeIds() { }

	public void set_DidUpdate(bool value) { }

	public void set_UpdatedChallengeIds(ulong[] value) { }

	public string ToJson() { }

}

