namespace System.Reflection;

internal static class SignatureTypeExtensions
{

	internal static bool MatchesExactly(SignatureType pattern, Type actual) { }

	public static bool MatchesParameterTypeExactly(Type pattern, ParameterInfo parameter) { }

	private static Type TryMakeArrayType(Type type) { }

	private static Type TryMakeArrayType(Type type, int rank) { }

	private static Type TryMakeByRefType(Type type) { }

	private static Type TryMakeGenericType(Type type, Type[] instantiation) { }

	private static Type TryMakePointerType(Type type) { }

	private static Type TryResolve(SignatureType signatureType, Type[] genericMethodParameters) { }

	internal static Type TryResolveAgainstGenericMethod(SignatureType signatureType, MethodInfo genericMethod) { }

}

