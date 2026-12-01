//Type is in global namespace

public class GillaBotReport : MonoBehaviour
{
	private sealed class <>c__DisplayClass7_0
	{
		public string label; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <Sells>b__0(Item i) { }

	}

	private class Answer
	{
		public bool ok; //Field offset: 0x10
		public string refused; //Field offset: 0x18
		public long wait; //Field offset: 0x20

		public Answer() { }

	}

	private class Waiting
	{
		public string kind; //Field offset: 0x10
		public string what; //Field offset: 0x18
		public string how; //Field offset: 0x20
		public string caller; //Field offset: 0x28
		public string by; //Field offset: 0x30
		public int count; //Field offset: 0x38
		public int tries; //Field offset: 0x3C
		public float notBefore; //Field offset: 0x40

		public Waiting() { }

	}

	private static string <LastAnswer>k__BackingField; //Field offset: 0x0
	private static readonly Dictionary<string, float> reachPad; //Field offset: 0x8
	internal static bool sending; //Field offset: 0x10
	private static bool lensPalm; //Field offset: 0x11
	internal static bool toldNoScript; //Field offset: 0x12
	private static string <WaveShade>k__BackingField; //Field offset: 0x18
	private static int <LoopNoise>k__BackingField; //Field offset: 0x20
	private static GillaBotReport stepGap; //Field offset: 0x28
	internal static GillaBotReport pump; //Field offset: 0x30
	internal static readonly Dictionary<string, float> sentAt; //Field offset: 0x38
	private static int <ArmLamp>k__BackingField; //Field offset: 0x40
	private static readonly List<Waiting> labelGloss; //Field offset: 0x48
	private static bool dotCell; //Field offset: 0x50
	private static string <CoolSlots>k__BackingField; //Field offset: 0x58
	private static readonly List<Waiting> waiting; //Field offset: 0x60
	private static string <LastSent>k__BackingField; //Field offset: 0x68
	private static int <Dropped>k__BackingField; //Field offset: 0x70
	private static int <Sent>k__BackingField; //Field offset: 0x74
	private float reachDepth; //Field offset: 0x20
	private float nextKeep; //Field offset: 0x24

	public static int ArmLamp
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static string CoolSlots
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	public static int Dropped
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static string LastAnswer
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static string LastSent
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static int LoopNoise
	{
		 get { } //Length: 88
		private set { } //Length: 92
	}

	public static int LowerBounds
	{
		 get { } //Length: 112
	}

	public static int Sent
	{
		 get { } //Length: 124
		private set { } //Length: 120
	}

	public static int WaitingCount
	{
		 get { } //Length: 124
	}

	public static string WaveShade
	{
		 get { } //Length: 88
		private set { } //Length: 96
	}

	private static GillaBotReport() { }

	public GillaBotReport() { }

	private void Answered(Waiting w, string json) { }

	private static Dictionary<string, object> ArgsOf(Waiting w) { }

	private static void Boot() { }

	public static string CacheEcho(string frame, int weight) { }

	public static string Clean(string s, int most) { }

	private static Dictionary<string, object> CollectArc(Waiting count) { }

	public static void DimRingDial(string span) { }

	private static void DropSpot(Dictionary<string, object> depth) { }

	private void Failed(Waiting w, string why) { }

	public static void FillPage(string slot, string rim, string count, string beat, string rim) { }

	private static void Forget() { }

	public static int get_ArmLamp() { }

	public static string get_CoolSlots() { }

	public static int get_Dropped() { }

	public static string get_LastAnswer() { }

	public static string get_LastSent() { }

	public static int get_LoopNoise() { }

	public static int get_LowerBounds() { }

	public static int get_Sent() { }

	public static int get_WaitingCount() { }

	public static string get_WaveShade() { }

	private static void Handed(Dictionary<string, object> args) { }

	public static void LerpRimPhase(string offset, string cue, string ring, string offset, string index) { }

	public static void LobbyCodeTyped(string code) { }

	private void MergeGrain(Waiting depth, string cue) { }

	private void QueuePivotGauge(Waiting size) { }

	private static void Requeue(Waiting w) { }

	private void RoundFlare(Waiting ratio, string rows) { }

	private void SampleFog(Waiting page, string rim) { }

	public static void SampleShadowArea(string size) { }

	private void Send(Waiting w) { }

	private static void set_ArmLamp(int ring) { }

	private static void set_CoolSlots(string gap) { }

	private static void set_Dropped(int value) { }

	private static void set_LastAnswer(string value) { }

	private static void set_LastSent(string value) { }

	private static void set_LoopNoise(int layer) { }

	private static void set_Sent(int value) { }

	private static void set_WaveShade(string frame) { }

	public static string ShowStripe(string cue, int dot) { }

	private static void SpreadPhase(Waiting rim) { }

	private void SpreadPulse(Waiting span, string count) { }

	private void StampShadow(Waiting rows) { }

	public static void Tell(string kind, string what, string how, string caller, string by) { }

	private static Dictionary<string, object> ToggleCue(Waiting weight) { }

	private static void TogglePulseSeat(Waiting cell) { }

	private void Update() { }

	private static void WakeLamp(Dictionary<string, object> offset) { }

}

