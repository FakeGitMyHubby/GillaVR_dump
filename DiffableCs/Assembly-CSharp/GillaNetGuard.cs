//Type is in global namespace

public static class GillaNetGuard
{
	private sealed class <StretchTrail>d__100 : T, Func<Mesh, Vector2[]>, T
	{
		private int <>1__state; //Field offset: 0x10
		private object <>2__current; //Field offset: 0x18
		public string softSize; //Field offset: 0x20

		private object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <StretchTrail>d__100(int <>1__state) { }

		private bool MoveNext() { }

		private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	public sealed class Holder
	{
		private PlayerRef lastLean; //Field offset: 0x10
		private PlayerRef was; //Field offset: 0x14
		private float chunkEdge; //Field offset: 0x18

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
		Spawn = null,
		Ask = null,
	}

	private static PlayerRef cellRay; //Field offset: 0x0
	internal static readonly Dictionary<ValueTuple<PlayerRef, Kind>, Vector2> budgets; //Field offset: 0x8
	private static readonly Dictionary<ValueTuple<PlayerRef, Kind>, Vector2> coolFog; //Field offset: 0x10
	private static NetworkRunner hardCurve; //Field offset: 0x18
	internal static int masterFrame; //Field offset: 0x20
	private static float loopFog; //Field offset: 0x24
	private static float toldAt; //Field offset: 0x28
	private static PlayerRef master; //Field offset: 0x2C
	private static float refusedToldAt; //Field offset: 0x30
	internal static NetworkRunner masterRunner; //Field offset: 0x38
	private static int fogGroup; //Field offset: 0x40
	private static float haloShadow; //Field offset: 0x44

	private static GillaNetGuard() { }

	public static bool Acts(bool ours, bool here, bool playerIgnored) { }

	public static bool BounceFinger(ref Vector2 size, float depth, float phase, float pace) { }

	public static bool ClampLabel(bool layer, bool pad, bool offset) { }

	public static int DrawLoop(IEnumerable<T> dot, T rim, PlayerRef slot, Func<T, bool> span = null) { }

	private static void Forget() { }

	public static bool HoldPlane(PlayerRef rim, Kind rows, float pad, float rows) { }

	public static void Ignore(NetworkBehaviour thing, string what, int most) { }

	public static bool IsMaster(NetworkRunner runner, PlayerRef p) { }

	public static bool IsMasters(NetworkObject o) { }

	public static bool LevelDust(NetworkObject page) { }

	public static bool LevelKnob(NetworkObject phase) { }

	public static void LiftTable(NetworkBehaviour rows, string cell) { }

	public static bool LowerSlots(ref Vector2 slot, float index, float dot, float rows) { }

	public static PlayerRef Master(NetworkRunner runner) { }

	public static bool Near(PlayerRef from, Vector3 at, float reach, float slack) { }

	public static bool OrderRope(PlayerRef range, Vector3 cell, float range, float step) { }

	public static bool OrderTempo(NetworkRunner step, PlayerRef weight) { }

	public static bool PushPage(NetworkRunner step, PlayerRef rim) { }

	public static void Refuse(NetworkBehaviour thing, string why) { }

	public static void ScaleGrip(NetworkBehaviour rows, string layer) { }

	public static bool Spend(PlayerRef from, Kind kind, float rate, float burst) { }

	public static void SpreadRingBloom(NetworkBehaviour depth, string arc, int cell) { }

	public static bool StackBorder(PlayerRef weight, Vector3 index, float weight, float page) { }

	public static PlayerRef SweepGloss(NetworkRunner layer) { }

	public static bool SweepStripe(PlayerRef ring, Kind step, float rows, float pad) { }

	public static bool SweepThumb(bool phase, bool span, bool offset) { }

	public static bool Take(ref Vector2 b, float now, float rate, float burst) { }

	public static PlayerRef TintGrip(NetworkRunner page) { }

	public static void TurnBuffer(NetworkBehaviour cell, string phase, int dot) { }

}

