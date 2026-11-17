namespace Oculus.Platform;

internal class EventManager
{
	private static string projectName; //Field offset: 0x0
	private static string projectGUID; //Field offset: 0x8

	public EventManager() { }

	internal static void SendUnifiedEvent(bool isEssential, string productType, string eventName, Dictionary<string, object> metadata = null, string event_entrypoint = null, string event_type = null, string event_target = null, string error_msg = null) { }

	internal static string ToPascalCase(string snakeCase) { }

}

