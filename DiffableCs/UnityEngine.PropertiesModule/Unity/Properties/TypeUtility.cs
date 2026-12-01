namespace Unity.Properties;

public static class TypeUtility
{
	private static class <>O
	{
		public static Func<T> <0>__CreateValueTypeInstance; //Field offset: 0x0
		public static Func<T> <1>__CreateScriptableObjectInstance; //Field offset: 0x0
		public static Func<T> <2>__CreateClassInstance; //Field offset: 0x0

	}

	private struct Cache`1
	{
		public static ITypeConstructor<T> TypeConstructor; //Field offset: 0x0

	}

	private interface ITypeConstructor
	{

		public bool CanBeInstantiated
		{
			 get { } //Length: 0
		}

		public bool get_CanBeInstantiated() { }

		public object Instantiate() { }

	}

	private interface ITypeConstructor`1 : PlayFabRequestEvent<GetPlayFabIDsFromKongregateIDsRequest>
	{

		public TArray Instantiate() { }

		public void SetExplicitConstructor(Func<TArray> constructor) { }

	}

	private class NonConstructable : T
	{

		private bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated
		{
			 get { } //Length: 8
		}

		public NonConstructable() { }

		public object Instantiate() { }

		private bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }

	}

	private class TypeConstructor`1 : T, PlayFabRequestEvent<GetPlayerCustomPropertyRequest>
	{
		internal static class PrimitivesConverters
		{

			private static TSource DoConvert(ref bool source) { }

			private static TDestination DoConvert(ref byte source) { }

			private static TDestination DoConvert(ref char source) { }

			private static TDestination DoConvert(ref double source) { }

			private static TDestination DoConvert(ref short source) { }

			private static TDestination DoConvert(ref int source) { }

			private static TDestination DoConvert(ref long source) { }

			private static TDestination DoConvert(ref sbyte source) { }

			private static TDestination DoConvert(ref float source) { }

			private static TDestination DoConvert(ref string source) { }

			private static TDestination DoConvert(ref ushort source) { }

			private static TDestination DoConvert(ref uint source) { }

			private static TDestination DoConvert(ref ulong source) { }

			public static bool TryConvertPrimitiveOrString(ref TSource source, out TDestination destination) { }

		}

		private Func<T> m_ExplicitConstructor; //Field offset: 0x0
		private Func<T> m_ImplicitConstructor; //Field offset: 0x0
		private IConstructor<T> m_OverrideConstructor; //Field offset: 0x0

		private bool Unity.Properties.TypeUtility.ITypeConstructor.CanBeInstantiated
		{
			 get { } //Length: 312
		}

		public TypeConstructor`1() { }

		private static T CreateClassInstance() { }

		private static T CreateScriptableObjectInstance() { }

		private static T CreateValueTypeInstance() { }

		public void SetExplicitConstructor(Func<T> constructor) { }

		private void SetImplicitConstructor() { }

		private bool Unity.Properties.TypeUtility.ITypeConstructor.get_CanBeInstantiated() { }

		private object Unity.Properties.TypeUtility.ITypeConstructor.Instantiate() { }

		private T Unity.Properties.TypeUtility.ITypeConstructor<T>.Instantiate() { }

	}

	private class TypeConstructorVisitor : PlayFabRequestEvent<GetPlayerStatisticVersionsRequest>
	{
		public ITypeConstructor TypeConstructor; //Field offset: 0x10

		public TypeConstructorVisitor() { }

		public void Visit() { }

	}

	private static readonly ConcurrentDictionary<Type, ITypeConstructor> s_TypeConstructors; //Field offset: 0x0
	private static readonly MethodInfo s_CreateTypeConstructor; //Field offset: 0x8
	private static readonly ConcurrentDictionary<Type, string> s_CachedResolvedName; //Field offset: 0x10
	private static readonly ObjectPool<StringBuilder> s_Builders; //Field offset: 0x18
	private static readonly object syncedPoolObject; //Field offset: 0x20

	private static TypeUtility() { }

	public static bool CanBeInstantiated() { }

	public static bool CanBeInstantiated(Type type) { }

	private static void CheckCanBeInstantiated(ITypeConstructor<TArray> constructor) { }

	private static void CheckCanBeInstantiated(ITypeConstructor constructor, Type type) { }

	private static void CheckIsAssignableFrom(Type type, Type derivedType) { }

	private static ITypeConstructor<T> CreateTypeConstructor() { }

	private static ITypeConstructor CreateTypeConstructor(Type type) { }

	public static Type GetRootType(Type type) { }

	private static ITypeConstructor GetTypeConstructor(Type type) { }

	private static ITypeConstructor<T> GetTypeConstructor() { }

	private static string GetTypeDisplayName(Type type, IReadOnlyList<Type> args, ref int argIndex) { }

	public static string GetTypeDisplayName(Type type) { }

	public static T Instantiate() { }

	public static T Instantiate(Type derivedType) { }

	public static T InstantiateArray(int count = null) { }

	public static TArray InstantiateArray(Type derivedType, int count = null) { }

	public static void SetExplicitInstantiationMethod(Func<T> constructor) { }

	public static bool TryInstantiate(out T instance) { }

	public static bool TryInstantiate(Type derivedType, out T value) { }

	public static bool TryInstantiateArray(int count, out T instance) { }

}

