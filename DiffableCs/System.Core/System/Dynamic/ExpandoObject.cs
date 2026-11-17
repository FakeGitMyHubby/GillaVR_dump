namespace System.Dynamic;

public sealed class ExpandoObject : T, IComparable<T>, T, IComparable<T>, T, IComparable<TValue>
{
	[CompilerGenerated]
	private sealed class <GetDynamicMemberNames>d__6 : T, IComparable<T>, T, IComparable<T>, T
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public MetaExpando <>4__this; //Field offset: 0x28
		private ExpandoData <expandoData>5__2; //Field offset: 0x30
		private ExpandoClass <klass>5__3; //Field offset: 0x38
		private int <i>5__4; //Field offset: 0x40

		private string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 8
		}

		[DebuggerHidden]
		public <GetDynamicMemberNames>d__6(int <>1__state) { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[DefaultMember("Item")]
	private class ExpandoData
	{
		internal static ExpandoData Empty; //Field offset: 0x0
		internal readonly ExpandoClass Class; //Field offset: 0x10
		private readonly object[] _dataArray; //Field offset: 0x18
		private int _version; //Field offset: 0x20

		internal object Item
		{
			 get { } //Length: 48
			 set { } //Length: 116
		}

		internal int Length
		{
			 get { } //Length: 24
		}

		internal int Version
		{
			 get { } //Length: 8
		}

		private static ExpandoData() { }

		private ExpandoData() { }

		internal ExpandoData(ExpandoClass klass, object[] data, int version) { }

		internal object get_Item(int index) { }

		internal int get_Length() { }

		internal int get_Version() { }

		private static int GetAlignedSize(int len) { }

		internal void set_Item(int index, object value) { }

		internal ExpandoData UpdateClass(ExpandoClass newClass) { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(KeyCollectionDebugView))]
	private class KeyCollection : IComparable<T>, T, IComparable<T>
	{
		private sealed class BindingRestrictionsProxy
		{

		}

		private readonly ExpandoObject _expando; //Field offset: 0x10
		private readonly int _expandoVersion; //Field offset: 0x18
		private readonly int _expandoCount; //Field offset: 0x1C
		private readonly ExpandoData _expandoData; //Field offset: 0x20

		public int Count
		{
			 get { } //Length: 24
		}

		public bool IsReadOnly
		{
			 get { } //Length: 8
		}

		internal KeyCollection(ExpandoObject expando) { }

		public void Add(string item) { }

		private void CheckVersion() { }

		public void Clear() { }

		public bool Contains(string item) { }

		public void CopyTo(string[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
		public IEnumerator<string> GetEnumerator() { }

		public bool Remove(string item) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class KeyCollectionDebugView
	{

	}

	private class MetaExpando : DynamicMetaObject
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public InvokeMemberBinder binder; //Field offset: 0x10
			public DynamicMetaObject[] args; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal DynamicMetaObject <BindInvokeMember>b__0(DynamicMetaObject value) { }

		}

		[CompilerGenerated]
		private sealed class <GetEnumerator>d__15 : T, IComparable<T>, T
		{
			private int <>1__state; //Field offset: 0x10
			private object <>2__current; //Field offset: 0x18
			public ValueCollection <>4__this; //Field offset: 0x20
			private ExpandoData <data>5__2; //Field offset: 0x28
			private int <i>5__3; //Field offset: 0x30

			private object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			[DebuggerHidden]
			public <GetEnumerator>d__15(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}


		public ExpandoObject Value
		{
			 get { } //Length: 100
		}

		public MetaExpando(Expression expression, ExpandoObject value) { }

		private DynamicMetaObject AddDynamicTestAndDefer(DynamicMetaObjectBinder binder, ExpandoClass klass, ExpandoClass originalClass, DynamicMetaObject succeeds) { }

		public override DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder) { }

		public override DynamicMetaObject BindGetMember(GetMemberBinder binder) { }

		private DynamicMetaObject BindGetOrInvokeMember(DynamicMetaObjectBinder binder, string name, bool ignoreCase, DynamicMetaObject fallback, Func<DynamicMetaObject, DynamicMetaObject> fallbackInvoke) { }

		public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args) { }

		public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value) { }

		public ExpandoObject get_Value() { }

		private ExpandoClass GetClassEnsureIndex(string name, bool caseInsensitive, ExpandoObject obj, out ExpandoClass klass, out int index) { }

		[IteratorStateMachine(typeof(<GetDynamicMemberNames>d__6))]
		public override IEnumerable<string> GetDynamicMemberNames() { }

		private Expression GetLimitedSelf() { }

		private BindingRestrictions GetRestrictions() { }

	}

	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(ValueCollectionDebugView))]
	private class ValueCollection : IComparable<T>, T, IComparable<T>
	{
		[CompilerGenerated]
		private sealed class <GetEnumerator>d__15 : T, IComparable<T>, T
		{
			private int <>1__state; //Field offset: 0x10
			private string <>2__current; //Field offset: 0x18
			public KeyCollection <>4__this; //Field offset: 0x20
			private int <i>5__2; //Field offset: 0x28
			private int <n>5__3; //Field offset: 0x2C

			private string System.Collections.Generic.IEnumerator<System.String>.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			private object System.Collections.IEnumerator.Current
			{
				[DebuggerHidden]
				 get { } //Length: 8
			}

			[DebuggerHidden]
			public <GetEnumerator>d__15(int <>1__state) { }

			private bool MoveNext() { }

			[DebuggerHidden]
			private string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

			[DebuggerHidden]
			private object System.Collections.IEnumerator.get_Current() { }

			[DebuggerHidden]
			private void System.Collections.IEnumerator.Reset() { }

			[DebuggerHidden]
			private void System.IDisposable.Dispose() { }

		}

		private readonly ExpandoObject _expando; //Field offset: 0x10
		private readonly int _expandoVersion; //Field offset: 0x18
		private readonly int _expandoCount; //Field offset: 0x1C
		private readonly ExpandoData _expandoData; //Field offset: 0x20

		public int Count
		{
			 get { } //Length: 24
		}

		public bool IsReadOnly
		{
			 get { } //Length: 8
		}

		internal ValueCollection(ExpandoObject expando) { }

		public void Add(object item) { }

		private void CheckVersion() { }

		public void Clear() { }

		public bool Contains(object item) { }

		public void CopyTo(object[] array, int arrayIndex) { }

		public int get_Count() { }

		public bool get_IsReadOnly() { }

		[IteratorStateMachine(typeof(<GetEnumerator>d__15))]
		public IEnumerator<object> GetEnumerator() { }

		public bool Remove(object item) { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	}

	private sealed class ValueCollectionDebugView
	{

	}

	private static readonly MethodInfo s_expandoTryGetValue; //Field offset: 0x0
	private static readonly MethodInfo s_expandoTrySetValue; //Field offset: 0x8
	private static readonly MethodInfo s_expandoTryDeleteValue; //Field offset: 0x10
	private static readonly MethodInfo s_expandoPromoteClass; //Field offset: 0x18
	private static readonly MethodInfo s_expandoCheckVersion; //Field offset: 0x20
	internal static readonly object Uninitialized; //Field offset: 0x28
	internal readonly object LockObject; //Field offset: 0x10
	private ExpandoData _data; //Field offset: 0x18
	private int _count; //Field offset: 0x20
	private PropertyChangedEventHandler _propertyChanged; //Field offset: 0x28

	private event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		 add { } //Length: 144
		 remove { } //Length: 144
	}

	internal ExpandoClass Class
	{
		 get { } //Length: 24
	}

	private int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Count
	{
		 get { } //Length: 8
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private object System.Collections.Generic.IDictionary<System.String,System.Object>.Item
	{
		 get { } //Length: 100
		 set { } //Length: 124
	}

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Object>.Keys
	{
		 get { } //Length: 88
	}

	private ICollection<object> System.Collections.Generic.IDictionary<System.String,System.Object>.Values
	{
		 get { } //Length: 92
	}

	private static ExpandoObject() { }

	public ExpandoObject() { }

	private bool ExpandoContainsKey(string key) { }

	internal ExpandoClass get_Class() { }

	[IteratorStateMachine(typeof(<GetExpandoEnumerator>d__51))]
	private IEnumerator<KeyValuePair<string, object>> GetExpandoEnumerator(ExpandoData data, int version) { }

	internal bool IsDeletedMember(int index) { }

	internal void PromoteClass(object oldClass, object newClass) { }

	private ExpandoData PromoteClassCore(ExpandoClass oldClass, ExpandoClass newClass) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Add(KeyValuePair<string, object> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Contains(KeyValuePair<string, object> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex) { }

	private int System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_Count() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.Remove(KeyValuePair<string, object> item) { }

	private void System.Collections.Generic.IDictionary<System.String,System.Object>.Add(string key, object value) { }

	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.ContainsKey(string key) { }

	private object System.Collections.Generic.IDictionary<System.String,System.Object>.get_Item(string key) { }

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Keys() { }

	private ICollection<object> System.Collections.Generic.IDictionary<System.String,System.Object>.get_Values() { }

	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.Remove(string key) { }

	private void System.Collections.Generic.IDictionary<System.String,System.Object>.set_Item(string key, object value) { }

	private bool System.Collections.Generic.IDictionary<System.String,System.Object>.TryGetValue(string key, out object value) { }

	private IEnumerator<KeyValuePair<string, object>> System.Collections.Generic.IEnumerable<System.Collections.Generic.KeyValuePair<System.String,System.Object>>.GetEnumerator() { }

	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	private void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

	private DynamicMetaObject System.Dynamic.IDynamicMetaObjectProvider.GetMetaObject(Expression parameter) { }

	private void TryAddMember(string key, object value) { }

	internal bool TryDeleteValue(object indexClass, int index, string name, bool ignoreCase, object deleteValue) { }

	internal bool TryGetValue(object indexClass, int index, string name, bool ignoreCase, out object value) { }

	private bool TryGetValueForKey(string key, out object value) { }

	internal void TrySetValue(object indexClass, int index, object value, string name, bool ignoreCase, bool add) { }

}

