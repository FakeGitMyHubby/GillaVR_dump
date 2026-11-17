namespace Oculus.Platform;

public static class ClientExtensionUtils
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<ulong, string> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <TriggerNotification>b__0_0(ulong id) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string methodName; //Field offset: 0x10
		public Exception exception; //Field offset: 0x18
		public bool completed; //Field offset: 0x20

		public <>c__DisplayClass1_0() { }

		internal void <ExecuteAndWait>b__0(Message msg) { }

	}

	public const float DefaultTimeoutSeconds = null; //Field offset: 0x0

	public static void ExecuteAndWait(Request request, string methodName) { }

	public static T ExecuteAndWait(Request<T> request, string methodName) { }

}

