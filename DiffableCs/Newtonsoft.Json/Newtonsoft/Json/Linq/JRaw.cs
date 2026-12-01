namespace Newtonsoft.Json.Linq;

public class JRaw : JValue
{
	private struct <WriteToAsync>d__1 : KeyValue<EntityId, bool>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public Task task; //Field offset: 0x20
		public JProperty <>4__this; //Field offset: 0x28
		public JsonWriter writer; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		public JsonConverter[] converters; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public JRaw(JRaw other) { }

	internal JRaw(JRaw other, JsonCloneSettings settings) { }

	public JRaw(object rawJson) { }

	internal override JToken CloneToken(JsonCloneSettings settings) { }

	public static JRaw Create(JsonReader reader) { }

	public static Task<JRaw> CreateAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

}

