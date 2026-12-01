//Type is in global namespace

internal sealed class GillaSealedLog : Func<OpenXRFeature, string>
{
	private sealed class <>c__DisplayClass61_0
	{
		public GillaSawHits <>4__this; //Field offset: 0x10
		public Vector3 back; //Field offset: 0x18
		public Vector3 tip; //Field offset: 0x24
		public float half; //Field offset: 0x30
		public Vector3 normal; //Field offset: 0x34
		public float bestIn; //Field offset: 0x40
		public Cut best; //Field offset: 0x48
		public Vector3 bestAt; //Field offset: 0x50
		public Vector3 bestBar; //Field offset: 0x5C

		public <>c__DisplayClass61_0() { }

		internal bool <LateUpdate>b__1(ValueTuple<Object, GoreSection> k) { }

		internal void <LateUpdate>g__Try|0(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GillaWounds w) { }

	}

	private static readonly byte[] Exponent; //Field offset: 0x0
	private readonly ILogHandler inner; //Field offset: 0x10
	private readonly byte[] runKey; //Field offset: 0x18
	private readonly string header; //Field offset: 0x20
	private readonly RandomNumberGenerator random; //Field offset: 0x28
	private int sinceHeader; //Field offset: 0x30
	private float headerAt; //Field offset: 0x34
	private readonly object gate; //Field offset: 0x38

	private static GillaSealedLog() { }

	private GillaSealedLog(ILogHandler inner, string header) { }

	private void Emit(LogType type, Object context, string line) { }

	private static byte[] FromHex(string hex) { }

	public static void Install() { }

	public void LogException(Exception exception, Object context) { }

	public void LogFormat(LogType logType, Object context, string format, object[] args) { }

	private static GillaSealedLog Make(ILogHandler inner) { }

	private string Seal(string line) { }

}

