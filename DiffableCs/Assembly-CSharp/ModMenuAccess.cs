//Type is in global namespace

public static class ModMenuAccess
{
	private static string <MetaUserName>k__BackingField; //Field offset: 0x0
	private static bool <PivotTempo>k__BackingField; //Field offset: 0x8
	internal static string hand; //Field offset: 0x10
	private static bool <BatchCube>k__BackingField; //Field offset: 0x18
	private static bool <HardRange>k__BackingField; //Field offset: 0x19
	private static string <GapShade>k__BackingField; //Field offset: 0x20
	private static readonly Dictionary<string, bool> firstBar; //Field offset: 0x28
	private static readonly Dictionary<string, bool> arcBadge; //Field offset: 0x30
	internal static readonly Dictionary<string, bool> equippedKnown; //Field offset: 0x38
	private static bool <HasModerator>k__BackingField; //Field offset: 0x40
	private static bool <LabelFog>k__BackingField; //Field offset: 0x41
	private static bool <Granted>k__BackingField; //Field offset: 0x42
	private static bool <StripCone>k__BackingField; //Field offset: 0x43
	private static bool <PulseGap>k__BackingField; //Field offset: 0x44
	internal static readonly Dictionary<string, bool> ownerEquippedKnown; //Field offset: 0x48
	private static bool <HasSize>k__BackingField; //Field offset: 0x50
	private static bool <HasTeleport>k__BackingField; //Field offset: 0x51
	private static string dialLine; //Field offset: 0x58
	private static bool <HasPunch>k__BackingField; //Field offset: 0x60
	private static bool <HasOp>k__BackingField; //Field offset: 0x61

	public static bool BatchCube
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static bool BeatSpan
	{
		 get { } //Length: 8
	}

	public static bool CellPage
	{
		 get { } //Length: 196
	}

	private static bool DotBand
	{
		 get { } //Length: 76
	}

	public static bool FadeTempo
	{
		 get { } //Length: 176
	}

	public static bool FlareIcon
	{
		 get { } //Length: 160
	}

	public static string GapShade
	{
		 get { } //Length: 88
		 set { } //Length: 96
	}

	public static bool Granted
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool HardRange
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool HasModerator
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool HasOp
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool HasOwnerMenu
	{
		 get { } //Length: 124
	}

	public static bool HasPunch
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool HasSize
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool HasTeleport
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	private static bool HeldSpot
	{
		 get { } //Length: 136
	}

	public static bool IconBadge
	{
		 get { } //Length: 176
	}

	public static bool IconLamp
	{
		 get { } //Length: 176
	}

	public static bool IsModerator
	{
		 get { } //Length: 124
	}

	public static bool IsOwner
	{
		 get { } //Length: 124
	}

	public static bool IsRealOwner
	{
		 get { } //Length: 124
	}

	public static bool LabelFog
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool LayerTotal
	{
		 get { } //Length: 76
	}

	public static Nullable<Kind> Menu
	{
		 get { } //Length: 124
	}

	public static bool MenuWorksHere
	{
		 get { } //Length: 124
	}

	public static string MetaUserName
	{
		 get { } //Length: 124
		 set { } //Length: 120
	}

	private static bool ModeratorHere
	{
		 get { } //Length: 124
	}

	private static bool NextShade
	{
		 get { } //Length: 136
	}

	public static bool NodePlane
	{
		 get { } //Length: 76
	}

	private static bool OpHere
	{
		 get { } //Length: 124
	}

	public static bool OwnerHasOp
	{
		 get { } //Length: 124
	}

	public static bool OwnerHasPunch
	{
		 get { } //Length: 124
	}

	public static bool OwnerHasSize
	{
		 get { } //Length: 124
	}

	public static bool OwnerHasTeleport
	{
		 get { } //Length: 124
	}

	private static bool OwnerHere
	{
		 get { } //Length: 124
	}

	private static bool OwnerInStore
	{
		 get { } //Length: 124
	}

	public static bool PalmExtent
	{
		 get { } //Length: 168
	}

	public static bool PivotTempo
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool PulseGap
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static bool PulseList
	{
		 get { } //Length: 136
	}

	private static bool PunchHere
	{
		 get { } //Length: 124
	}

	public static bool RowPhase
	{
		 get { } //Length: 176
	}

	private static bool ShadeFog
	{
		 get { } //Length: 136
	}

	private static bool SizeHere
	{
		 get { } //Length: 124
	}

	private static bool SoftLine
	{
		 get { } //Length: 136
	}

	public static bool StripCone
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static bool TeleportHere
	{
		 get { } //Length: 124
	}

	public static Nullable<Kind> WarmStyle
	{
		 get { } //Length: 160
	}

	private static ModMenuAccess() { }

	public static void Adopt(string[] owned) { }

	private static string BoughtOn() { }

	public static void CachePalmNode(string frame, bool span) { }

	public static string CenterArea(Kind dot) { }

	public static bool CenterReach(Kind ring) { }

	public static string CollectBeat(Kind rows) { }

