namespace Newtonsoft.Json.Utilities;

internal static class TypeExtensions
{

	public static Assembly Assembly(Type type) { }

	public static bool AssignableToTypeName(Type type, string fullTypeName, bool searchInterfaces, out Type match) { }

	public static bool AssignableToTypeName(Type type, string fullTypeName, bool searchInterfaces) { }

	public static Type BaseType(Type type) { }

	public static bool ContainsGenericParameters(Type type) { }

	public static bool ImplementInterface(Type type, Type interfaceType) { }

	public static bool IsAbstract(Type type) { }

	public static bool IsClass(Type type) { }

	public static bool IsEnum(Type type) { }

	public static bool IsGenericType(Type type) { }

	public static bool IsGenericTypeDefinition(Type type) { }

	public static bool IsInterface(Type type) { }

	public static bool IsPrimitive(Type type) { }

	public static bool IsSealed(Type type) { }

	public static bool IsValueType(Type type) { }

	public static bool IsVisible(Type type) { }

	public static MemberTypes MemberType(MemberInfo memberInfo) { }

	public static MethodInfo Method(Delegate d) { }

}

