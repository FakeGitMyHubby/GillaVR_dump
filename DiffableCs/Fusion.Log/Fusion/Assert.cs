namespace Fusion;

public static class Assert
{

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Always(bool condition, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Always(bool condition, T0 arg0, T1 arg1, T2 arg2) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Always(bool condition, T0 arg0, T1 arg1) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Always(bool condition, T0 arg0) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Always(bool condition, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Always(bool condition, string format, T0 arg0, T1 arg1, T2 arg2) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Always(bool condition, string format, T0 arg0, T1 arg1) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Always(bool condition, string format, T0 arg0) { }

	[AssertionMethod]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Always(bool condition, string error = null) { }

	[DoesNotReturn]
	[HideInCallstack]
	[Obsolete("Use overload with a message instead")]
	public static void AlwaysFail() { }

	[DoesNotReturn]
	[HideInCallstack]
	public static void AlwaysFail(T error) { }

	[DoesNotReturn]
	[HideInCallstack]
	public static void AlwaysFail(object error) { }

	[DoesNotReturn]
	[HideInCallstack]
	public static void AlwaysFail(string error) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, T0 arg0, T1 arg1, T2 arg2, T3 arg3, T4 arg4) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:null=>halt")]
	[HideInCallstack]
	public static void Check(ReadOnlySpan<T> condition, string error = null) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, T0 arg0, T1 arg1, T2 arg2) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:null=>halt")]
	[HideInCallstack]
	public static void Check(object condition, string error = null) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, string error = null) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Check(bool condition, string format, T0 arg0) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Check(bool condition, string format, T0 arg0, T1 arg1) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:null=>halt")]
	[HideInCallstack]
	public static void Check(void* condition, string error = null) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Check(bool condition, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, T0 arg0) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	public static void Check(bool condition, T0 arg0, T1 arg1) { }

	[AssertionMethod]
	[Conditional("DEBUG")]
	[ContractAnnotation("condition:false=>halt")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Check(bool condition, string format, T0 arg0, T1 arg1, T2 arg2) { }

	[Conditional("DEBUG")]
	[DoesNotReturn]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Fail(string format, object[] args) { }

	[Conditional("DEBUG")]
	[DoesNotReturn]
	[HideInCallstack]
	public static void Fail(string error) { }

	[Conditional("DEBUG")]
	[DoesNotReturn]
	[HideInCallstack]
	public static void Fail() { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Log(bool condition, string format, T0 arg0, T1 arg1, T2 arg2) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	public static void Log(bool condition, string message) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Log(bool condition, string format, T0 arg0) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Log(bool condition, string format, T0 arg0, T1 arg1) { }

	[Conditional("DEBUG")]
	[HideInCallstack]
	[StringFormatMethod("format")]
	public static void Log(bool condition, string format, T0 arg0, T1 arg1, T2 arg2, T3 arg3) { }

}

