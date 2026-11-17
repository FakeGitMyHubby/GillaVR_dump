namespace System.Reflection;

internal struct MonoMethodInfo
{
	private Type parent; //Field offset: 0x0
	private Type ret; //Field offset: 0x8
	internal MethodAttributes attrs; //Field offset: 0x10
	internal MethodImplAttributes iattrs; //Field offset: 0x14
	private CallingConventions callconv; //Field offset: 0x18

	private static int get_method_attributes(nint handle) { }

	private static void get_method_info(nint handle, out MonoMethodInfo info) { }

	private static ParameterInfo[] get_parameter_info(nint handle, MemberInfo member) { }

	private static MarshalAsAttribute get_retval_marshal(nint handle) { }

	internal static MethodAttributes GetAttributes(nint handle) { }

	internal static CallingConventions GetCallingConvention(nint handle) { }

	internal static Type GetDeclaringType(nint handle) { }

	internal static MethodImplAttributes GetMethodImplementationFlags(nint handle) { }

	internal static MonoMethodInfo GetMethodInfo(nint handle) { }

	internal static ParameterInfo[] GetParametersInfo(nint handle, MemberInfo member) { }

	internal static ParameterInfo GetReturnParameterInfo(RuntimeMethodInfo method) { }

	internal static Type GetReturnType(nint handle) { }

}

