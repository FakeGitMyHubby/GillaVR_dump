namespace Fusion;

public abstract class FusionUnityLoggerBase : IEquatable<T>
{
	[IsReadOnly]
	protected internal struct LogContext
	{
		public readonly string Message; //Field offset: 0x0
		public readonly ILogSource Source; //Field offset: 0x8
		public readonly string Prefix; //Field offset: 0x10
		public readonly LogFlags Flags; //Field offset: 0x18

		public LogContext(string message, string prefix, ILogSource source, LogFlags flags) { }

	}

	internal class LogTracker : IEquatable<T>
	{
		[CompilerGenerated]
		private readonly ulong <Threshold>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private readonly bool <Repeat>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private readonly Dictionary<ulong, ulong> <Tracker>k__BackingField; //Field offset: 0x20

		[CompilerGenerated]
		[Nullable(1)]
		protected virtual Type EqualityContract
		{
			[CompilerGenerated]
			[NullableContext(1)]
			 get { } //Length: 96
		}

		public bool Repeat
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public ulong Threshold
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		internal Dictionary<ulong, ulong> Tracker
		{
			[CompilerGenerated]
			 get { } //Length: 8
		}

		public LogTracker(ulong Threshold, bool Repeat) { }

		[CompilerGenerated]
		protected LogTracker(LogTracker original) { }

		[CompilerGenerated]
		[NullableContext(1)]
		public virtual LogTracker <Clone>$() { }

		public static LogTracker Create(ulong threshold, bool repeat) { }

		[CompilerGenerated]
		public void Deconstruct(out ulong Threshold, out bool Repeat) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public override bool Equals(object obj) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public virtual bool Equals(LogTracker other) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual Type get_EqualityContract() { }

		[CompilerGenerated]
		public bool get_Repeat() { }

		[CompilerGenerated]
		public ulong get_Threshold() { }

		[CompilerGenerated]
		internal Dictionary<ulong, ulong> get_Tracker() { }

		[CompilerGenerated]
		public override int GetHashCode() { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Equality(LogTracker left, LogTracker right) { }

		[CompilerGenerated]
		[NullableContext(2)]
		public static bool op_Inequality(LogTracker left, LogTracker right) { }

		[CompilerGenerated]
		[NullableContext(1)]
		protected virtual bool PrintMembers(StringBuilder builder) { }

		internal void ResetAllTrackers() { }

		internal void ResetTracker(int dynamicUniqueId) { }

		public override string ToString() { }

	}

	private readonly Thread _mainThread; //Field offset: 0x10
	private readonly StringBuilder _mainThreadBuilder; //Field offset: 0x18
	private readonly ThreadLocal<StringBuilder> _threadedStringBuilder; //Field offset: 0x20
	public bool AddHashCodePrefix; //Field offset: 0x28
	public string GlobalPrefix; //Field offset: 0x30
	public string GlobalPrefixColor; //Field offset: 0x38
	public Color32 MaxRandomColor; //Field offset: 0x40
	public Color32 MinRandomColor; //Field offset: 0x44
	public string NameUnavailableInWorkerThreadLabel; //Field offset: 0x48
	public string NameUnavailableObjectDestroyedLabel; //Field offset: 0x50
	public bool UseColorTags; //Field offset: 0x58
	public bool UseGlobalPrefix; //Field offset: 0x59
	public string DebugPrefix; //Field offset: 0x60
	public string TracePrefix; //Field offset: 0x68

	public static Color32 DefaultDarkPrefixColor
	{
		 get { } //Length: 12
	}

	public static Color32 DefaultLightPrefixColor
	{
		 get { } //Length: 12
	}

	private bool IsInMainThread
	{
		 get { } //Length: 32
	}

	public FusionUnityLoggerBase(Thread mainThread = null, bool isDarkMode = null) { }

	[CompilerGenerated]
	internal static ulong <GetRandomColor>g__NextSplitMix64|22_0(ref ulong x) { }

	public void AppendNameThreadSafe(StringBuilder builder, Object obj) { }

	protected void AppendPrefix(StringBuilder sb, LogFlags flags, string prefix) { }

	private static int Color32ToRGB24(Color32 c) { }

	private static string Color32ToRGBString(Color32 c) { }

	public LogStream CreateLogStream(LogLevel logLevel, LogFlags flags, TraceChannels channel) { }

	protected internal virtual ValueTuple<string, Object> CreateMessage(in LogContext context) { }

	public void Dispose() { }

	public static Color32 get_DefaultDarkPrefixColor() { }

	public static Color32 get_DefaultLightPrefixColor() { }

	private bool get_IsInMainThread() { }

	private int GetColorFromHash(string name) { }

	private static int GetRandomColor(int seed, Color32 min, Color32 max) { }

	protected StringBuilder GetThreadSafeStringBuilder(out bool isMainThread) { }

}

