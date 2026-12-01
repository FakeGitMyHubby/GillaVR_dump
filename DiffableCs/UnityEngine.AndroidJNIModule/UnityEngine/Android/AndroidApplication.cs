namespace UnityEngine.Android;

public static class AndroidApplication
{
	private static SynchronizationContext m_MainThreadSynchronizationContext; //Field offset: 0x0
	private static AndroidJavaObjectUnityOwned m_Context; //Field offset: 0x8
	private static AndroidJavaObjectUnityOwned m_Activity; //Field offset: 0x10
	private static AndroidConfiguration m_CurrentConfiguration; //Field offset: 0x18
	private static AndroidWindowInsets m_CurrentWindowInsets; //Field offset: 0x20
	private static Action<AndroidConfiguration> onConfigurationChanged; //Field offset: 0x28
	private static Action<AndroidWindowInsets> onWindowInsetsChanged; //Field offset: 0x30
	private static Action<bool> onMultiWindowModeChanged; //Field offset: 0x38

	public static AndroidJavaObject currentActivity
	{
		 get { } //Length: 188
	}

	private static nint CurrentActivityRaw
	{
		 get { } //Length: 40
	}

	public static AndroidJavaObject currentContext
	{
		 get { } //Length: 188
	}

	private static nint CurrentContextRaw
	{
		 get { } //Length: 40
	}

	internal static nint UnityPlayerRaw
	{
		 get { } //Length: 40
	}

	private static void AcquireMainThreadSynchronizationContext() { }

	private static void DispatchConfigurationChanged(bool notifySubscribers) { }

	private static void DispatchOnMultiWindowModeChanged(bool newValue) { }

	private static void DispatchWindowInsetsChanged() { }

	public static AndroidJavaObject get_currentActivity() { }

	private static nint get_CurrentActivityRaw() { }

	public static AndroidJavaObject get_currentContext() { }

	private static nint get_CurrentContextRaw() { }

	internal static nint get_UnityPlayerRaw() { }

	private static AndroidConfiguration GetCurrentConfiguration() { }

	private static AndroidWindowInsets GetCurrentWindowInsets() { }

	private static void SetCurrentConfiguration(AndroidConfiguration config) { }

	private static void SetCurrentWindowInsets(AndroidWindowInsets insets) { }

}

