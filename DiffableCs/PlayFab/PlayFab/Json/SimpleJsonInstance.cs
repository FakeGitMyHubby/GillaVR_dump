namespace PlayFab.Json;

public class SimpleJsonInstance : Action<GetItemReviewSummaryResponse>, T
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlayFabSharedSettings <.cctor>b__0_0() { }

	}

	public static PlayFabSimpleJsonCuztomization ApiSerializerStrategy; //Field offset: 0x0

	private static SimpleJsonInstance() { }

	public SimpleJsonInstance() { }

	public T DeserializeObject(string json) { }

	public T DeserializeObject(string json, object jsonSerializerStrategy) { }

	public object DeserializeObject(string json) { }

	public string SerializeObject(object json) { }

	public string SerializeObject(object json, object jsonSerializerStrategy) { }

}

