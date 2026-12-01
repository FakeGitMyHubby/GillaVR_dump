namespace System.Linq.Expressions.Interpreter;

internal class LightLambda
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Expression, bool> <>9__56_1; //Field offset: 0x8
		public static Func<SwitchCase, bool> <>9__56_0; //Field offset: 0x10
		public static Action<LightCompiler, Expression> <>9__101_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal void <CompileNoLabelPush>b__101_0(LightCompiler this, Expression e) { }

		internal bool <CompileSwitchExpression>b__56_0(SwitchCase c) { }

		internal bool <CompileSwitchExpression>b__56_1(Expression t) { }

	}

	private class DebugViewPrinter
	{
		private readonly Interpreter _interpreter; //Field offset: 0x10
		private readonly Dictionary<int, int> _tryStart; //Field offset: 0x18
		private readonly Dictionary<int, string> _handlerEnter; //Field offset: 0x20
		private readonly Dictionary<int, int> _handlerExit; //Field offset: 0x28
		private string _indent; //Field offset: 0x30

		public DebugViewPrinter(Interpreter interpreter) { }

		private void AddHandlerExit(int index) { }

		private void AddTryStart(int index) { }

		private void Analyze() { }

		private void Dedent() { }

		private void EmitExits(StringBuilder sb, int index) { }

		private void Indent() { }

		public override string ToString() { }

	}

	private static readonly CacheDict<Type, Func<LightLambda, Delegate>> _runCache; //Field offset: 0x0
	private readonly IStrongBox[] _closure; //Field offset: 0x10
	private readonly Interpreter _interpreter; //Field offset: 0x18
	private readonly LightDelegateCreator _delegateCreator; //Field offset: 0x20

	internal string DebugView
	{
		 get { } //Length: 108
	}

	private static LightLambda() { }

	internal LightLambda(LightDelegateCreator delegateCreator, IStrongBox[] closure) { }

	private Delegate CreateCustomDelegate(Type delegateType) { }

	internal string get_DebugView() { }

	private static Func<LightLambda, Delegate> GetRunDelegateCtor(Type delegateType) { }

	internal Delegate MakeDelegate(Type delegateType) { }

	private InterpretedFrame MakeFrame() { }

	internal static Delegate MakeRun0(LightLambda lambda) { }

	internal static Delegate MakeRun1(LightLambda lambda) { }

	internal static Delegate MakeRun10(LightLambda lambda) { }

	internal static Delegate MakeRun11(LightLambda lambda) { }

	internal static Delegate MakeRun12(LightLambda lambda) { }

	internal static Delegate MakeRun13(LightLambda lambda) { }

	internal static Delegate MakeRun14(LightLambda lambda) { }

	internal static Delegate MakeRun15(LightLambda lambda) { }

	internal static Delegate MakeRun2(LightLambda lambda) { }

	internal static Delegate MakeRun3(LightLambda lambda) { }

	internal static Delegate MakeRun4(LightLambda lambda) { }

	internal static Delegate MakeRun5(LightLambda lambda) { }

	internal static Delegate MakeRun6(LightLambda lambda) { }

	internal static Delegate MakeRun7(LightLambda lambda) { }

	internal static Delegate MakeRun8(LightLambda lambda) { }

	internal static Delegate MakeRun9(LightLambda lambda) { }

	private static Func<LightLambda, Delegate> MakeRunDelegateCtor(Type delegateType) { }

	internal static Delegate MakeRunVoid0(LightLambda lambda) { }

	internal static Delegate MakeRunVoid1(LightLambda lambda) { }

	internal static Delegate MakeRunVoid10(LightLambda lambda) { }

	internal static Delegate MakeRunVoid11(LightLambda lambda) { }

	internal static Delegate MakeRunVoid12(LightLambda lambda) { }

	internal static Delegate MakeRunVoid13(LightLambda lambda) { }

	internal static Delegate MakeRunVoid14(LightLambda lambda) { }

	internal static Delegate MakeRunVoid15(LightLambda lambda) { }

	internal static Delegate MakeRunVoid2(LightLambda lambda) { }

	internal static Delegate MakeRunVoid3(LightLambda lambda) { }

	internal static Delegate MakeRunVoid4(LightLambda lambda) { }

	internal static Delegate MakeRunVoid5(LightLambda lambda) { }

	internal static Delegate MakeRunVoid6(LightLambda lambda) { }

	internal static Delegate MakeRunVoid7(LightLambda lambda) { }

	internal static Delegate MakeRunVoid8(LightLambda lambda) { }

	internal static Delegate MakeRunVoid9(LightLambda lambda) { }

	public object Run(object[] arguments) { }

	internal T Run0() { }

	internal TRet Run1(TRet arg0) { }

	internal T8 Run10(T7 arg0, T8 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9) { }

	internal T9 Run11(T8 arg0, T9 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10) { }

	internal T10 Run12(T9 arg0, T10 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11) { }

	internal T11 Run13(T10 arg0, T11 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12) { }

	internal T12 Run14(T11 arg0, T12 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12, T11 arg13) { }

	internal T13 Run15(T12 arg0, T13 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12, T11 arg13, T12 arg14) { }

	internal T0 Run2(TRet arg0, T0 arg1) { }

	internal T1 Run3(T0 arg0, T1 arg1, T0 arg2) { }

	internal T2 Run4(T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	internal T3 Run5(T2 arg0, T3 arg1, T0 arg2, T1 arg3, T2 arg4) { }

	internal T4 Run6(T3 arg0, T4 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5) { }

	internal T5 Run7(T4 arg0, T5 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6) { }

	internal T6 Run8(T5 arg0, T6 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7) { }

	internal T7 Run9(T6 arg0, T7 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8) { }

	public object RunVoid(object[] arguments) { }

	internal void RunVoid0() { }

	internal void RunVoid1(T0 arg0) { }

	internal void RunVoid10(T9 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9) { }

	internal void RunVoid11(T10 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10) { }

	internal void RunVoid12(T11 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11) { }

	internal void RunVoid13(T12 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12) { }

	internal void RunVoid14(T13 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12, T11 arg13) { }

	internal void RunVoid15(T14 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8, T7 arg9, T8 arg10, T9 arg11, T10 arg12, T11 arg13, T12 arg14) { }

	internal void RunVoid2(T1 arg0, TRet arg1) { }

	internal void RunVoid3(T2 arg0, TRet arg1, T0 arg2) { }

	internal void RunVoid4(T3 arg0, TRet arg1, T0 arg2, T1 arg3) { }

	internal void RunVoid5(T4 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4) { }

	internal void RunVoid6(T5 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5) { }

	internal void RunVoid7(T6 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6) { }

	internal void RunVoid8(T7 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7) { }

	internal void RunVoid9(T8 arg0, TRet arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6, T5 arg7, T6 arg8) { }

	internal void RunVoidRef2(ref T13 arg0, ref T14 arg1) { }

}

