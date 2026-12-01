//Type is in global namespace

public sealed class GillaSceneGuard : SceneManagerAPI
{
	internal static bool lobbyIn; //Field offset: 0x0
	private static bool nextSlots; //Field offset: 0x1
	private static int <Refused>k__BackingField; //Field offset: 0x4
	private static bool glowOrder; //Field offset: 0x8
	private static int <PhaseShade>k__BackingField; //Field offset: 0xC
	internal static GillaSceneGuard guard; //Field offset: 0x10
	private static int coolSpark; //Field offset: 0x18
	private static string <PalmHalo>k__BackingField; //Field offset: 0x20
	private static GillaSceneGuard frameTheme; //Field offset: 0x28
	private static bool arcFrame; //Field offset: 0x30
	internal static bool takingOut; //Field offset: 0x31
	internal static bool lobbyAsking; //Field offset: 0x32
	private static string <LastRefused>k__BackingField; //Field offset: 0x38
	internal static readonly HashSet<string> let; //Field offset: 0x40
	private static readonly HashSet<string> rimPulse; //Field offset: 0x48
	internal static int arrived; //Field offset: 0x50
	internal static AsyncOperation lobbyLoad; //Field offset: 0x58
	private static AsyncOperation loopDial; //Field offset: 0x60

	public static string LastRefused
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static bool On
	{
		 get { } //Length: 236
	}

	public static string PalmHalo
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int PhaseShade
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int Refused
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	private static GillaSceneGuard() { }

	public GillaSceneGuard() { }

	private static void ApplyRig() { }

	private static void Arrived(Scene scene, LoadSceneMode mode) { }

	private static void CacheHandle(Scene range, LoadSceneMode rows) { }

	public static string Caller() { }

	private static string Cut(string s, int most) { }

	private static bool EditorAsked() { }

	public static void FindChunkTable() { }

	public static string get_LastRefused() { }

	public static bool get_On() { }

	public static string get_PalmHalo() { }

	public static int get_PhaseShade() { }

	public static int get_Refused() { }

	private static string GrowBeat(string pace, int weight) { }

	private static void Install() { }

	public static void Keep() { }

	private static bool Lets(string name, LoadSceneMode mode) { }

	public static string LevelCorner() { }

	public static AsyncOperation LoadLobby(string scene) { }

	protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	public static AsyncOperation MoveIcon(string offset) { }

	private static bool MoveTotal(string index, LoadSceneMode layer) { }

	private static string NameOf(string sceneName, int buildIndex) { }

	private static string NoteChunk(string page, int rim) { }

	private static bool PairOrder() { }

	private static void PruneCueRatio(string cue) { }

	private static string PullPaceOrder(string slot, int index) { }

	private static string Quoted(string sceneName, int buildIndex) { }

	private static string RefreshGaugePath(string layer, int arc) { }

	private static void Refuse(string asked) { }

	private static void Remove() { }

	private static void RestElbow() { }

	private static bool RollBones() { }

	private static void set_LastRefused(string value) { }

	private static void set_PalmHalo(string count) { }

	private static void set_PhaseShade(int edge) { }

	private static void set_Refused(int value) { }

	private static bool SettleTimer(string edge, LoadSceneMode tile) { }

	public static void ShiftZone() { }

	public static string SmoothLayer() { }

	public static AsyncOperation SpreadGrid(string span) { }

	private static void StretchLayerBadge(Scene rim, LoadSceneMode rows) { }

	private static string SwapHalo(string layer, int cue) { }

	private static string TickCube(string weight, int frame) { }

	private static void TiltTimer(string gap) { }

	protected override AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

