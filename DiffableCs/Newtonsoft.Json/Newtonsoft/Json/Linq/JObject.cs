namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
public class JObject : JContainer, Comparison<KeyValuePair<string, Seen>>, T, ConcurrentQueue<IDisposable>, T, ConcurrentQueue<LckCaptureError>, T, ConcurrentQueue<NCommand>
{
	[CompilerGenerated]
	private struct <<WriteToAsync>g__AwaitProperties|0_0>d : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task task; //Field offset: 0x20
		[Nullable(0)]
		public JObject <>4__this; //Field offset: 0x28
		public int i; //Field offset: 0x30
		[Nullable(0)]
		public JsonWriter Writer; //Field offset: 0x38
		public CancellationToken CancellationToken; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public JsonConverter[] Converters; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JProperty, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal string <GetDynamicMemberNames>b__2_0(JProperty p) { }

	}

	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<JProperty, JToken> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal JToken <PropertyValues>b__31_0(JProperty p) { }

	}

	[CompilerGenerated]
	private sealed class <GetEnumerator>d__64 : Comparison<T>, T, Comparison<DataSet<T>>
	{
		private int <>1__state; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		private KeyValuePair<string, JToken> <>2__current; //Field offset: 0x18
		[Nullable(0)]
		public JObject <>4__this; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Current
		{
			[DebuggerHidden]
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			 get { } //Length: 92
		}

		[DebuggerHidden]
		public <GetEnumerator>d__64(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		[DebuggerHidden]
		private KeyValuePair<string, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_Current() { }

		[DebuggerHidden]
		private object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private void System.IDisposable.Dispose() { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private class JObjectDynamicProxy
	{
		[CompilerGenerated]
		private struct <ReadTokenFromAsync>d__0 : T
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			[Nullable(0)]
			public JsonReader reader; //Field offset: 0x20
			public CancellationToken cancellationToken; //Field offset: 0x28
			[Nullable(0)]
			public JContainer <>4__this; //Field offset: 0x30
			[Nullable(0)]
			public JsonLoadSettings options; //Field offset: 0x38
			private int <startDepth>5__2; //Field offset: 0x40
			[Nullable(0)]
			private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x48
			private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58

			private void MoveNext() { }

			[DebuggerHidden]
			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}


		public JObjectDynamicProxy() { }

		public override IEnumerable<string> GetDynamicMemberNames(JObject instance) { }

		public override bool TryGetMember(JObject instance, GetMemberBinder binder, out object result) { }

		public override bool TrySetMember(JObject instance, SetMemberBinder binder, object value) { }

	}

	private readonly JPropertyKeyedCollection _properties; //Field offset: 0x58
	[CompilerGenerated]
	[Nullable(2)]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x60
	[CompilerGenerated]
	[Nullable(2)]
	private PropertyChangingEventHandler PropertyChanging; //Field offset: 0x68

	[Nullable(2)]
	public event PropertyChangedEventHandler PropertyChanged
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	[Nullable(2)]
	public event PropertyChangingEventHandler PropertyChanging
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 8
	}

	[Nullable(2)]
	public override JToken Item
	{
		 get { } //Length: 260
		 set { } //Length: 268
	}

	[Nullable(2)]
	public JToken Item
	{
		 get { } //Length: 128
		 set { } //Length: 120
	}

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.IsReadOnly
	{
		 get { } //Length: 8
	}

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Keys
	{
		 get { } //Length: 20
	}

	[Nullable(new IL2CPP_TYPE_U1[] {1, 2})]
	private ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.Values
	{
		 get { } //Length: 56
	}

	public override JTokenType Type
	{
		 get { } //Length: 8
	}

	public JObject() { }

	public JObject(JObject other) { }

	internal JObject(JObject other, JsonCloneSettings settings) { }

	public JObject(object[] content) { }

	public JObject(object content) { }

	[AsyncStateMachine(typeof(<<WriteToAsync>g__AwaitProperties|0_0>d))]
	[CompilerGenerated]
	private Task <WriteToAsync>g__AwaitProperties|0_0(Task task, int i, JsonWriter Writer, CancellationToken CancellationToken, JsonConverter[] Converters) { }

	public void Add(string propertyName, JToken value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void add_PropertyChanging(PropertyChangingEventHandler value) { }

	internal override JToken CloneToken(JsonCloneSettings settings) { }

	public bool ContainsKey(string propertyName) { }

	internal override bool DeepEquals(JToken node) { }

	public static JObject FromObject(object o, JsonSerializer jsonSerializer) { }

	public static JObject FromObject(object o) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public override JToken get_Item(object key) { }

	public JToken get_Item(string propertyName) { }

	public override JTokenType get_Type() { }

	internal override int GetDeepHashCode() { }

	[IteratorStateMachine(typeof(<GetEnumerator>d__64))]
	public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator() { }

	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	[NullableContext(2)]
	public JToken GetValue(string propertyName) { }

	[NullableContext(2)]
	public JToken GetValue(string propertyName, StringComparison comparison) { }

	[NullableContext(2)]
	internal override int IndexOfItem(JToken item) { }

	[NullableContext(2)]
	internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	internal void InternalPropertyChanged(JProperty childProperty) { }

	internal void InternalPropertyChanging(JProperty childProperty) { }

	private static bool IsNull(JToken token) { }

	public static JObject Load(JsonReader reader, JsonLoadSettings settings) { }

	public static JObject Load(JsonReader reader) { }

	[AsyncStateMachine(typeof(<LoadAsync>d__2))]
	public static Task<JObject> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	public static Task<JObject> LoadAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	protected virtual void OnPropertyChanged(string propertyName) { }

	protected virtual void OnPropertyChanging(string propertyName) { }

	public static JObject Parse(string json) { }

	public static JObject Parse(string json, JsonLoadSettings settings) { }

	public IEnumerable<JProperty> Properties() { }

	public JProperty Property(string name, StringComparison comparison) { }

	public JProperty Property(string name) { }

	public JEnumerable<JToken> PropertyValues() { }

	public bool Remove(string propertyName) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public void remove_PropertyChanging(PropertyChangingEventHandler value) { }

	public void set_Item(string propertyName, JToken value) { }

	public override void set_Item(object key, JToken value) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Add(KeyValuePair<string, JToken> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Clear() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Contains(KeyValuePair<string, JToken> item) { }

	private void System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.CopyTo(KeyValuePair<string, JToken>[] array, int arrayIndex) { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_IsReadOnly() { }

	private bool System.Collections.Generic.ICollection<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Remove(KeyValuePair<string, JToken> item) { }

	private ICollection<string> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Keys() { }

	private ICollection<JToken> System.Collections.Generic.IDictionary<System.String,Newtonsoft.Json.Linq.JToken>.get_Values() { }

	private AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

	[NullableContext(2)]
	private string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

	[NullableContext(2)]
	private string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

	private TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	[NullableContext(2)]
	private EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

	[NullableContext(2)]
	private PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

	private object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	[NullableContext(2)]
	private object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	public bool TryGetValue(string propertyName, out JToken value) { }

	public bool TryGetValue(string propertyName, StringComparison comparison, out JToken value) { }

	internal override void ValidateToken(JToken o, JToken existing) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

