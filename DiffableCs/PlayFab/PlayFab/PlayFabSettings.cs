namespace PlayFab;

public static class PlayFabSettings
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0`1
	{
		public Action<ExecuteCloudScriptResult> resultCallback; //Field offset: 0x0

		public <>c__DisplayClass27_0`1() { }

		internal void <ExecuteCloudScript>b__0(ExecuteCloudScriptResult wrappedResult) { }

	}

	[ThreadStatic]
	private static StringBuilder _cachedStringBuilder; //Field offset: 0x80000000
	private static PlayFabSharedSettings _playFabShared; //Field offset: 0x0
	public const string SdkVersion = null; //Field offset: 0x0
	public const string BuildIdentifier = null; //Field offset: 0x0
	public const string VersionString = null; //Field offset: 0x0
	public const string DefaultPlayFabApiUrl = null; //Field offset: 0x0
	public static readonly PlayFabApiSettings staticSettings; //Field offset: 0x8
	public static readonly PlayFabAuthenticationContext staticPlayer; //Field offset: 0x10
	public static string EngineVersion; //Field offset: 0x18
	public static string PlatformString; //Field offset: 0x20
	private static string _localApiServer; //Field offset: 0x28

	public static string DeviceUniqueIdentifier
	{
		 get { } //Length: 604
	}

	public static bool DisableDeviceInfo
	{
		 get { } //Length: 104
		 set { } //Length: 112
	}

	public static bool DisableFocusTimeCollection
	{
		 get { } //Length: 108
		 set { } //Length: 116
	}

	public static bool EnableRealTimeLogging
	{
		 get { } //Length: 92
		 set { } //Length: 100
	}

	public static string LocalApiServer
	{
		 get { } //Length: 168
		 set { } //Length: 96
	}

	public static int LogCapLimit
	{
		 get { } //Length: 92
		 set { } //Length: 96
	}

	public static string LoggerHost
	{
		 get { } //Length: 92
		 set { } //Length: 100
	}

	public static int LoggerPort
	{
		 get { } //Length: 92
		 set { } //Length: 96
	}

	[Obsolete("LogLevel has been deprecated, please use UnityEngine.Debug.Log for your logging needs.")]
	public static PlayFabLogLevel LogLevel
	{
		 get { } //Length: 92
		 set { } //Length: 96
	}

	private static PlayFabSharedSettings PlayFabSharedPrivate
	{
		 get { } //Length: 224
	}

	public static bool RequestKeepAlive
	{
		 get { } //Length: 92
		 set { } //Length: 100
	}

	public static int RequestTimeout
	{
		 get { } //Length: 92
		 set { } //Length: 96
	}

	public static WebRequestType RequestType
	{
		 get { } //Length: 92
		 set { } //Length: 96
	}

	public static string TitleId
	{
		 get { } //Length: 104
		 set { } //Length: 112
	}

	internal static string VerticalName
	{
		 get { } //Length: 104
		 set { } //Length: 112
	}

	private static PlayFabSettings() { }

	private static StringBuilder AcquireStringBuilder() { }

	public static string get_DeviceUniqueIdentifier() { }

	public static bool get_DisableDeviceInfo() { }

	public static bool get_DisableFocusTimeCollection() { }

	public static bool get_EnableRealTimeLogging() { }

	public static string get_LocalApiServer() { }

	public static int get_LogCapLimit() { }

	public static string get_LoggerHost() { }

	public static int get_LoggerPort() { }

	public static PlayFabLogLevel get_LogLevel() { }

	private static PlayFabSharedSettings get_PlayFabSharedPrivate() { }

	public static bool get_RequestKeepAlive() { }

	public static int get_RequestTimeout() { }

	public static WebRequestType get_RequestType() { }

	public static string get_TitleId() { }

	internal static string get_VerticalName() { }

	public static string GetFullUrl(string apiCall, Dictionary<string, string> getParams, PlayFabApiSettings apiSettings = null) { }

	private static PlayFabSharedSettings GetSharedSettingsObjectPrivate() { }

	public static void set_DisableDeviceInfo(bool value) { }

	public static void set_DisableFocusTimeCollection(bool value) { }

	public static void set_EnableRealTimeLogging(bool value) { }

	public static void set_LocalApiServer(string value) { }

	public static void set_LogCapLimit(int value) { }

	public static void set_LoggerHost(string value) { }

	public static void set_LoggerPort(int value) { }

	public static void set_LogLevel(PlayFabLogLevel value) { }

	public static void set_RequestKeepAlive(bool value) { }

	public static void set_RequestTimeout(int value) { }

	public static void set_RequestType(WebRequestType value) { }

	public static void set_TitleId(string value) { }

	internal static void set_VerticalName(string value) { }

}

