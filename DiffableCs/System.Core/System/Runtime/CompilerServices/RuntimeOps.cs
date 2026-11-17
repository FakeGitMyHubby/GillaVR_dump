namespace System.Runtime.CompilerServices;

[DebuggerStepThrough]
[EditorBrowsable(1)]
public static class RuntimeOps
{

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static bool ExpandoCheckVersion(ExpandoObject expando, object version) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static void ExpandoPromoteClass(ExpandoObject expando, object oldClass, object newClass) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static bool ExpandoTryDeleteValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static bool ExpandoTryGetValue(ExpandoObject expando, object indexClass, int index, string name, bool ignoreCase, out object value) { }

	[EditorBrowsable(1)]
	[Obsolete("do not use this method", True)]
	public static object ExpandoTrySetValue(ExpandoObject expando, object indexClass, int index, object value, string name, bool ignoreCase) { }

}

