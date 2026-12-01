//Type is in global namespace

public static class GillaName
{
	private static string meta; //Field offset: 0x0
	private static string disguise; //Field offset: 0x8
	private static Action Changed; //Field offset: 0x10

	public static event Action Changed
	{
		 add { } //Length: 188
		 remove { } //Length: 188
	}

	public static string Current
	{
		 get { } //Length: 108
	}

	public static string Default
	{
		 get { } //Length: 300
	}

	public static string Disguise
	{
		 get { } //Length: 72
		 set { } //Length: 152
	}

	public static bool FromMeta
	{
		 get { } //Length: 88
	}

	public static string Real
	{
		 get { } //Length: 108
	}

	public static void add_Changed(Action value) { }

	private static void Forget() { }

	public static string get_Current() { }

	public static string get_Default() { }

	public static string get_Disguise() { }

	public static bool get_FromMeta() { }

	public static string get_Real() { }

	public static void remove_Changed(Action value) { }

	public static void set_Disguise(string value) { }

	public static void SetMeta(string username) { }

}

