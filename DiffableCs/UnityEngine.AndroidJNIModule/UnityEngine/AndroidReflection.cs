namespace UnityEngine;

internal class AndroidReflection
{
	private static readonly GlobalJavaObjectRef s_ReflectionHelperClass; //Field offset: 0x0
	private static readonly nint s_ReflectionHelperGetConstructorID; //Field offset: 0x8
	private static readonly nint s_ReflectionHelperGetMethodID; //Field offset: 0x10
	private static readonly nint s_ReflectionHelperGetFieldID; //Field offset: 0x18
	private static readonly nint s_ReflectionHelperGetFieldSignature; //Field offset: 0x20
	private static readonly nint s_ReflectionHelperNewProxyInstance; //Field offset: 0x28
	private static readonly nint s_ReflectionHelperCeateInvocationError; //Field offset: 0x30
	private static readonly nint s_FieldGetDeclaringClass; //Field offset: 0x38

	private static AndroidReflection() { }

	internal static nint CreateInvocationError(Exception ex, bool methodNotFound) { }

	public static nint GetConstructorMember(nint jclass, string signature) { }

	public static nint GetFieldClass(nint field) { }

	public static nint GetFieldMember(nint jclass, string fieldName, string signature, bool isStatic) { }

	public static string GetFieldSignature(nint field) { }

	private static nint GetMethodID(string clazz, string methodName, string signature) { }

	public static nint GetMethodMember(nint jclass, string methodName, string signature, bool isStatic) { }

	private static nint GetStaticMethodID(string clazz, string methodName, string signature) { }

	public static bool IsAssignableFrom(Type t, Type from) { }

	public static bool IsPrimitive(Type t) { }

	public static nint NewProxyInstance(nint player, nint delegateHandle, nint interfaze) { }

}

