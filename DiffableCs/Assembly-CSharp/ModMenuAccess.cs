//Type is in global namespace

public static class ModMenuAccess
{
	public const string Item = null; //Field offset: 0x0
	public const string SizeItem = null; //Field offset: 0x0
	public const string OpItem = null; //Field offset: 0x0
	public const string PunchItem = null; //Field offset: 0x0
	public const string ModeratorItem = null; //Field offset: 0x0
	public static readonly string[] OwnerNames; //Field offset: 0x0
	private const string OwnerEquipKey = null; //Field offset: 0x0
	private const string EquipKey = null; //Field offset: 0x0
	[CompilerGenerated]
	private static string <MetaUserName>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static bool <Granted>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static bool <HasSize>k__BackingField; //Field offset: 0x11
	[CompilerGenerated]
	private static bool <HasOp>k__BackingField; //Field offset: 0x12
	[CompilerGenerated]
	private static bool <HasPunch>k__BackingField; //Field offset: 0x13
	[CompilerGenerated]
	private static bool <HasModerator>k__BackingField; //Field offset: 0x14
	private static string hand; //Field offset: 0x18

	public static bool Granted
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool HasModerator
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool HasOp
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool HasOwnerMenu
	{
		 get { } //Length: 76
	}

	public static bool HasPunch
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool HasSize
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool IsModerator
	{
		 get { } //Length: 168
	}

	public static bool IsOwner
	{
		 get { } //Length: 280
	}

	public static bool IsRealOwner
	{
		 get { } //Length: 200
	}

	public static Nullable<Kind> Menu
	{
		 get { } //Length: 160
	}

	public static bool MenuWorksHere
	{
		 get { } //Length: 160
	}

	public static string MetaUserName
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static bool ModeratorHere
	{
		 get { } //Length: 136
	}

	private static bool OpHere
	{
		 get { } //Length: 136
	}

	public static bool OwnerHasOp
	{
		 get { } //Length: 140
	}

	public static bool OwnerHasPunch
	{
		 get { } //Length: 140
	}

	public static bool OwnerHasSize
	{
		 get { } //Length: 140
	}

	private static bool OwnerHere
	{
		 get { } //Length: 76
	}

	private static bool PunchHere
	{
		 get { } //Length: 136
	}

	private static bool SizeHere
	{
		 get { } //Length: 136
	}

	private static ModMenuAccess() { }

	public static void Adopt(string[] owned) { }

	private static string BoughtOn() { }

	public static bool Equipped(string item) { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	[CompilerGenerated]
	public static bool get_Granted() { }

	[CompilerGenerated]
	public static bool get_HasModerator() { }

	[CompilerGenerated]
	public static bool get_HasOp() { }

	public static bool get_HasOwnerMenu() { }

	[CompilerGenerated]
	public static bool get_HasPunch() { }

	[CompilerGenerated]
	public static bool get_HasSize() { }

	public static bool get_IsModerator() { }

	public static bool get_IsOwner() { }

	public static bool get_IsRealOwner() { }

	public static Nullable<Kind> get_Menu() { }

	public static bool get_MenuWorksHere() { }

	[CompilerGenerated]
	public static string get_MetaUserName() { }

	private static bool get_ModeratorHere() { }

	private static bool get_OpHere() { }

	public static bool get_OwnerHasOp() { }

	public static bool get_OwnerHasPunch() { }

	public static bool get_OwnerHasSize() { }

	private static bool get_OwnerHere() { }

	private static bool get_PunchHere() { }

	private static bool get_SizeHere() { }

	private static bool Has(string[] owned, string item) { }

	private static bool Here(string item) { }

	private static bool IsOwnerName(string name) { }

	public static string ItemFor(Kind kind) { }

	public static string ItemOf(string sku) { }

	public static Nullable<Kind> KindOf(string item) { }

	public static bool OffHere(Kind kind) { }

	public static bool OwnerEquipped(string item) { }

	public static bool OwnerHas(Kind kind) { }

	public static bool Owns(string item) { }

	[RuntimeInitializeOnLoadMethod(0)]
	private static void Report() { }

	[CompilerGenerated]
	private static void set_Granted(bool value) { }

	[CompilerGenerated]
	private static void set_HasModerator(bool value) { }

	[CompilerGenerated]
	private static void set_HasOp(bool value) { }

	[CompilerGenerated]
	private static void set_HasPunch(bool value) { }

	[CompilerGenerated]
	private static void set_HasSize(bool value) { }

	[CompilerGenerated]
	public static void set_MetaUserName(string value) { }

	public static void SetEquipped(string item, bool on) { }

	public static void SetOwnerEquipped(string item, bool on) { }

	public static void SetWorn(string item, bool on) { }

	public static bool SideBoard(Kind kind) { }

	public static bool Worn(string item) { }

}

