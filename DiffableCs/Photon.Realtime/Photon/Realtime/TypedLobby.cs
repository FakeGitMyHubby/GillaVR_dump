namespace Photon.Realtime;

public class TypedLobby
{
	private static readonly TypedLobby DefaultLobby; //Field offset: 0x0
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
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
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	public LobbyType Type
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		protected set { } //Length: 8
	}

	private static TypedLobby() { }

	public TypedLobby(string name, LobbyType type) { }

	public TypedLobby(TypedLobby original = null) { }

	public static TypedLobby get_Default() { }

	public bool get_IsDefault() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public LobbyType get_Type() { }

	[CompilerGenerated]
	protected void set_Name(string value) { }

	[CompilerGenerated]
	protected void set_Type(LobbyType value) { }

	public override string ToString() { }

}

