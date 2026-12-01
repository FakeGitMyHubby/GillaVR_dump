namespace Newtonsoft.Json.Utilities;

internal static class ImmutableCollectionsUtils
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MethodInfo, bool> <>9__24_1; //Field offset: 0x8
		public static Func<MethodInfo, bool> <>9__25_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryBuildImmutableForArrayContract>b__24_1(MethodInfo m) { }

		internal bool <TryBuildImmutableForDictionaryContract>b__25_1(MethodInfo m) { }

	}

	private sealed class <>c__DisplayClass24_0
	{
		public string name; //Field offset: 0x10

		public <>c__DisplayClass24_0() { }

		internal bool <TryBuildImmutableForArrayContract>b__0(ImmutableCollectionTypeInfo d) { }

	}

	private sealed class <>c__DisplayClass55_0`2
	{
		public ObjectConstructor<object> ctorDelegate; //Field offset: 0x0

		public <>c__DisplayClass55_0`2() { }

		internal object <BuildMapCreator>b__0(object[] args) { }

	}

	internal class ImmutableCollectionTypeInfo
	{
		private string <ContractTypeName>k__BackingField; //Field offset: 0x10
		private string <CreatedTypeName>k__BackingField; //Field offset: 0x18
		private string <BuilderTypeName>k__BackingField; //Field offset: 0x20

		public string BuilderTypeName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string ContractTypeName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string CreatedTypeName
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public ImmutableCollectionTypeInfo(string contractTypeName, string createdTypeName, string builderTypeName) { }

		public string get_BuilderTypeName() { }

		public string get_ContractTypeName() { }

		public string get_CreatedTypeName() { }

		public void set_BuilderTypeName(string value) { }

		public void set_ContractTypeName(string value) { }

		public void set_CreatedTypeName(string value) { }

	}

	private const string ImmutableListGenericInterfaceTypeName = null; //Field offset: 0x0
	private const string ImmutableSortedDictionaryTypeName = null; //Field offset: 0x0
	private const string ImmutableDictionaryGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableDictionaryTypeName = null; //Field offset: 0x0
	private const string ImmutableDictionaryGenericInterfaceTypeName = null; //Field offset: 0x0
	private static readonly IList<ImmutableCollectionTypeInfo> ArrayContractImmutableCollectionDefinitions; //Field offset: 0x0
	private const string ImmutableHashSetGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableHashSetTypeName = null; //Field offset: 0x0
	private const string ImmutableSortedSetGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableSortedSetTypeName = null; //Field offset: 0x0
	private const string ImmutableSortedDictionaryGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableStackGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableQueueGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableQueueTypeName = null; //Field offset: 0x0
	private const string ImmutableListGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableListTypeName = null; //Field offset: 0x0
	private const string ImmutableArrayGenericTypeName = null; //Field offset: 0x0
	private const string ImmutableArrayTypeName = null; //Field offset: 0x0
	private const string ImmutableSetGenericInterfaceTypeName = null; //Field offset: 0x0
	private const string ImmutableStackGenericInterfaceTypeName = null; //Field offset: 0x0
	private const string ImmutableQueueGenericInterfaceTypeName = null; //Field offset: 0x0
	private const string ImmutableStackTypeName = null; //Field offset: 0x0
	private static readonly IList<ImmutableCollectionTypeInfo> DictionaryContractImmutableCollectionDefinitions; //Field offset: 0x8

	private static ImmutableCollectionsUtils() { }

	internal static bool TryBuildImmutableForArrayContract(Type underlyingType, Type collectionItemType, out Type createdType, out ObjectConstructor<object> parameterizedCreator) { }

	internal static bool TryBuildImmutableForDictionaryContract(Type underlyingType, Type keyItemType, Type valueItemType, out Type createdType, out ObjectConstructor<object> parameterizedCreator) { }

}

