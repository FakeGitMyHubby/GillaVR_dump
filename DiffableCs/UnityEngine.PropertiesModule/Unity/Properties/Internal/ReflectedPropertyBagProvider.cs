namespace Unity.Properties.Internal;

internal class ReflectedPropertyBagProvider
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MethodInfo, bool> <>9__10_0; //Field offset: 0x8
		public static Func<MemberInfo, int> <>9__22_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <.ctor>b__10_0(MethodInfo x) { }

		internal int <GetPropertyMembers>b__22_0(MemberInfo x) { }

	}

	private static class <>O
	{
		public static Func<Type, bool> <0>__IsValidPropertyType; //Field offset: 0x0

	}

	internal struct TypedStore`1
	{
		public static IPropertyBag<TContainer> PropertyBag; //Field offset: 0x0

	}

	private readonly MethodInfo m_CreatePropertyMethod; //Field offset: 0x10
	private readonly MethodInfo m_CreatePropertyBagMethod; //Field offset: 0x18
	private readonly MethodInfo m_CreateIndexedCollectionPropertyBagMethod; //Field offset: 0x20
	private readonly MethodInfo m_CreateSetPropertyBagMethod; //Field offset: 0x28
	private readonly MethodInfo m_CreateKeyValueCollectionPropertyBagMethod; //Field offset: 0x30
	private readonly MethodInfo m_CreateKeyValuePairPropertyBagMethod; //Field offset: 0x38
	private readonly MethodInfo m_CreateArrayPropertyBagMethod; //Field offset: 0x40
	private readonly MethodInfo m_CreateListPropertyBagMethod; //Field offset: 0x48
	private readonly MethodInfo m_CreateHashSetPropertyBagMethod; //Field offset: 0x50
	private readonly MethodInfo m_CreateDictionaryPropertyBagMethod; //Field offset: 0x58

	public ReflectedPropertyBagProvider() { }

	private IPropertyBag<TKey[]> CreateArrayPropertyBag() { }

	private IPropertyBag<Dictionary<TElement, TElement>> CreateDictionaryPropertyBag() { }

	private IPropertyBag<HashSet<TElement>> CreateHashSetPropertyBag() { }

	private IPropertyBag<TContainer> CreateIndexedCollectionPropertyBag() { }

	private IPropertyBag<TSet> CreateKeyValueCollectionPropertyBag() { }

	private IPropertyBag<KeyValuePair<TKey, TValue>> CreateKeyValuePairPropertyBag() { }

	private IPropertyBag<List<TValue>> CreateListPropertyBag() { }

	private void CreateProperty(IMemberInfo member, ReflectedPropertyBag<TContainer> propertyBag) { }

	public IPropertyBag CreatePropertyBag(Type type) { }

	public IPropertyBag<TValue> CreatePropertyBag() { }

	private IPropertyBag<TList> CreateSetPropertyBag() { }

	private static IEnumerable<MemberInfo> GetPropertyMembers(Type type) { }

	private static bool IsValidMember(MemberInfo memberInfo) { }

	private static bool IsValidPropertyType(Type type) { }

}

