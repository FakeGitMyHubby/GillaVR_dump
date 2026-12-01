namespace Oculus.Platform.Models;

public class ApplicationInvite
{
	private Destination <DestinationOptional>k__BackingField; //Field offset: 0x10
	private ulong <ID>k__BackingField; //Field offset: 0x18
	private bool <IsActive>k__BackingField; //Field offset: 0x20
	private string <LobbySessionId>k__BackingField; //Field offset: 0x28
	private string <MatchSessionId>k__BackingField; //Field offset: 0x30
	private User <RecipientOptional>k__BackingField; //Field offset: 0x38

	public Destination DestinationOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong ID
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsActive
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string LobbySessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string MatchSessionId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public User RecipientOptional
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ApplicationInvite() { }

	public Destination get_DestinationOptional() { }

	public ulong get_ID() { }

	public bool get_IsActive() { }

	public string get_LobbySessionId() { }

	public string get_MatchSessionId() { }

	public User get_RecipientOptional() { }

	public void set_DestinationOptional(Destination value) { }

	public void set_ID(ulong value) { }

	public void set_IsActive(bool value) { }

	public void set_LobbySessionId(string value) { }

	public void set_MatchSessionId(string value) { }

	public void set_RecipientOptional(User value) { }

	public string ToJson() { }

}

