namespace Newtonsoft.Json.Linq;

public class JObject : JContainer, T, KeyValue<TKey, TValue>, T, KeyValue<TKey, TValue>, T, KeyValue<TKey, TValue>, T
{
	private struct <<WriteToAsync>g__AwaitProperties|0_0>d : KeyValue<TKey, TValue>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JObject <>4__this; //Field offset: 0x28
		public int i; //Field offset: 0x30
		public JsonWriter Writer; //Field offset: 0x38
		public CancellationToken CancellationToken; //Field offset: 0x40
		public JsonConverter[] Converters; //Field offset: 0x48
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JProperty, string> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetDynamicMemberNames>b__2_0(JProperty p) { }

	}

	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<JProperty, JToken> <>9__31_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal JToken <PropertyValues>b__31_0(JProperty p) { }

	}

	private sealed class <GetEnumerator>d__64 : T, KeyValue<TKey, TValue>, T
	{
		private int <>1__state; //Field offset: 0x10
		private KeyValuePair<string, JToken> <>2__current; //Field offset: 0x18
		public JObject <>4__this; //Field offset: 0x28
		private IEnumerator<JToken> <>7__wrap1; //Field offset: 0x30

		private KeyValuePair<string, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.Current
		{
			 get { } //Length: 12
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 92
		}

		public <GetEnumerator>d__64(int <>1__state) { }

		private void <>m__Finally1() { }

		private bool MoveNext() { }

		private KeyValuePair<string, JToken> System.Collections.Generic.IEnumerator<System.Collections.Generic.KeyValuePair<System.String,Newtonsoft.Json.Linq.JToken>>.get_Current() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private class JObjectDynamicProxy
	{
		private struct <ReadTokenFromAsync>d__0 : KeyValuePair<__Canon, PerScenarioData>
		{
			public int <>1__state; //Field offset: 0x0
			public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
			public JsonReader reader; //Field offset: 0x20
			public CancellationToken cancellationToken; //Field offset: 0x28
			public JContainer <>4__this; //Field offset: 0x30
			public JsonLoadSettings options; //Field offset: 0x38
			private int <startDepth>5__2; //Field offset: 0x40
			private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x48
			private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x58

			private void MoveNext() { }

			private void SetStateMachine(IAsyncStateMachine stateMachine) { }

		}


		public JObjectDynamicProxy() { }

		public override IEnumerable<string> GetDynamicMemberNames(JObject instance) { }

		public override bool TryGetMember(JObject instance, GetMemberBinder binder, out object result) { }

		public override bool TrySetMember(JObject instance, SetMemberBinder binder, object value) { }

	}

	private readonly JPropertyKeyedCollection _properties; //Field offset: 0x58
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x60
	private PropertyChangingEventHandler PropertyChanging; //Field offset: 0x68

	public event PropertyChangedEventHandler PropertyChanged
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	public event PropertyChangingEventHandler PropertyChanging
	{
		 add { } //Length: 156
		 remove { } //Length: 156
	}

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 8
	}

	public override JToken Item
	{
		 get { } //Length: 260
		 set { } //Length: 268
	}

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

	private Task <WriteToAsync>g__AwaitProperties|0_0(Task task, int i, JsonWriter Writer, CancellationToken CancellationToken, JsonConverter[] Converters) { }

	public void Add(string propertyName, JToken value) { }

	public void add_PropertyChanged(PropertyChangedEventHandler value) { }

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

	public IEnumerator<KeyValuePair<string, JToken>> GetEnumerator() { }

	protected override DynamicMetaObject GetMetaObject(Expression parameter) { }

	public JToken GetValue(string propertyName) { }

	public JToken GetValue(string propertyName, StringComparison comparison) { }

	internal override int IndexOfItem(JToken item) { }

	internal override bool InsertItem(int index, JToken item, bool skipParentCheck, bool copyAnnotations) { }

	internal void InternalPropertyChanged(JProperty childProperty) { }

	internal void InternalPropertyChanging(JProperty childProperty) { }

	private static bool IsNull(JToken token) { }

	public static JObject Load(JsonReader reader, JsonLoadSettings settings) { }

	public static JObject Load(JsonReader reader) { }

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

	public void remove_PropertyChanged(PropertyChangedEventHandler value) { }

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

	private string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

	private string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

	private TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

	private EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

	private PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

	private object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

	private EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

	private PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

	private object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	public bool TryGetValue(string propertyName, out JToken value) { }

	public bool TryGetValue(string propertyName, StringComparison comparison, out JToken value) { }

	internal override void ValidateToken(JToken o, JToken existing) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

