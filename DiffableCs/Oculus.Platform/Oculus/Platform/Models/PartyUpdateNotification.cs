namespace Oculus.Platform.Models;

[Preserve]
public class PartyUpdateNotification
{
	[CompilerGenerated]
	private PartyUpdateAction <Action>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ulong <PartyId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private ulong <SenderId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <UpdateTimestamp>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private string <UserAlias>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private ulong <UserId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private string <UserName>k__BackingField; //Field offset: 0x40

	[JsonConverter(typeof(EnumDescriptionConverter`1<Oculus.Platform.PartyUpdateAction>))]
	[JsonProperty("action")]
	[Preserve]
	public PartyUpdateAction Action
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("party_id")]
	[Preserve]
	public ulong PartyId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("sender_id")]
	[Preserve]
	public ulong SenderId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("update_timestamp")]
	[Preserve]
	public string UpdateTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("user_alias")]
	[Preserve]
	public string UserAlias
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonConverter(typeof(UInt64EmptyStringConverter))]
	[JsonProperty("user_id")]
	[Preserve]
	public ulong UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[JsonProperty("user_name")]
	[Preserve]
	public string UserName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public PartyUpdateNotification() { }

	[CompilerGenerated]
	public PartyUpdateAction get_Action() { }

	[CompilerGenerated]
	public ulong get_PartyId() { }

	[CompilerGenerated]
	public ulong get_SenderId() { }

	[CompilerGenerated]
	public string get_UpdateTimestamp() { }

	[CompilerGenerated]
	public string get_UserAlias() { }

	[CompilerGenerated]
	public ulong get_UserId() { }

	[CompilerGenerated]
	public string get_UserName() { }

	[CompilerGenerated]
	public void set_Action(PartyUpdateAction value) { }

	[CompilerGenerated]
	public void set_PartyId(ulong value) { }

	[CompilerGenerated]
	public void set_SenderId(ulong value) { }

	[CompilerGenerated]
	public void set_UpdateTimestamp(string value) { }

	[CompilerGenerated]
	public void set_UserAlias(string value) { }

	[CompilerGenerated]
	public void set_UserId(ulong value) { }

	[CompilerGenerated]
	public void set_UserName(string value) { }

	public string ToJson() { }

}

