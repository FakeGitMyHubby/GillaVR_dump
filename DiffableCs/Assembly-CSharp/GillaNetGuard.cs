//Type is in global namespace

public static class GillaNetGuard
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		public Action<string> done; //Field offset: 0x10
		public Action<string> failed; //Field offset: 0x18

		public <>c__DisplayClass74_0() { }

		internal void <ReadClosedFromPlayFab>b__0(GetUserDataResult r) { }

		internal void <ReadClosedFromPlayFab>b__1(PlayFabError e) { }

	}

	public sealed class Holder
	{
		private const float HandedOnFor = null; //Field offset: 0x0
		private PlayerRef now; //Field offset: 0x10
		private PlayerRef was; //Field offset: 0x14
		private float wasTill; //Field offset: 0x18

		public Holder() { }

		public bool Is(NetworkObject o, PlayerRef from) { }

		public void Watch(NetworkObject o) { }

	}

	public enum Kind : int
	{
		Pick = null,
		Scratch = null,
		Clang = null,
		Splash = null,
		Egg = null,
		Stood = null,
		Door = null,
		PutIn = null,
	}

	public const float Slack = null; //Field offset: 0x0
	public const float MovingSlack = null; //Field offset: 0x0
	private static readonly Dictionary<ValueTuple<PlayerRef, Kind>, Vector2> budgets; //Field offset: 0x0
	private static PlayerRef master; //Field offset: 0x8
	private static int masterFrame; //Field offset: 0xC
	private static NetworkRunner masterRunner; //Field offset: 0x10
	private static float toldAt; //Field offset: 0x18

	private static GillaNetGuard() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static void Ignore(NetworkBehaviour thing, string what, int most) { }

	public static bool IsMaster(NetworkRunner runner, PlayerRef p) { }

	public static bool IsMasters(NetworkObject o) { }

	public static PlayerRef Master(NetworkRunner runner) { }

	public static bool Near(PlayerRef from, Vector3 at, float reach, float slack) { }

	public static int Owned(IEnumerable<T> all, T self, PlayerRef owner, Func<T, bool> counts = null) { }

	public static bool Spend(PlayerRef from, Kind kind, float rate, float burst) { }

}

