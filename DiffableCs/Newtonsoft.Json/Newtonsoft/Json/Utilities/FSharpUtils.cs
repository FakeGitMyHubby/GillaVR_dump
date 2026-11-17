namespace Newtonsoft.Json.Utilities;

[Nullable(0)]
[NullableContext(1)]
internal class FSharpUtils
{
	[CompilerGenerated]
	private sealed class <>c__4`1
	{
		[Nullable(0)]
		public static readonly <>c__4<T> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<ulong, bool> <>9__4_0; //Field offset: 0x0

		private static <>c__4`1() { }

		public <>c__4`1() { }

		internal bool <GetFlagsValues>b__4_0(ulong v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__55`2
	{
		[Nullable(0)]
		public static readonly <>c__55<TKey, TValue> <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<KeyValuePair<TKey, TValue>, Tuple<TKey, TValue>> <>9__55_1; //Field offset: 0x0

		private static <>c__55`2() { }

		public <>c__55`2() { }

		[NullableContext(0)]
		internal Tuple<TKey, TValue> <BuildMapCreator>b__55_1(KeyValuePair<TKey, TValue> kv) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 2})]
		public MethodCall<object, object> call; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 2, 1})]
		public MethodCall<object, object> invoke; //Field offset: 0x18

		public <>c__DisplayClass52_0() { }

		internal object <CreateFSharpFuncCall>b__0(object target, object[] args) { }

	}

	private static readonly object Lock; //Field offset: 0x0
	public const string FSharpSetTypeName = null; //Field offset: 0x0
	public const string FSharpListTypeName = null; //Field offset: 0x0
	public const string FSharpMapTypeName = null; //Field offset: 0x0
	[Nullable(2)]
	private static FSharpUtils _instance; //Field offset: 0x8
	private MethodInfo _ofSeq; //Field offset: 0x10
	private Type _mapType; //Field offset: 0x18
	[CompilerGenerated]
	private Assembly <FSharpCoreAssembly>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private MethodCall<object, object> <IsUnion>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private MethodCall<object, object> <GetUnionCases>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private MethodCall<object, object> <PreComputeUnionTagReader>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private MethodCall<object, object> <PreComputeUnionReader>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	private MethodCall<object, object> <PreComputeUnionConstructor>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private Func<object, object> <GetUnionCaseInfoDeclaringType>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private Func<object, object> <GetUnionCaseInfoName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private Func<object, object> <GetUnionCaseInfoTag>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	private MethodCall<object, object> <GetUnionCaseInfoFields>k__BackingField; //Field offset: 0x68

	public Assembly FSharpCoreAssembly
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoDeclaringType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 1, 2})]
	public MethodCall<object, object> GetUnionCaseInfoFields
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoName
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Func<object, object> GetUnionCaseInfoTag
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	public MethodCall<object, object> GetUnionCases
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public static FSharpUtils Instance
	{
		 get { } //Length: 88
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	public MethodCall<object, object> IsUnion
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	public MethodCall<object, object> PreComputeUnionConstructor
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	public MethodCall<object, object> PreComputeUnionReader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1})]
	public MethodCall<object, object> PreComputeUnionTagReader
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static FSharpUtils() { }

	private FSharpUtils(Assembly fsharpCoreAssembly) { }

	[NullableContext(2)]
	public ObjectConstructor<object> BuildMapCreator() { }

	private static MethodCall<object, object> CreateFSharpFuncCall(Type type, string methodName) { }

	public ObjectConstructor<object> CreateMap(Type keyType, Type valueType) { }

	public ObjectConstructor<object> CreateSeq(Type t) { }

	public static void EnsureInitialized(Assembly fsharpCoreAssembly) { }

	[CompilerGenerated]
	public Assembly get_FSharpCoreAssembly() { }

	[CompilerGenerated]
	public Func<object, object> get_GetUnionCaseInfoDeclaringType() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_GetUnionCaseInfoFields() { }

	[CompilerGenerated]
	public Func<object, object> get_GetUnionCaseInfoName() { }

	[CompilerGenerated]
	public Func<object, object> get_GetUnionCaseInfoTag() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_GetUnionCases() { }

	public static FSharpUtils get_Instance() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_IsUnion() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_PreComputeUnionConstructor() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_PreComputeUnionReader() { }

	[CompilerGenerated]
	public MethodCall<object, object> get_PreComputeUnionTagReader() { }

	private static MethodInfo GetMethodWithNonPublicFallback(Type type, string methodName, BindingFlags bindingFlags) { }

	[CompilerGenerated]
	private void set_FSharpCoreAssembly(Assembly value) { }

	[CompilerGenerated]
	private void set_GetUnionCaseInfoDeclaringType(Func<object, object> value) { }

	[CompilerGenerated]
	private void set_GetUnionCaseInfoFields(MethodCall<object, object> value) { }

	[CompilerGenerated]
	private void set_GetUnionCaseInfoName(Func<object, object> value) { }

	[CompilerGenerated]
	private void set_GetUnionCaseInfoTag(Func<object, object> value) { }

	[CompilerGenerated]
	private void set_GetUnionCases(MethodCall<object, object> value) { }

	[CompilerGenerated]
	private void set_IsUnion(MethodCall<object, object> value) { }

	[CompilerGenerated]
	private void set_PreComputeUnionConstructor(MethodCall<object, object> value) { }

	[CompilerGenerated]
	private void set_PreComputeUnionReader(MethodCall<object, object> value) { }

	[CompilerGenerated]
	private void set_PreComputeUnionTagReader(MethodCall<object, object> value) { }

}

