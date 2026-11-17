namespace Fusion;

internal sealed class UnityLogStream : LogStream
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<StringBuilder> <>9__12_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal StringBuilder <.ctor>b__12_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal void <Log>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal void <Log>b__0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass8_0
	{
		public ExceptionDispatchInfo edi; //Field offset: 0x10

		public <>c__DisplayClass8_0() { }

		internal void <Log>b__0() { }

	}

	private readonly FusionUnityLoggerBase _logger; //Field offset: 0x10
	private readonly LogLevel _logLevel; //Field offset: 0x18
	private readonly string _prefix; //Field offset: 0x20
	private readonly LogFlags _flags; //Field offset: 0x28

	public UnityLogStream(FusionUnityLoggerBase logger, LogLevel logLevel, TraceChannels channel, LogFlags flags) { }

	[HideInCallstack]
	public override void Log(ILogSource source, string message) { }

	[HideInCallstack]
	public override void Log(string message) { }

	[HideInCallstack]
	public override void Log(ILogSource source, string message, Exception error) { }

	[HideInCallstack]
	public override void Log(string message, Exception error) { }

	[HideInCallstack]
	public override void Log(ILogSource source, Exception error) { }

	[HideInCallstack]
	public override void Log(Exception error) { }

}

