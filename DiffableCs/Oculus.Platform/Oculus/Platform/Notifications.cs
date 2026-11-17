namespace Oculus.Platform;

public static class Notifications
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<ulong, string> <>9__3_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetEntriesByIds>b__3_0(ulong id) { }

	}


	public static Request DeviceNotification(DeviceNotificationConfig deviceNotificationConfig) { }

	public static Request TriggerNotification(ulong request_id, ulong[] userIDs) { }

}

