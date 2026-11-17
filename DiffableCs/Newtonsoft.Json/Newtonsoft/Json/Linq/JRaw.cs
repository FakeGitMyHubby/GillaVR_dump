namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
public class JRaw : JValue
{
	[CompilerGenerated]
	private struct <WriteToAsync>d__1 : T
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public Task task; //Field offset: 0x20
		[Nullable(0)]
		public JProperty <>4__this; //Field offset: 0x28
		[Nullable(0)]
		public JsonWriter writer; //Field offset: 0x30
		public CancellationToken cancellationToken; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public JsonConverter[] converters; //Field offset: 0x40
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x48

		private void MoveNext() { }

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}


	public JRaw(JRaw other) { }

	internal JRaw(JRaw other, JsonCloneSettings settings) { }

	[NullableContext(2)]
	public JRaw(object rawJson) { }

	internal override JToken CloneToken(JsonCloneSettings settings) { }

	public static JRaw Create(JsonReader reader) { }

	[AsyncStateMachine(typeof(<CreateAsync>d__0))]
	public static Task<JRaw> CreateAsync(JsonReader reader, CancellationToken cancellationToken = null) { }

}

