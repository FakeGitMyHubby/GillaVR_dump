namespace System.Dynamic.Utils;

internal static class TypeExtensions
{
	private static readonly CacheDict<MethodBase, ParameterInfo[]> s_paramInfoCache; //Field offset: 0x0

	private static TypeExtensions() { }

	public static MethodInfo GetAnyStaticMethodValidated(Type type, string name, Type[] types) { }

	internal static ParameterInfo[] GetParametersCached(MethodBase method) { }

	public static Type GetReturnType(MethodBase mi) { }

	public static TypeCode GetTypeCode(Type type) { }

	private static bool MatchesArgumentTypes(MethodInfo mi, Type[] argTypes) { }

}

