namespace Fusion;

public static class Assert
{

	public static void Always(bool condition, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	public static void Always(bool condition, T0 arg0, T1 arg1, T0 arg2) { }

	public static void Always(bool condition, T3 arg0, T0 arg1) { }

	public static void Always(bool condition, T2 arg0) { }

	public static void Always(bool condition, string format, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	public static void Always(bool condition, string format, T0 arg0, T1 arg1, T0 arg2) { }

	public static void Always(bool condition, string format, T arg0, T0 arg1) { }

	public static void Always(bool condition, string format, T4 arg0) { }

	public static void Always(bool condition, string error = null) { }

	public static void AlwaysFail() { }

	public static void AlwaysFail(T3 error) { }

	public static void AlwaysFail(object error) { }

	public static void AlwaysFail(string error) { }

	public static void Check(bool condition, T2 arg0, T3 arg1, T0 arg2, T1 arg3, T2 arg4) { }

	public static void Check(ReadOnlySpan<T> condition, string error = null) { }

	public static void Check(bool condition, T0 arg0, T1 arg1, T0 arg2) { }

	public static void Check(object condition, string error = null) { }

	public static void Check(bool condition, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	public static void Check(bool condition, string error = null) { }

	public static void Check(bool condition, string format, T arg0) { }

	public static void Check(bool condition, string format, T arg0, T0 arg1) { }

	public static void Check(void* condition, string error = null) { }

	public static void Check(bool condition, string format, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

	public static void Check(bool condition, T2 arg0) { }

	public static void Check(bool condition, T3 arg0, T0 arg1) { }

	public static void Check(bool condition, string format, T0 arg0, T1 arg1, T0 arg2) { }

	public static void Fail(string format, object[] args) { }

	public static void Fail(string error) { }

	public static void Fail() { }

	public static void Log(bool condition, string format, T0 arg0, T1 arg1, T0 arg2) { }

	public static void Log(bool condition, string message) { }

	public static void Log(bool condition, string format, T2 arg0) { }

	public static void Log(bool condition, string format, T3 arg0, T0 arg1) { }

	public static void Log(bool condition, string format, T1 arg0, T2 arg1, T0 arg2, T1 arg3) { }

}