	public static string DimTrail(string layer) { }

	public static bool DropTimer(Kind cue) { }

	public static bool Equipped(string item) { }

	public static bool FillWave(string slot) { }

	private static void Forget() { }

	public static string GatherHandleTimer(string size) { }

	public static bool get_BatchCube() { }

	private static bool get_BeatSpan() { }

	public static bool get_CellPage() { }

	private static bool get_DotBand() { }

	public static bool get_FadeTempo() { }

	public static bool get_FlareIcon() { }

	public static string get_GapShade() { }

	public static bool get_Granted() { }

	public static bool get_HardRange() { }

	public static bool get_HasModerator() { }

	public static bool get_HasOp() { }

	public static bool get_HasOwnerMenu() { }

	public static bool get_HasPunch() { }

	public static bool get_HasSize() { }

	public static bool get_HasTeleport() { }

	private static bool get_HeldSpot() { }

	public static bool get_IconBadge() { }

	public static bool get_IconLamp() { }

	public static bool get_IsModerator() { }

	public static bool get_IsOwner() { }

	public static bool get_IsRealOwner() { }

	public static bool get_LabelFog() { }

	public static bool get_LayerTotal() { }

	public static Nullable<Kind> get_Menu() { }

	public static bool get_MenuWorksHere() { }

	public static string get_MetaUserName() { }

	private static bool get_ModeratorHere() { }

	private static bool get_NextShade() { }

	public static bool get_NodePlane() { }

	private static bool get_OpHere() { }

	public static bool get_OwnerHasOp() { }

	public static bool get_OwnerHasPunch() { }

	public static bool get_OwnerHasSize() { }

	public static bool get_OwnerHasTeleport() { }

	private static bool get_OwnerHere() { }

	private static bool get_OwnerInStore() { }

	public static bool get_PalmExtent() { }

	public static bool get_PivotTempo() { }

	public static bool get_PulseGap() { }

	private static bool get_PulseList() { }

	private static bool get_PunchHere() { }

	public static bool get_RowPhase() { }

	private static bool get_ShadeFog() { }

	private static bool get_SizeHere() { }

	private static bool get_SoftLine() { }

	public static bool get_StripCone() { }

	private static bool get_TeleportHere() { }

	public static Nullable<Kind> get_WarmStyle() { }

	private static bool Has(string[] owned, string item) { }

	private static bool Here(string item) { }

	private static bool HoldCurveChain(string range) { }

	public static string ItemFor(Kind kind) { }

	public static string ItemOf(string sku) { }

	public static Nullable<Kind> KindOf(string item) { }

	public static Nullable<Kind> LevelLamp(string page) { }

	public static bool LevelRimArea(string rim) { }

	public static void LevelSpot(string cell, bool pace) { }

	public static void LinkBand(string line, bool weight) { }

	public static void LowerCorner(string cue, bool arc) { }

	public static bool MergePanelEdge(string beat) { }

	public static bool MirrorGauge(string cell) { }

	private static string MirrorRatioTotal() { }

	public static bool MoveZone(Kind page) { }

	public static bool OffHere(Kind kind) { }

	public static bool OwnerEquipped(string item) { }

	public static bool OwnerHas(Kind kind) { }

	public static bool Owns(string item) { }

	private static bool PairMargin(string[] pad, string ring) { }

	private static bool PushBandBar(string[] gap, string weight) { }

	public static void RefreshBar(string step, bool gap) { }

	private static void Report() { }

	public static bool ResizeLine(string rim) { }

	public static bool SampleMesh(Kind index) { }

	private static void set_BatchCube(bool line) { }

	public static void set_GapShade(string tile) { }

	private static void set_Granted(bool value) { }

	private static void set_HardRange(bool edge) { }

	private static void set_HasModerator(bool value) { }

	private static void set_HasOp(bool value) { }

	private static void set_HasPunch(bool value) { }

	private static void set_HasSize(bool value) { }

	private static void set_HasTeleport(bool value) { }

	private static void set_LabelFog(bool line) { }

	public static void set_MetaUserName(string value) { }

	private static void set_PivotTempo(bool layer) { }

	private static void set_PulseGap(bool range) { }

	private static void set_StripCone(bool range) { }

	public static void SetEquipped(string item, bool on) { }

	public static void SetOwnerEquipped(string item, bool on) { }

	public static void SettleHalo(string[] beat) { }

	public static Nullable<Kind> SettleSway(string span) { }

	public static void SetWorn(string item, bool on) { }

	public static bool SideBoard(Kind kind) { }

	public static bool SkipHaloGap(string page) { }

	private static bool SkipStage(string offset) { }

	public static bool SortDialGauge(Kind size) { }

	public static void SpaceSeat(string layer, bool line) { }

	public static bool StampStage(string pace) { }

	public static bool StretchGauge(Kind index) { }

	public static bool ToggleLens(string beat) { }

	public static void TrackWrist(string[] phase) { }

	private static string WakeHandle() { }

	public static bool Worn(string item) { }

}

