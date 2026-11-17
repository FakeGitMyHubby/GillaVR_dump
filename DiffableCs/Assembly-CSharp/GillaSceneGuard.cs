//Type is in global namespace

public sealed class GillaSceneGuard : SceneManagerAPI
{
	public const string LoadingScene = null; //Field offset: 0x0
	public const string LobbyScene = null; //Field offset: 0x0
	private static GillaSceneGuard guard; //Field offset: 0x0
	private static AsyncOperation lobbyLoad; //Field offset: 0x8
	private static bool lobbyAsking; //Field offset: 0x10
	private static bool takingOut; //Field offset: 0x11
	private static readonly HashSet<string> let; //Field offset: 0x18
	private static int arrived; //Field offset: 0x20
	[CompilerGenerated]
	private static int <Refused>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private static string <LastRefused>k__BackingField; //Field offset: 0x28

	public static string LastRefused
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	public static bool On
	{
		 get { } //Length: 236
	}

	public static int Refused
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 92
	}

	private static GillaSceneGuard() { }

	public GillaSceneGuard() { }

	private static void Arrived(Scene scene, LoadSceneMode mode) { }

	public static string Caller() { }

	private static string Cut(string s, int most) { }

	private static bool EditorAsked() { }

	[CompilerGenerated]
	public static string get_LastRefused() { }

	public static bool get_On() { }

	[CompilerGenerated]
	public static int get_Refused() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Install() { }

	public static void Keep() { }

	private static bool Lets(string name, LoadSceneMode mode) { }

	public static AsyncOperation LoadLobby(string scene) { }

	protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

	private static string NameOf(string sceneName, int buildIndex) { }

	private static string Quoted(string sceneName, int buildIndex) { }

	private static void Refuse(string asked) { }

	private static void Remove() { }

	[CompilerGenerated]
	private static void set_LastRefused(string value) { }

	[CompilerGenerated]
	private static void set_Refused(int value) { }

	protected override AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess) { }

}

