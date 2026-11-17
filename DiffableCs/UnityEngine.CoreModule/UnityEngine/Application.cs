namespace UnityEngine;

[NativeHeader("Runtime/Export/Application/Application.bindings.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Network/NetworkUtility.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Misc/BuildSettings.h")]
[NativeHeader("Runtime/Input/TargetFrameRate.h")]
[NativeHeader("Runtime/PreloadManager/LoadSceneOperation.h")]
[NativeHeader("Runtime/PreloadManager/PreloadManager.h")]
[NativeHeader("Runtime/Utilities/Argv.h")]
[NativeHeader("Runtime/Application/AdsIdHandler.h")]
[NativeHeader("Runtime/File/ApplicationSpecificPersistentDataPath.h")]
[NativeHeader("Runtime/Application/ApplicationInfo.h")]
[NativeHeader("Runtime/Misc/PlayerSettings.h")]
[NativeHeader("Runtime/BaseClasses/IsPlaying.h")]
[NativeHeader("NativeKernel/Logging/LogSystem.h")]
[NativeHeader("Runtime/Misc/Player.h")]
[NativeHeader("Runtime/Input/InputManager.h")]
[NativeHeader("Runtime/Utilities/URLUtility.h")]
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

	[CompilerGenerated]
	private static LowMemoryCallback lowMemory; //Field offset: 0x0
	[CompilerGenerated]
	private static MemoryUsageChangedCallback memoryUsageChanged; //Field offset: 0x8
	private static LogCallback s_LogCallbackHandler; //Field offset: 0x10
	private static LogCallback s_LogCallbackHandlerThreaded; //Field offset: 0x18
	[CompilerGenerated]
	private static Action<bool> focusChanged; //Field offset: 0x20
	[CompilerGenerated]
	private static Action<string> deepLinkActivated; //Field offset: 0x28
	[CompilerGenerated]
	private static Func<bool> wantsToQuit; //Field offset: 0x30
	[CompilerGenerated]
	private static Action quitting; //Field offset: 0x38
	[CompilerGenerated]
	private static Action unloading; //Field offset: 0x40
	private static CancellationTokenSource s_currentCancellationTokenSource; //Field offset: 0x48
	private static readonly ProfilerMarker s_CodeReloadInPlayModeReEnterScopeMarker; //Field offset: 0x50

	public static event Action<bool> focusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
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
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	public static string buildGUID
	{
		[FreeFunction("Application_Bindings::GetBuildGUID")]
		 get { } //Length: 304
	}

	public static string companyName
	{
		[FreeFunction("GetPlayerSettings().GetCompanyName")]
		 get { } //Length: 304
	}

	public static string dataPath
	{
		[FreeFunction("GetAppDataPath", IsThreadSafe = True)]
		 get { } //Length: 304
	}

	public static CancellationToken exitCancellationToken
	{
		 get { } //Length: 100
	}

	public static string identifier
	{
		[FreeFunction("GetApplicationInfo().GetApplicationIdentifier")]
		 get { } //Length: 304
	}

	public static NetworkReachability internetReachability
	{
		[FreeFunction("GetInternetReachability")]
		 get { } //Length: 40
	}

	public static bool isBatchMode
	{
		[FreeFunction("::IsBatchmode")]
		 get { } //Length: 40
	}

	public static bool isEditor
	{
		 get { } //Length: 8
	}

	public static bool isFocused
	{
		[FreeFunction("IsPlayerFocused")]
		 get { } //Length: 40
	}

	public static bool isMobilePlatform
	{
		 get { } //Length: 164
	}

	public static bool isPlaying
	{
		[FreeFunction("IsWorldPlaying")]
		 get { } //Length: 40
	}

	public static string persistentDataPath
	{
		[FreeFunction("GetPersistentDataPathApplicationSpecific")]
		 get { } //Length: 304
	}

	public static RuntimePlatform platform
	{
		[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = True)]
		 get { } //Length: 40
	}

	public static string productName
	{
		[FreeFunction("GetPlayerSettings().GetProductName")]
		 get { } //Length: 304
	}

	public static bool runInBackground
	{
		[FreeFunction("GetPlayerSettingsRunInBackground")]
		 get { } //Length: 40
		[FreeFunction("SetPlayerSettingsRunInBackground")]
		 set { } //Length: 60
	}

	public static string streamingAssetsPath
	{
		[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = True)]
		 get { } //Length: 304
	}

	public static int targetFrameRate
	{
		[FreeFunction("GetTargetFrameRate")]
		 get { } //Length: 40
	}

	public static string temporaryCachePath
	{
		[FreeFunction("GetTemporaryCachePathApplicationSpecific")]
		 get { } //Length: 304
	}

	public static string unityVersion
	{
		[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = True)]
		 get { } //Length: 304
	}

	internal static int unityVersionMaj
	{
		[FreeFunction("Application_Bindings::GetUnityVersionMaj", IsThreadSafe = True)]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 40
	}

	internal static int unityVersionVer
	{
		[FreeFunction("Application_Bindings::GetUnityVersionVer", IsThreadSafe = True)]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		 get { } //Length: 40
	}

	public static string version
	{
		[FreeFunction("GetApplicationInfo().GetVersion")]
		 get { } //Length: 304
	}

	private static Application() { }

	[CompilerGenerated]
	public static void add_focusChanged(Action<bool> value) { }

	public static void add_logMessageReceivedThreaded(LogCallback value) { }

	public static void add_onBeforeRender(UnityAction value) { }

	[CompilerGenerated]
	public static void add_quitting(Action value) { }

	[RequiredByNativeCode]
	private static void CallLogCallback(string logString, string stackTrace, LogType type, bool invokedOnMainThread) { }

	[RequiredByNativeCode]
	internal static void CallLowMemory(ApplicationMemoryUsage usage) { }

	[FreeFunction("Application_Bindings::GetBuildGUID")]
	public static string get_buildGUID() { }

	private static void get_buildGUID_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("GetPlayerSettings().GetCompanyName")]
	public static string get_companyName() { }

	private static void get_companyName_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("GetAppDataPath", IsThreadSafe = True)]
	public static string get_dataPath() { }

	private static void get_dataPath_Injected(out ManagedSpanWrapper ret) { }

	public static CancellationToken get_exitCancellationToken() { }

	[FreeFunction("GetApplicationInfo().GetApplicationIdentifier")]
	public static string get_identifier() { }

	private static void get_identifier_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("GetInternetReachability")]
	public static NetworkReachability get_internetReachability() { }

	[FreeFunction("::IsBatchmode")]
	public static bool get_isBatchMode() { }

	public static bool get_isEditor() { }

	[FreeFunction("IsPlayerFocused")]
	public static bool get_isFocused() { }

	public static bool get_isMobilePlatform() { }

	[FreeFunction("IsWorldPlaying")]
	public static bool get_isPlaying() { }

	[FreeFunction("GetPersistentDataPathApplicationSpecific")]
	public static string get_persistentDataPath() { }

	private static void get_persistentDataPath_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("systeminfo::GetRuntimePlatform", IsThreadSafe = True)]
	public static RuntimePlatform get_platform() { }

	[FreeFunction("GetPlayerSettings().GetProductName")]
	public static string get_productName() { }

	private static void get_productName_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("GetPlayerSettingsRunInBackground")]
	public static bool get_runInBackground() { }

	[FreeFunction("GetStreamingAssetsPath", IsThreadSafe = True)]
	public static string get_streamingAssetsPath() { }

	private static void get_streamingAssetsPath_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("GetTargetFrameRate")]
	public static int get_targetFrameRate() { }

	[FreeFunction("GetTemporaryCachePathApplicationSpecific")]
	public static string get_temporaryCachePath() { }

	private static void get_temporaryCachePath_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("Application_Bindings::GetUnityVersion", IsThreadSafe = True)]
	public static string get_unityVersion() { }

	private static void get_unityVersion_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("Application_Bindings::GetUnityVersionMaj", IsThreadSafe = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static int get_unityVersionMaj() { }

	[FreeFunction("Application_Bindings::GetUnityVersionVer", IsThreadSafe = True)]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal static int get_unityVersionVer() { }

	[FreeFunction("GetApplicationInfo().GetVersion")]
	public static string get_version() { }

	private static void get_version_Injected(out ManagedSpanWrapper ret) { }

	[RequiredByNativeCode]
	internal static bool HasLogCallback() { }

	[RequiredByNativeCode]
	private static void Internal_ApplicationQuit() { }

	[RequiredByNativeCode]
	private static void Internal_ApplicationUnload() { }

	[RequiredByNativeCode]
	private static bool Internal_ApplicationWantsToQuit() { }

	private static void Internal_EnterPlayModeLifecycleScope() { }

	[RequiredByNativeCode]
	private static void Internal_ExitPlayModeLifecycleScope() { }

	[RequiredByNativeCode]
	private static void Internal_InitializeExitCancellationToken() { }

	[RequiredByNativeCode]
	private static void Internal_RaiseExitCancellationToken() { }

	[RequiredByNativeCode]
	internal static void InvokeDeepLinkActivated(string url) { }

	[RequiredByNativeCode]
	internal static void InvokeFocusChanged(bool focus) { }

	[RequiredByNativeCode]
	internal static void InvokeOnBeforeRender() { }

	[FreeFunction("OpenURL")]
	public static void OpenURL(string url) { }

	private static void OpenURL_Injected(ref ManagedSpanWrapper url) { }

	public static void Quit() { }

	[FreeFunction("GetInputManager().QuitApplication")]
	public static void Quit(int exitCode) { }

	[CompilerGenerated]
	public static void remove_focusChanged(Action<bool> value) { }

	public static void remove_logMessageReceivedThreaded(LogCallback value) { }

	public static void remove_onBeforeRender(UnityAction value) { }

	[CompilerGenerated]
	public static void remove_quitting(Action value) { }

	[FreeFunction("SetPlayerSettingsRunInBackground")]
	public static void set_runInBackground(bool value) { }

	[FreeFunction("Application_Bindings::SetLogCallbackDefined")]
	private static void SetLogCallbackDefined(bool defined) { }

	[CompilerGenerated]
	internal static void UnityEngine_Application_Internal_EnterPlayModeLifecycleScope_RegisterLifecycleMethod() { }

}

