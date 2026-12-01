namespace Newtonsoft.Json.Utilities;

internal static class EnumUtils
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EnumMemberAttribute, string> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <InitializeValuesAndNames>b__3_0(EnumMemberAttribute a) { }

	}

	internal static class BinderWrapper
	{
		public const string CSharpAssemblyName = null; //Field offset: 0x0
		private const string BinderTypeName = null; //Field offset: 0x0
		private const string CSharpArgumentInfoTypeName = null; //Field offset: 0x0
		private const string CSharpArgumentInfoFlagsTypeName = null; //Field offset: 0x0
		private const string CSharpBinderFlagsTypeName = null; //Field offset: 0x0
		private static object _getCSharpArgumentInfoArray; //Field offset: 0x0
		private static object _setCSharpArgumentInfoArray; //Field offset: 0x8
		private static MethodCall<object, object> _getMemberCall; //Field offset: 0x10
		private static MethodCall<object, object> _setMemberCall; //Field offset: 0x18
		private static bool _init; //Field offset: 0x20

		private static void CreateMemberCalls() { }

		private static object CreateSharpArgumentInfoArray(int[] values) { }

		public static CallSiteBinder GetMember(string name, Type context) { }

		private static void Init() { }

		public static CallSiteBinder SetMember(string name, Type context) { }

	}

	private const char EnumSeparatorChar = null; //Field offset: 0x0
	private const string EnumSeparatorString = null; //Field offset: 0x0
	private static readonly ThreadSafeStore<StructMultiKey<Type, NamingStrategy>, EnumInfo> ValuesAndNamesPerEnum; //Field offset: 0x0
	private static CamelCaseNamingStrategy _camelCaseNamingStrategy; //Field offset: 0x8

	private static EnumUtils() { }

	private static Nullable<int> FindIndexByName(string[] enumNames, string value, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	public static EnumInfo GetEnumValuesAndNames(Type enumType) { }

	public static IList<T> GetFlagsValues(T value) { }

	private static EnumInfo InitializeValuesAndNames(StructMultiKey<Type, NamingStrategy> key) { }

	private static string InternalFlagsFormat(EnumInfo entry, ulong result) { }

	private static Nullable<int> MatchName(string value, string[] enumNames, string[] resolvedNames, int valueIndex, int valueSubstringLength, StringComparison comparison) { }

	public static object ParseEnum(Type enumType, NamingStrategy namingStrategy, string value, bool disallowNumber) { }

	private static ulong ToUInt64(object value) { }

	public static bool TryToString(Type enumType, object value, bool camelCase, out string name) { }

	public static bool TryToString(Type enumType, object value, NamingStrategy namingStrategy, out string name) { }

}

