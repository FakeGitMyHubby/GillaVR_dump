namespace Newtonsoft.Json.Serialization;

internal abstract class JsonSerializerInternalBase
{
	private sealed class <>c__DisplayClass58_0
	{
		public MethodInfo callbackMethodInfo; //Field offset: 0x10

		public <>c__DisplayClass58_0() { }

		internal void <CreateSerializationErrorCallback>b__0(object o, StreamingContext context, ErrorContext econtext) { }

	}

	private ErrorContext _currentErrorContext; //Field offset: 0x10
	private BidirectionalDictionary<string, object> _mappings; //Field offset: 0x18
	internal readonly JsonSerializer Serializer; //Field offset: 0x20
	internal readonly ITraceWriter TraceWriter; //Field offset: 0x28
	protected JsonSerializerProxy InternalSerializer; //Field offset: 0x30

	internal BidirectionalDictionary<string, object> DefaultReferenceMappings
	{
		 get { } //Length: 272
	}

	protected JsonSerializerInternalBase(JsonSerializer serializer) { }

	protected void ClearErrorContext() { }

	internal BidirectionalDictionary<string, object> get_DefaultReferenceMappings() { }

	private ErrorContext GetErrorContext(object currentObject, object member, string path, Exception error) { }

	protected bool IsErrorHandled(object currentObject, JsonContract contract, object keyValue, IJsonLineInfo lineInfo, string path, Exception ex) { }

	protected NullValueHandling ResolvedNullValueHandling(JsonObjectContract containerContract, JsonProperty property) { }

}

