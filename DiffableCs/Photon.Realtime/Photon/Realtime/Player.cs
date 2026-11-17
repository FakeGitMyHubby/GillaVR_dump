namespace Photon.Realtime;

public class Player
{
	[CompilerGenerated]
	private Room <RoomReference>k__BackingField; //Field offset: 0x10
	private int actorNumber; //Field offset: 0x18
	public readonly bool IsLocal; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <HasRejoined>k__BackingField; //Field offset: 0x1D
	private string nickName; //Field offset: 0x20
	[CompilerGenerated]
	private string <UserId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <IsInactive>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private PhotonHashtable <CustomProperties>k__BackingField; //Field offset: 0x38
	public object TagObject; //Field offset: 0x40

	public int ActorNumber
	{
		 get { } //Length: 8
	}

	public PhotonHashtable CustomProperties
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool HasRejoined
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	public bool IsInactive
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected internal set { } //Length: 8
	}

	public bool IsMasterClient
	{
		 get { } //Length: 36
	}

	public string NickName
	{
		 get { } //Length: 8
		 set { } //Length: 116
	}

	protected internal Room RoomReference
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string UserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		internal set { } //Length: 8
	}

	protected internal Player(string nickName, int actorNumber, bool isLocal, PhotonHashtable playerProperties = null) { }

	protected internal void ChangeLocalID(int newID) { }

	public override bool Equals(object p) { }

	public Player Get(int id) { }

	public int get_ActorNumber() { }

	[CompilerGenerated]
	public PhotonHashtable get_CustomProperties() { }

	[CompilerGenerated]
	public bool get_HasRejoined() { }

	[CompilerGenerated]
	public bool get_IsInactive() { }

	public bool get_IsMasterClient() { }

	public string get_NickName() { }

	[CompilerGenerated]
	protected internal Room get_RoomReference() { }

	[CompilerGenerated]
	public string get_UserId() { }

	public override int GetHashCode() { }

	public Player GetNext() { }

	public Player GetNextFor(int currentPlayerId) { }

	public Player GetNextFor(Player currentPlayer) { }

	protected internal void InternalCacheProperties(PhotonHashtable properties) { }

	[CompilerGenerated]
	public void set_CustomProperties(PhotonHashtable value) { }

	[CompilerGenerated]
	internal void set_HasRejoined(bool value) { }

	[CompilerGenerated]
	protected internal void set_IsInactive(bool value) { }

	public void set_NickName(string value) { }

	[CompilerGenerated]
	protected internal void set_RoomReference(Room value) { }

	[CompilerGenerated]
	internal void set_UserId(string value) { }

	public bool SetCustomProperties(PhotonHashtable propertiesToSet, PhotonHashtable expectedValues = null) { }

	private bool SetNickNameProperty() { }

	public override string ToString() { }

	public string ToStringFull() { }

	internal bool UpdateNickNameOnJoined() { }

}

