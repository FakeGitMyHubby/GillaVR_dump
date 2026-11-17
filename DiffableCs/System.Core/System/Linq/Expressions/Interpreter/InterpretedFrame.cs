namespace System.Linq.Expressions.Interpreter;

internal sealed class InterpretedFrame
{
	internal sealed class DebugView
	{
		internal sealed class DebugView
		{
			private readonly InstructionArray _array; //Field offset: 0x10

			public DebugView(InstructionArray array) { }

			[CompilerGenerated]
			private int <GetInstructionViews>b__4_0(int index) { }

			public InstructionView[] GetInstructionViews(bool includeDebugCookies = null) { }

		}


		internal static InstructionView[] GetInstructionViews(IReadOnlyList<Instruction> instructions, IReadOnlyList<object> objects, Func<int, int> labelIndexer, IReadOnlyList<KeyValuePair<int, object>> debugCookies) { }

	}

	[ThreadStatic]
	private static InterpretedFrame s_currentFrame; //Field offset: 0x80000000
	internal readonly Interpreter Interpreter; //Field offset: 0x10
	internal InterpretedFrame _parent; //Field offset: 0x18
	private readonly int[] _continuations; //Field offset: 0x20
	private int _continuationIndex; //Field offset: 0x28
	private int _pendingContinuation; //Field offset: 0x2C
	private object _pendingValue; //Field offset: 0x30
	public readonly object[] Data; //Field offset: 0x38
	public readonly IStrongBox[] Closure; //Field offset: 0x40
	public int StackIndex; //Field offset: 0x48
	public int InstructionIndex; //Field offset: 0x4C

	public string Name
	{
		 get { } //Length: 24
	}

	public InterpretedFrame Parent
	{
		 get { } //Length: 8
	}

	internal InterpretedFrame(Interpreter interpreter, IStrongBox[] closure) { }

	public void Dup() { }

	internal InterpretedFrame Enter() { }

	public string get_Name() { }

	public InterpretedFrame get_Parent() { }

	public DebugInfo GetDebugInfo(int instructionIndex) { }

	[IteratorStateMachine(typeof(<GetStackTraceDebugInfo>d__29))]
	public IEnumerable<InterpretedFrameInfo> GetStackTraceDebugInfo() { }

	public int Goto(int labelIndex, object value, bool gotoExceptionHandler) { }

	internal bool IsJumpHappened() { }

	internal void Leave(InterpretedFrame prevFrame) { }

	public object Peek() { }

	public object Pop() { }

	internal void PopPendingContinuation() { }

	public void Push(short value) { }

	public void Push(sbyte value) { }

	public void Push(object value) { }

	public void Push(byte value) { }

	public void Push(ushort value) { }

	public void Push(bool value) { }

	public void Push(int value) { }

	public void PushContinuation(int continuation) { }

	internal void PushPendingContinuation() { }

	public void RemoveContinuation() { }

	internal void SaveTraceToException(Exception exception) { }

	internal void SetStackDepth(int depth) { }

	public int YieldToCurrentContinuation() { }

	public int YieldToPendingContinuation() { }

}

