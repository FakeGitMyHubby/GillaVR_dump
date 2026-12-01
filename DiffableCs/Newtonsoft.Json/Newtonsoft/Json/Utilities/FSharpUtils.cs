namespace Newtonsoft.Json.Utilities;

internal class FSharpUtils
{
	private sealed class <>c__4`1
	{
		public static readonly <>c__4<T> <>9; //Field offset: 0x0
		public static Func<ulong, bool> <>9__4_0; //Field offset: 0x0

		private static <>c__4`1() { }

		public <>c__4`1() { }

		internal bool <GetFlagsValues>b__4_0(ulong v) { }

	}

	private sealed class <>c__55`2
	{
		public static readonly <>c__55<TKey, TValue> <>9; //Field offset: 0x0
		public static Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>> <>9__55_1; //Field offset: 0x0

		private static <>c__55`2() { }

		public <>c__55`2() { }

		internal Tuple<TKey, TValue> <BuildMapCreator>b__55_1(KeyValuePair<TKey, TValue> kv) { }

	}

	private sealed class <>c__DisplayClass52_0
	{
		public MethodCall<object, object> call; //Field offset: 0x10
		public MethodCall<object, object> invoke; //Field offset: 0x18

		public <>c__DisplayClass52_0() { }

		internal object <CreateFSharpFuncCall>b__0(object target, object[] args) { }

	}

	private static readonly object Lock; //Field offset: 0x0
	public const string FSharpSetTypeName = null; //Field offset: 0x0
	public const string FSharpListTypeName = null; //Field offset: 0x0
	public const string FSharpMapTypeName = null; //Field offset: 0x0
	private static FSharpUtils _instance; //Field offset: 0x8
	private MethodInfo _ofSeq; //Field offset: 0x10
	private Type _mapType; //Field offset: 0x18
	private Assembly <FSharpCoreAssembly>k__BackingField; //Field offset: 0x20
	private MethodCall<object, object> <IsUnion>k__BackingField; //Field offset: 0x28
	private MethodCall<object, object> <GetUnionCases>k__BackingField; //Field offset: 0x30
	private MethodCall<object, object> <PreComputeUnionTagReader>k__BackingField; //Field offset: 0x38
	private MethodCall<object, object> <PreComputeUnionReader>k__BackingField; //Field offset: 0x40
	private MethodCall<object, object> <PreComputeUnionConstructor>k__BackingField; //Field offset: 0x48
	private Func<object, object> <GetUnionCaseInfoDeclaringType>k__BackingField; //Field offset: 0x50
	private Func<object, object> <GetUnionCaseInfoName>k__BackingField; //Field offset: 0x58
	private Func<object, object> <GetUnionCaseInfoTag>k__BackingField; //Field offset: 0x60
	private MethodCall<object, object> <GetUnionCaseInfoFields>k__BackingField; //Field offset: 0x68

	public Assembly FSharpCoreAssembly
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoDeclaringType
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MethodCall<object, object> GetUnionCaseInfoFields
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoName
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoTag
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MethodCall<object, object> GetUnionCases
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public static FSharpUtils Instance
	{
		 get { } //Length: 88
	}

	public MethodCall<object, object> IsUnion
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MethodCall<object, object> PreComputeUnionConstructor
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MethodCall<object, object> PreComputeUnionReader
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public MethodCall<object, object> PreComputeUnionTagReader
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static FSharpUtils() { }

	private FSharpUtils(Assembly fsharpCoreAssembly) { }

	public ObjectConstructor<object> BuildMapCreator() { }

	private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName) { }

	public ObjectConstructor<object> CreateMap(Type keyType, Type valueType) { }

	public ObjectConstructor<object> CreateSeq(Type t) { }

	public static void EnsureInitialized(Assembly fsharpCoreAssembly) { }

	public Assembly get_FSharpCoreAssembly() { }

	public Func<object, object> get_GetUnionCaseInfoDeclaringType() { }

	public MethodCall<object, object> get_GetUnionCaseInfoFields() { }

	public Func<object, object> get_GetUnionCaseInfoName() { }

	public Func<object, object> get_GetUnionCaseInfoTag() { }

	public MethodCall<object, object> get_GetUnionCases() { }

	public static FSharpUtils get_Instance() { }

	public MethodCall<object, object> get_IsUnion() { }

	public MethodCall<object, object> get_PreComputeUnionConstructor() { }

	public MethodCall<object, object> get_PreComputeUnionReader() { }

	public MethodCall<object, object> get_PreComputeUnionTagReader() { }

	private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags) { }

	private void set_FSharpCoreAssembly(Assembly value) { }

	private void set_GetUnionCaseInfoDeclaringType(Func<object, object> value) { }

	private void set_GetUnionCaseInfoFields(MethodCall<object, object> value) { }

	private void set_GetUnionCaseInfoName(Func<object, object> value) { }

	private void set_GetUnionCaseInfoTag(Func<object, object> value) { }

	private void set_GetUnionCases(MethodCall<object, object> value) { }

	private void set_IsUnion(MethodCall<object, object> value) { }

	private void set_PreComputeUnionConstructor(MethodCall<object, object> value) { }

	private void set_PreComputeUnionReader(MethodCall<object, object> value) { }

	private void set_PreComputeUnionTagReader(MethodCall<object, object> value) { }

}

