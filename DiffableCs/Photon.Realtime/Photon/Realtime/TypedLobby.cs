namespace Photon.Realtime;

public class TypedLobby
{
	private static readonly TypedLobby DefaultLobby; //Field offset: 0x0
	private string <Name>k__BackingField; //Field offset: 0x10
	private LobbyType <Type>k__BackingField; //Field offset: 0x18

	public static TypedLobby Default
	{
		 get { } //Length: 88
	}

	public bool IsDefault
	{
		 get { } //Length: 12
	}

	public string Name
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	public LobbyType Type
	{
		 get { } //Length: 8
		protected set { } //Length: 8
	}

	private static TypedLobby() { }

	public TypedLobby(string name, LobbyType type) { }

	public TypedLobby(TypedLobby original = null) { }

	public static TypedLobby get_Default() { }

	public bool get_IsDefault() { }

	public string get_Name() { }

	public LobbyType get_Type() { }

	protected void set_Name(string value) { }

	protected void set_Type(LobbyType value) { }

	public override string ToString() { }

}

