namespace System.Diagnostics;

[ComVisible(True)]
[MonoTODO("Serialized objects are not compatible with .NET")]
public class StackTrace
{
	[ComVisible(True)]
	[Flags]
	public enum DebuggingModes : int
	{
		None = null,
		Default = null,
		DisableOptimizations = null,
		IgnoreSymbolStoreSequencePoints = null,
		EnableEditAndContinue = null,
	}

	private static bool isAotidSet; //Field offset: 0x0
	private static string aotid; //Field offset: 0x8
	private StackFrame[] frames; //Field offset: 0x10
	private readonly StackTrace[] captured_traces; //Field offset: 0x18
	private bool debug_info; //Field offset: 0x20

	public virtual int FrameCount
	{
		 get { } //Length: 24
	}

	public StackTrace() { }

	public StackTrace(bool fNeedFileInfo) { }

	public StackTrace(int skipFrames, bool fNeedFileInfo) { }

	public StackTrace(Exception e, bool fNeedFileInfo) { }

	public StackTrace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	private bool AddFrames(StringBuilder sb, bool separator, out bool isAsync) { }

	private static void ConvertAsyncStateMachineMethod(ref MethodBase method, ref Type declaringType) { }

	public virtual int get_FrameCount() { }

	private static StackFrame[] get_trace(Exception e, int skipFrames, bool fNeedFileInfo) { }

	private static string GetAotId() { }

	public virtual StackFrame GetFrame(int index) { }

	[ComVisible(False)]
	public virtual StackFrame[] GetFrames() { }

	private void GetFullNameForStackTrace(StringBuilder sb, MethodBase mi, bool needsNewLine, out bool skipped, out bool isAsync) { }

	private void init_frames(int skipFrames, bool fNeedFileInfo) { }

	public override string ToString() { }

	internal string ToString(TraceFormat traceFormat) { }

}

