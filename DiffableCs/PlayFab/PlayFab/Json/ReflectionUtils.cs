namespace PlayFab.Json;

[GeneratedCode("reflection-utils", "1.0.0")]
internal class ReflectionUtils
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass26_0
	{
		public ConstructorInfo constructorInfo; //Field offset: 0x10

		public <>c__DisplayClass26_0() { }

		internal object <GetConstructorByReflection>b__0(object[] args) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass30_0
	{
		public MethodInfo methodInfo; //Field offset: 0x10

		public <>c__DisplayClass30_0() { }

		internal object <GetGetMethodByReflection>b__0(object source) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass31_0
	{
		public FieldInfo fieldInfo; //Field offset: 0x10

		public <>c__DisplayClass31_0() { }

		internal object <GetGetMethodByReflection>b__0(object source) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		public MethodInfo methodInfo; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		internal void <GetSetMethodByReflection>b__0(object source, object value) { }

	}

	public delegate ConstructorDelegate
	{

		public ConstructorDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(object[] args, AsyncCallback callback, object object) { }

		public virtual object EndInvoke(IAsyncResult result) { }

		public virtual object Invoke(object[] args) { }

	}

	public delegate GetDelegate
	{

		public GetDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(object source, AsyncCallback callback, object object) { }

		public virtual object EndInvoke(IAsyncResult result) { }

		public virtual object Invoke(object source) { }

	}

	public delegate SetDelegate
	{

		public SetDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(object source, object value, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(object source, object value) { }

	}

	[DefaultMember("Item")]
	public sealed class ThreadSafeDictionary`2 : T, Action<GetLatestScorecardResult>, T, Action<GetLeaderboardAroundCharacterResult>
	{
		private readonly object _lock; //Field offset: 0x0
		private readonly ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory; //Field offset: 0x0
		private Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

		public int Count
		{
			 get { } //Length: 32
		}

		public bool IsReadOnly
		{
			 get { } //Length: 52
		}

		public TValue Item
		{
			 get { } //Length: 16
			 set { } //Length: 52
		}

		public ICollection<TKey> Keys
		{
			 get { } //Length: 32
		}

		public ICollection<TValue> Values
		{
			 get { } //Length: 32
		}

		public ThreadSafeDictionary`2(ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory) { }

		public void Add(TKey key, TValue value) { }

		public void Add(KeyValuePair<TKey, TValue> item) { }

		private TValue AddValue(TKey key) { }

		public void Clear() { }

		public bool Contains(KeyValuePair<TKey, TValue> item) { }

		public bool ContainsKey(TKey key) { }

		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex) { }

		private TValue Get(TKey key) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		public TValue get_Item(TKey key) { }

		public ICollection<TKey> get_Keys() { }

		public ICollection<TValue> get_Values() { }

		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() { }

		public bool Remove(TKey key) { }

		public bool Remove(KeyValuePair<TKey, TValue> item) { }

		public void set_Item(TKey key, TValue value) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		public bool TryGetValue(TKey key, out TValue value) { }

	}

	public delegate ThreadSafeDictionaryValueFactory`2
	{

		public ThreadSafeDictionaryValueFactory`2(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(TKey key, AsyncCallback callback, object object) { }

		public virtual TValue EndInvoke(IAsyncResult result) { }

		public virtual TValue Invoke(TKey key) { }

	}

	private enum TokenType : byte
	{
		NONE = null,
		CURLY_OPEN = null,
		CURLY_CLOSE = null,
		SQUARED_OPEN = null,
		SQUARED_CLOSE = null,
		COLON = null,
		COMMA = null,
		STRING = null,
		NUMBER = null,
		TRUE = null,
		FALSE = null,
		NULL = null,
	}

	[ThreadStatic]
	private static object[] _1ObjArray; //Field offset: 0x80000000
	private static readonly object[] EmptyObjects; //Field offset: 0x0

	private static ReflectionUtils() { }

	public ReflectionUtils() { }

	public static Attribute GetAttribute(MemberInfo info, Type type) { }

	public static Attribute GetAttribute(Type objectType, Type attributeType) { }

	public static ConstructorDelegate GetConstructorByReflection(Type type, Type[] argsType) { }

	public static ConstructorDelegate GetConstructorByReflection(ConstructorInfo constructorInfo) { }

	public static ConstructorInfo GetConstructorInfo(Type type, Type[] argsType) { }

	public static IEnumerable<ConstructorInfo> GetConstructors(Type type) { }

	public static ConstructorDelegate GetContructor(Type type, Type[] argsType) { }

	public static ConstructorDelegate GetContructor(ConstructorInfo constructorInfo) { }

	public static IEnumerable<FieldInfo> GetFields(Type type) { }

	public static Type GetGenericListElementType(Type type) { }

	public static Type[] GetGenericTypeArguments(Type type) { }

	public static GetDelegate GetGetMethod(PropertyInfo propertyInfo) { }

	public static GetDelegate GetGetMethod(FieldInfo fieldInfo) { }

	public static GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo) { }

	public static GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo) { }

	public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo) { }

	public static IEnumerable<PropertyInfo> GetProperties(Type type) { }

	public static SetDelegate GetSetMethod(FieldInfo fieldInfo) { }

	public static SetDelegate GetSetMethod(PropertyInfo propertyInfo) { }

	public static SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo) { }

	public static SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo) { }

	public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo) { }

	public static Type GetTypeInfo(Type type) { }

	public static bool IsAssignableFrom(Type type1, Type type2) { }

	public static bool IsNullableType(Type type) { }

	public static bool IsTypeDictionary(Type type) { }

	public static bool IsTypeGeneric(Type type) { }

	public static bool IsTypeGenericeCollectionInterface(Type type) { }

	public static bool IsValueType(Type type) { }

	public static object ToNullableType(object obj, Type nullableType) { }

}

