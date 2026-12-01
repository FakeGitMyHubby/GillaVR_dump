namespace Newtonsoft.Json.Linq;

public class JArray : JContainer, KeyValuePair<__Canon, float>, T, KeyValuePair<__Canon, TextureId>, T
{
	private struct <LoadAsync>d__2 : KeyValuePair<__Canon, SimulationBehaviourMeta>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder<JArray> <>t__builder; //Field offset: 0x8
		public JsonReader reader; //Field offset: 0x20
		public CancellationToken cancellationToken; //Field offset: 0x28
		public JsonLoadSettings settings; //Field offset: 0x30
		private JArray <a>5__2; //Field offset: 0x38
		private ConfiguredTaskAwaiter<bool> <>u__1; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__2; //Field offset: 0x50

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private sealed class <Values>d__11`2 : T, KeyValuePair<__Canon, NetworkPropertyMeta>, T, KeyValuePair<__Canon, NetworkStructMeta>, T
	{
		private int <>1__state; //Field offset: 0x0
		private U <>2__current; //Field offset: 0x0
		private int <>l__initialThreadId; //Field offset: 0x0
		private IEnumerable<T> source; //Field offset: 0x0
		public IEnumerable<T> <>3__source; //Field offset: 0x0
		private object key; //Field offset: 0x0
		public object <>3__key; //Field offset: 0x0
		private IEnumerator<T> <>7__wrap1; //Field offset: 0x0
		private IEnumerator<JToken> <>7__wrap2; //Field offset: 0x0

		private U System.Collections.Generic.IEnumerator<U>.Current
		{
			 get { } //Length: 8
		}

		private object System.Collections.IEnumerator.Current
		{
			 get { } //Length: 8
		}

		public <Values>d__11`2(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private bool MoveNext() { }

		private IEnumerator<U> System.Collections.Generic.IEnumerable<U>.GetEnumerator() { }

		private U System.Collections.Generic.IEnumerator<U>.get_Current() { }

		private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		private object System.Collections.IEnumerator.get_Current() { }

		private void System.Collections.IEnumerator.Reset() { }

		private void System.IDisposable.Dispose() { }

	}

	private readonly List<JToken> _values; //Field offset: 0x58

	protected override IList<JToken> ChildrenTokens
	{
		 get { } //Length: 8
	}

	public bool IsReadOnly
	{
		 get { } //Length: 8
	}

	public override JToken Item
	{
		 get { } //Length: 272
		 set { } //Length: 280
	}

	public JToken Item
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public override JTokenType Type
	{
		 get { } //Length: 8
	}

	public JArray(object[] content) { }

	public JArray() { }

	public JArray(JArray other) { }

	internal JArray(JArray other, JsonCloneSettings settings) { }

	public JArray(object content) { }

	public void Add(JToken item) { }

	public void Clear() { }

	internal override JToken CloneToken(JsonCloneSettings settings = null) { }

	public bool Contains(JToken item) { }

	public void CopyTo(JToken[] array, int arrayIndex) { }

	internal override bool DeepEquals(JToken node) { }

	public static JArray FromObject(object o, JsonSerializer jsonSerializer) { }

	public static JArray FromObject(object o) { }

	protected override IList<JToken> get_ChildrenTokens() { }

	public bool get_IsReadOnly() { }

	public JToken get_Item(int index) { }

	public override JToken get_Item(object key) { }

	public override JTokenType get_Type() { }

	internal override int GetDeepHashCode() { }

	public IEnumerator<JToken> GetEnumerator() { }

	public int IndexOf(JToken item) { }

	internal override int IndexOfItem(JToken item) { }

	public void Insert(int index, JToken item) { }

	public static JArray Load(JsonReader reader) { }

	public static JArray Load(JsonReader reader, JsonLoadSettings settings) { }

	public static Task<JArray> LoadAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

	public static Task<JArray> LoadAsync(JsonReader reader, JsonLoadSettings settings, CancellationToken cancellationToken = null) { }

	internal override void MergeItem(object content, JsonMergeSettings settings) { }

	public static JArray Parse(string json, JsonLoadSettings settings) { }

	public static JArray Parse(string json) { }

	public bool Remove(JToken item) { }

	public void RemoveAt(int index) { }

	public void set_Item(int index, JToken value) { }

	public override void set_Item(object key, JToken value) { }

	public override void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

	public override Task WriteToAsync(JsonWriter writer, CancellationToken cancellationToken, JsonConverter[] converters) { }

}

