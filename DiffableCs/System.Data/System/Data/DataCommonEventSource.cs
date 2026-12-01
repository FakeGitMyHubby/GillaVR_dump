namespace System.Data;

internal class DataCommonEventSource : EventSource
{
	internal static readonly DataCommonEventSource Log; //Field offset: 0x0
	private static long s_nextScopeId; //Field offset: 0x8

	private static DataCommonEventSource() { }

	public DataCommonEventSource() { }

	internal long EnterScope(string message) { }

	internal long EnterScope(string format, T5 arg1) { }

	internal long EnterScope(string format, T6 arg1, T1 arg2) { }

	internal long EnterScope(string format, T1 arg1, T2 arg2, T1 arg3) { }

	internal long EnterScope(string format, T2 arg1, T3 arg2, T1 arg3, T2 arg4) { }

	internal void ExitScope(long scopeId) { }

	internal void Trace(string message) { }

	internal void Trace(string format, T arg0) { }

	internal void Trace(string format, T arg0, T0 arg1) { }

	internal void Trace(string format, T0 arg0, T1 arg1, T0 arg2) { }

	internal void Trace(string format, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	internal void Trace(string format, T2 arg0, T3 arg1, T0 arg2, T1 arg3, T2 arg4) { }

	internal void Trace(string format, T3 arg0, T4 arg1, T0 arg2, T1 arg3, T2 arg4, T3 arg5, T4 arg6) { }

}

