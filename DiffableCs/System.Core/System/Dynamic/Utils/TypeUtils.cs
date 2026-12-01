namespace System.Dynamic.Utils;

internal static class TypeUtils
{
	private sealed class Entry
	{
		internal readonly int _hash; //Field offset: 0x0
		internal readonly T _key; //Field offset: 0x0
		internal readonly T _value; //Field offset: 0x0

		internal Entry(int hash, T key, T value) { }

	}

	private static readonly Type[] s_arrayAssignableInterfaces; //Field offset: 0x0

	private static TypeUtils() { }

	public static bool AreEquivalent(Type t1, Type t2) { }

	public static bool AreReferenceAssignable(Type dest, Type src) { }

	private static MethodInfo FindConversionOperator(MethodInfo[] methods, Type typeFrom, Type typeTo) { }

	public static Type FindGenericType(Type definition, Type type) { }

	public static MethodInfo GetBooleanOperator(Type type, string name) { }

	public static MethodInfo GetInvokeMethod(Type delegateType) { }

	public static Type GetNonNullableType(Type type) { }

	public static Type GetNonRefType(Type type) { }

	public static Type GetNullableType(Type type) { }

	public static MethodInfo GetUserDefinedCoercionMethod(Type convertFrom, Type convertToType) { }

	private static bool HasArrayToInterfaceConversion(Type source, Type dest) { }

	public static bool HasBuiltInEqualityOperator(Type left, Type right) { }

	public static bool HasIdentityPrimitiveOrNullableConversionTo(Type source, Type dest) { }

	private static bool HasInterfaceToArrayConversion(Type source, Type dest) { }

	public static bool HasReferenceConversionTo(Type source, Type dest) { }

	public static bool HasReferenceEquality(Type left, Type right) { }

	public static bool IsArithmetic(Type type) { }

	public static bool IsBool(Type type) { }

	private static bool IsContravariant(Type t) { }

	public static bool IsConvertible(Type type) { }

	private static bool IsCovariant(Type t) { }

	private static bool IsDelegate(Type t) { }

	private static bool IsImplicitBoxingConversion(Type source, Type destination) { }

	public static bool IsImplicitlyConvertibleTo(Type source, Type destination) { }

	private static bool IsImplicitNullableConversion(Type source, Type destination) { }

	private static bool IsImplicitNumericConversion(Type source, Type destination) { }

	private static bool IsImplicitReferenceConversion(Type source, Type destination) { }

	public static bool IsInteger(Type type) { }

	public static bool IsIntegerOrBool(Type type) { }

	private static bool IsInvariant(Type t) { }

	public static bool IsLegalExplicitVariantDelegateConversion(Type source, Type dest) { }

	public static bool IsNullableOrReferenceType(Type type) { }

	public static bool IsNullableType(Type type) { }

	public static bool IsNumeric(Type type) { }

	public static bool IsNumericOrBool(Type type) { }

	public static bool IsSameOrSubclass(Type type, Type subType) { }

	public static bool IsUnsignedInt(Type type) { }

	public static bool IsValidInstanceType(MemberInfo member, Type instanceType) { }

	private static bool StrictHasReferenceConversionTo(Type source, Type dest, bool skipNonArray) { }

	public static void ValidateType(Type type, string paramName) { }

	public static void ValidateType(Type type, string paramName, bool allowByRef, bool allowPointer) { }

	public static bool ValidateType(Type type, string paramName, int index) { }

}

