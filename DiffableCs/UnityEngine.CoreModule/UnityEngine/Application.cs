namespace UnityEngine;

public class Application
{
	internal static class BindingsMarshaller
	{

		public static nint ConvertToNative(AnimationCurve animationCurve) { }

	}

	public delegate LogCallback
	{

		public LogCallback(object object, nint method) { }

		public virtual void Invoke(string condition, string stackTrace, LogType type) { }

	}

	public delegate LowMemoryCallback
	{

		public LowMemoryCallback(object object, nint method) { }

		public virtual void Invoke() { }

	}

	public delegate MemoryUsageChangedCallback
	{

		public MemoryUsageChangedCallback(object object, nint method) { }

		public virtual void Invoke(in ApplicationMemoryUsageChange usage) { }

	}

	private static LowMemoryCallback lowMemory; //Field offset: 0x0
	private static MemoryUsageChangedCallback memoryUsageChanged; //Field offset: 0x8
	private static LogCallback s_LogCallbackHandler; //Field offset: 0x10
	private static LogCallback s_LogCallbackHandlerThreaded; //Field offset: 0x18
	private static Action<bool> focusChanged; //Field offset: 0x20
	private static Action<string> deepLinkActivated; //Field offset: 0x28
	private static Func<bool> wantsToQuit; //Field offset: 0x30
	private static Action quitting; //Field offset: 0x38
	private static Action unloading; //Field offset: 0x40
	private static CancellationTokenSource s_currentCancellationTokenSource; //Field offset: 0x48
	private static readonly ProfilerMarker s_CodeReloadInPlayModeReEnterScopeMarker; //Field offset: 0x50

	public static event Action<bool> focusChanged
	{
		 add { } //Length: 244
		 remove { } //Length: 244
	}

	public static event LogCallback logMessageReceivedThreaded
	{
		 add { } //Length: 236
		 remove { } //Length: 196
	}

	public static event UnityAction onBeforeRender
	{
		 add { } //Length: 84
		 remove { } //Length: 84
	}

	public static event Action quitting
	{
		 add { } //Length: 220
		 remove { } //Length: 220
	}

	public static string buildGUID
	{
		 get { } //Length: 304
	}

	public static string companyName
	{
		 get { } //Length: 304
	}

	public static string dataPath
	{
		 get { } //Length: 304
	}

	public static CancellationToken exitCancellationToken
	{
		 get { } //Length: 100
	}

	public static string identifier
	{
		 get { } //Length: 304
	}

	public static NetworkReachability internetReachability
	{
		 get { } //Length: 40
	}

	public static bool isBatchMode
	{
		 get { } //Length: 40
	}

	public static bool isEditor
	{
		 get { } //Length: 8
	}

	public static bool isFocused
	{
		 get { } //Length: 40
	}

	public static bool isMobilePlatform
	{
		 get { } //Length: 164
	}

	public static bool isPlaying
	{
		 get { } //Length: 40
	}

	public static string persistentDataPath
	{
		 get { } //Length: 304
	}

	public static RuntimePlatform platform
	{
		 get { } //Length: 40
	}

	public static string productName
	{
		 get { } //Length: 304
	}

	public static bool runInBackground
	{
		 get { } //Length: 40
		 set { } //Length: 60
	}

	public static string streamingAssetsPath
	{
		 get { } //Length: 304
	}

	public static int targetFrameRate
	{
		 get { } //Length: 40
	}

	public static string temporaryCachePath
	{
		 get { } //Length: 304
	}

	public static string unityVersion
	{
		 get { } //Length: 304
	}

	internal static int unityVersionMaj
	{
		 get { } //Length: 40
	}

	internal static int unityVersionVer
	{
		 get { } //Length: 40
	}

	public static string version
	{
		 get { } //Length: 304
	}

	private static Application() { }

	public static void add_focusChanged(Action<bool> value) { }

	public static void add_logMessageReceivedThreaded(LogCallback value) { }

	public static void add_onBeforeRender(UnityAction value) { }

	public static void add_quitting(Action value) { }

	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }

	internal static void CallLowMemory(ApplicationMemoryUsage usage) { }

	public static string get_buildGUID() { }

	private static void get_buildGUID_Injected(out ManagedSpanWrapper ret) { }

	public static string get_companyName() { }

	private static void get_companyName_Injected(out ManagedSpanWrapper ret) { }

	public static string get_dataPath() { }

	private static void get_dataPath_Injected(out ManagedSpanWrapper ret) { }

	public static CancellationToken get_exitCancellationToken() { }

	public static string get_identifier() { }

	private static void get_identifier_Injected(out ManagedSpanWrapper ret) { }

	public static NetworkReachability get_internetReachability() { }

	public static bool get_isBatchMode() { }

	public static bool get_isEditor() { }

	public static bool get_isFocused() { }

	public static bool get_isMobilePlatform() { }

	public static bool get_isPlaying() { }

	public static string get_persistentDataPath() { }

	private static void get_persistentDataPath_Injected(out ManagedSpanWrapper ret) { }

	public static RuntimePlatform get_platform() { }

	public static string get_productName() { }

	private static void get_productName_Injected(out ManagedSpanWrapper ret) { }

	public static bool get_runInBackground() { }

	public static string get_streamingAssetsPath() { }

	private static void get_streamingAssetsPath_Injected(out ManagedSpanWrapper ret) { }

	public static int get_targetFrameRate() { }

	public static string get_temporaryCachePath() { }

	private static void get_temporaryCachePath_Injected(out ManagedSpanWrapper ret) { }

	public static string get_unityVersion() { }

	private static void get_unityVersion_Injected(out ManagedSpanWrapper ret) { }

	internal static int get_unityVersionMaj() { }

	internal static int get_unityVersionVer() { }

	public static string get_version() { }

	private static void get_version_Injected(out ManagedSpanWrapper ret) { }

	internal static bool HasLogCallback() { }

	private static void Internal_ApplicationQuit() { }

	private static void Internal_ApplicationUnload() { }

	private static bool Internal_ApplicationWantsToQuit() { }

	private static void Internal_EnterPlayModeLifecycleScope() { }

	private static void Internal_ExitPlayModeLifecycleScope() { }

	private static void Internal_InitializeExitCancellationToken() { }

	private static void Internal_RaiseExitCancellationToken() { }

	internal static void InvokeDeepLinkActivated(string url) { }

	internal static void InvokeFocusChanged(bool focus) { }

	internal static void InvokeOnBeforeRender() { }

	public static void OpenURL(string url) { }

	private static void OpenURL_Injected(ref ManagedSpanWrapper url) { }

	public static void Quit() { }

	public static void Quit(int exitCode) { }

	public static void remove_focusChanged(Action<bool> value) { }

	public static void remove_logMessageReceivedThreaded(LogCallback value) { }

	public static void remove_onBeforeRender(UnityAction value) { }

	public static void remove_quitting(Action value) { }

	public static void set_runInBackground(bool value) { }

	private static void SetLogCallbackDefined(bool defined) { }

	public static void SetStackTraceLogType(LogType logType, StackTraceLogType stackTraceType) { }

	internal static void UnityEngine_Application_Internal_EnterPlayModeLifecycleScope_RegisterLifecycleMethod() { }

}

