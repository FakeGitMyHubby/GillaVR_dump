namespace UnityEngine.Android;

[NativeHeader("Modules/AndroidJNI/Public/AndroidApplication.bindings.h")]
[StaticAccessor("AndroidApplication", 2)]
public static class AndroidApplication
{
	private static SynchronizationContext m_MainThreadSynchronizationContext; //Field offset: 0x0
	private static AndroidJavaObjectUnityOwned m_Context; //Field offset: 0x8
	private static AndroidJavaObjectUnityOwned m_Activity; //Field offset: 0x10
	private static AndroidConfiguration m_CurrentConfiguration; //Field offset: 0x18
	private static AndroidWindowInsets m_CurrentWindowInsets; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<AndroidConfiguration> onConfigurationChanged; //Field offset: 0x28
	[CompilerGenerated]
	private static Action<AndroidWindowInsets> onWindowInsetsChanged; //Field offset: 0x30
	[CompilerGenerated]
	private static Action<bool> onMultiWindowModeChanged; //Field offset: 0x38

	public static AndroidJavaObject currentActivity
	{
		 get { } //Length: 188
	}

	private static nint CurrentActivityRaw
	{
		[NativeMethod(IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static AndroidJavaObject currentContext
	{
		 get { } //Length: 188
	}

	private static nint CurrentContextRaw
	{
		[NativeMethod(IsThreadSafe = True)]
		 get { } //Length: 40
	}

	internal static nint UnityPlayerRaw
	{
		[NativeMethod(IsThreadSafe = True)]
		 get { } //Length: 40
	}

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void AcquireMainThreadSynchronizationContext() { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void DispatchConfigurationChanged(bool notifySubscribers) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void DispatchOnMultiWindowModeChanged(bool newValue) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void DispatchWindowInsetsChanged() { }

	public static AndroidJavaObject get_currentActivity() { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint get_CurrentActivityRaw() { }

	public static AndroidJavaObject get_currentContext() { }

	[NativeMethod(IsThreadSafe = True)]
	private static nint get_CurrentContextRaw() { }

	[NativeMethod(IsThreadSafe = True)]
	internal static nint get_UnityPlayerRaw() { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static AndroidConfiguration GetCurrentConfiguration() { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static AndroidWindowInsets GetCurrentWindowInsets() { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void SetCurrentConfiguration(AndroidConfiguration config) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private static void SetCurrentWindowInsets(AndroidWindowInsets insets) { }

}

