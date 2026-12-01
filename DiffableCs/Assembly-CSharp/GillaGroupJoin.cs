//Type is in global namespace

public class GillaGroupJoin : MonoBehaviour
{
	private sealed class <>c__DisplayClass33_0
	{
		public string code; //Field offset: 0x10

		public <>c__DisplayClass33_0() { }

		internal void <Send>b__0(string found) { }

	}

	private sealed class <>c__DisplayClass38_0
	{
		public Dictionary<string, RoomInfo> rooms; //Field offset: 0x10
		public float listedAt; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <Find>b__0(OnRoomListUpdateMsg m) { }

	}

	private sealed class <>c__DisplayClass38_1
	{
		public string ticket; //Field offset: 0x10

		public <>c__DisplayClass38_1() { }

		internal void <Find>b__1(bool ok, string got) { }

	}

	private sealed class <Find>d__38 : Func<HandPoser, bool>, T, Func<HierarchySearchFilter, bool>
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public int n; //Field offset: 0x20
		public Action<string> done; //Field offset: 0x28
		private <>c__DisplayClass38_1 <>8__1; //Field offset: 0x30
		private <>c__DisplayClass38_0 <>8__2; //Field offset: 0x38
		public Lobby kind; //Field offset: 0x40
		private NetworkBootstrap <boot>5__2; //Field offset: 0x48
		private string <fresh>5__3; //Field offset: 0x50
		private float <began>5__4; //Field offset: 0x58
		private RealtimeClient <c>5__5; //Field offset: 0x60
		private float <inLobbyAt>5__6; //Field offset: 0x68
		private IDisposable <listening>5__7; //Field offset: 0x70
		private bool <asked>5__8; //Field offset: 0x78
		private float <bye>5__9; //Field offset: 0x7C
		private float <until>5__10; //Field offset: 0x80

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Find>d__38(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public class Piece
	{
		public string bone; //Field offset: 0x10
		public GoreSection section; //Field offset: 0x18
		public Mesh mesh; //Field offset: 0x20
		public Material material; //Field offset: 0x28
		public float gone; //Field offset: 0x30

		public Piece() { }

	}

	private static GillaGroupJoin instance; //Field offset: 0x0
	private static bool <Busy>k__BackingField; //Field offset: 0x8
	private static string <Said>k__BackingField; //Field offset: 0x10
	private static float <SaidAt>k__BackingField; //Field offset: 0x18
	private static int <Version>k__BackingField; //Field offset: 0x1C

	public static bool Busy
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static bool InCode
	{
		 get { } //Length: 316
	}

	public static string Said
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static float SaidAt
	{
		 get { } //Length: 88
		private set { } //Length: 100
	}

	public static bool Saying
	{
		 get { } //Length: 360
	}

	public static int Version
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	private static GillaGroupJoin() { }

	public GillaGroupJoin() { }

	private IEnumerator Find(Lobby kind, int n, Action<string> done) { }

	private static void Forget() { }

	public static bool get_Busy() { }

	public static bool get_InCode() { }

	public static string get_Said() { }

	public static float get_SaidAt() { }

	public static bool get_Saying() { }

	public static int get_Version() { }

	public static void Go(Lobby kind, string code, string by, bool teleport = null) { }

	public static int Going(GillaComputer at) { }

	public static List<NetworkApe> Group(GillaComputer at) { }

	private static void Make() { }

	public static bool MayGo(Vector3 from, byte kind, string code) { }

	private static bool Near(Vector3 head, Vector3 screen, float reach) { }

	private static string PlaceOf(Lobby kind) { }

	private static void Say(string what) { }

	private IEnumerator Send(Lobby kind, List<NetworkApe> group, int n) { }

	private static void set_Busy(bool value) { }

	private static void set_Said(string value) { }

	private static void set_SaidAt(float value) { }

	private static void set_Version(int value) { }

	public static void Start(GillaComputer at, Lobby kind) { }

}

