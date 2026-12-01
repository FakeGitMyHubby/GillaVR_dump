namespace Fusion;

public class SessionInfo
{
	private string <Name>k__BackingField; //Field offset: 0x10
	private string <Region>k__BackingField; //Field offset: 0x18
	private ReadOnlyDictionary<string, SessionProperty> <Properties>k__BackingField; //Field offset: 0x20
	private int <PlayerCount>k__BackingField; //Field offset: 0x28
	private int <MaxPlayers>k__BackingField; //Field offset: 0x2C
	internal bool _isValid; //Field offset: 0x30
	internal bool _isOpen; //Field offset: 0x31
	internal bool _isVisible; //Field offset: 0x32
	private readonly NetworkRunner _runner; //Field offset: 0x38

	public bool IsOpen
	{
		 get { } //Length: 8
		 set { } //Length: 252
	}

	public bool IsValid
	{
		 get { } //Length: 8
	}

	public bool IsVisible
	{
		 get { } //Length: 8
		 set { } //Length: 252
	}

	public int MaxPlayers
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public string Name
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public int PlayerCount
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public ReadOnlyDictionary<string, SessionProperty> Properties
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	public string Region
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	internal SessionInfo(NetworkRunner runner = null) { }

	public bool get_IsOpen() { }

	public bool get_IsValid() { }

	public bool get_IsVisible() { }

	public int get_MaxPlayers() { }

	public string get_Name() { }

	public int get_PlayerCount() { }

	public ReadOnlyDictionary<string, SessionProperty> get_Properties() { }

	public string get_Region() { }

	public static bool op_Implicit(SessionInfo sessionInfo) { }

	public void set_IsOpen(bool value) { }

	public void set_IsVisible(bool value) { }

	internal void set_MaxPlayers(int value) { }

	internal void set_Name(string value) { }

	internal void set_PlayerCount(int value) { }

	internal void set_Properties(ReadOnlyDictionary<string, SessionProperty> value) { }

	internal void set_Region(string value) { }

	public override string ToString() { }

	public bool UpdateCustomProperties(Dictionary<string, SessionProperty> customProperties) { }

}

