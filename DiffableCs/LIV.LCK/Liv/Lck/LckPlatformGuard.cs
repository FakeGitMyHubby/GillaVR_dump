namespace Liv.Lck;

public static class LckPlatformGuard
{

	public static bool IsLckSupportedOnCurrentPlatform
	{
		 get { } //Length: 92
	}

	public static void EnsureDisabledLckServiceRegistered() { }

	public static bool get_IsLckSupportedOnCurrentPlatform() { }

	[RuntimeInitializeOnLoadMethod(1)]
	private static void RegisterDisabledServiceBeforeSceneLoad() { }

}

