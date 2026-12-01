namespace Oculus.Platform.Models;

public class PartyUpdateNotification
{
	private PartyUpdateAction <Action>k__BackingField; //Field offset: 0x10
	private ulong <PartyId>k__BackingField; //Field offset: 0x18
	private ulong <SenderId>k__BackingField; //Field offset: 0x20
	private string <UpdateTimestamp>k__BackingField; //Field offset: 0x28
	private string <UserAlias>k__BackingField; //Field offset: 0x30
	private ulong <UserId>k__BackingField; //Field offset: 0x38
	private string <UserName>k__BackingField; //Field offset: 0x40

	public PartyUpdateAction Action
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong PartyId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong SenderId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UpdateTimestamp
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UserAlias
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ulong UserId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string UserName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public PartyUpdateNotification() { }

	public PartyUpdateAction get_Action() { }

	public ulong get_PartyId() { }

	public ulong get_SenderId() { }

	public string get_UpdateTimestamp() { }

	public string get_UserAlias() { }

	public ulong get_UserId() { }

	public string get_UserName() { }

	public void set_Action(PartyUpdateAction value) { }

	public void set_PartyId(ulong value) { }

	public void set_SenderId(ulong value) { }

	public void set_UpdateTimestamp(string value) { }

	public void set_UserAlias(string value) { }

	public void set_UserId(ulong value) { }

	public void set_UserName(string value) { }

	public string ToJson() { }

}

