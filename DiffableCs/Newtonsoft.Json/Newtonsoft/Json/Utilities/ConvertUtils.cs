namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal static class ConvertUtils
{
	[NullableContext(0)]
	internal enum ConvertResult : int
	{
		Success = null,
		CannotConvertNull = null,
		NotInstantiableType = null,
		NoValidConversion = null,
	}

	[NullableContext(0)]
	private static class EmptyArrayContainer`1
	{
		[Nullable(1)]
		public static readonly T[] Empty; //Field offset: 0x0

		private static EmptyArrayContainer`1() { }

	}

	private static readonly Dictionary<Type, PrimitiveTypeCode> TypeCodeMap; //Field offset: 0x0
	private static readonly TypeInformation[] PrimitiveTypeCodes; //Field offset: 0x8
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1, 2, 2, 2})]
	private static readonly ThreadSafeStore<StructMultiKey<Type, Type>, Func<object, object>> CastConverters; //Field offset: 0x10

	private static ConvertUtils() { }

	public static object Convert(object initialValue, CultureInfo culture, Type targetType) { }

	public static object ConvertOrCast(object initialValue, CultureInfo culture, Type targetType) { }

	[NullableContext(2)]
	private static Func<object, object> CreateCastConverter(StructMultiKey<Type, Type> t) { }

	public static ParseResult DecimalTryParse(char[] chars, int start, int length, out decimal value) { }

	private static object EnsureTypeAssignable(object value, Type initialType, Type targetType) { }

	public static object FromBigInteger(BigInteger i, Type targetType) { }

	public static PrimitiveTypeCode GetTypeCode(Type t) { }

	public static PrimitiveTypeCode GetTypeCode(Type t, out bool isEnum) { }

	public static TypeInformation GetTypeInformation(IConvertible convertable) { }

	public static ParseResult Int32TryParse(char[] chars, int start, int length, out int value) { }

	public static ParseResult Int64TryParse(char[] chars, int start, int length, out long value) { }

	public static bool IsConvertible(Type t) { }

	public static bool IsInteger(object value) { }

	public static TimeSpan ParseTimeSpan(string input) { }

	internal static BigInteger ToBigInteger(object value) { }

	private static bool TryConvert(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	public static bool TryConvertGuid(string s, out Guid g) { }

	private static ConvertResult TryConvertInternal(object initialValue, CultureInfo culture, Type targetType, out object value) { }

	public static bool TryHexTextToInt(char[] text, int start, int end, out int value) { }

	public static bool VersionTryParse(string input, out Version result) { }

}

