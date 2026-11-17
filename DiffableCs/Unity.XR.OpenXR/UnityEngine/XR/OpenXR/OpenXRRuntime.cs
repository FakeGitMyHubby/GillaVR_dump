namespace UnityEngine.XR.OpenXR;

public static class OpenXRRuntime
{
	[CompilerGenerated]
	private static Func<bool> wantsToQuit; //Field offset: 0x0
	private const string LibraryName = null; //Field offset: 0x0
	[CompilerGenerated]
	private static Func<bool> wantsToRestart; //Field offset: 0x8

	public static event Func<bool> wantsToQuit
	{
		[CompilerGenerated]
		 add { } //Length: 204
		[CompilerGenerated]
		 remove { } //Length: 204
	}

	public static event Func<bool> wantsToRestart
	{
		[CompilerGenerated]
		 add { } //Length: 208
		[CompilerGenerated]
		 remove { } //Length: 208
	}

	public static string apiVersion
	{
		 get { } //Length: 240
	}

	public static string name
	{
		 get { } //Length: 136
	}

	public static string pluginVersion
	{
		 get { } //Length: 136
	}

	public static bool retryInitializationOnFormFactorErrors
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public static string version
	{
		 get { } //Length: 240
	}

	[CompilerGenerated]
	public static void add_wantsToQuit(Func<bool> value) { }

	[CompilerGenerated]
	public static void add_wantsToRestart(Func<bool> value) { }

	public static string get_apiVersion() { }

	public static string get_name() { }

	public static string get_pluginVersion() { }

	public static bool get_retryInitializationOnFormFactorErrors() { }

	public static string get_version() { }

	public static string[] GetAvailableExtensions() { }

	public static string[] GetEnabledExtensions() { }

	public static uint GetExtensionVersion(string extensionName) { }

	internal static bool GetLastError(out string error) { }

	private static bool Internal_GetAPIVersion(out ushort major, out ushort minor, out uint patch) { }

	private static uint Internal_GetAvailableExtensionCount() { }

	private static bool Internal_GetAvailableExtensionName(uint index, out string extensionName) { }

	private static bool Internal_GetAvailableExtensionNamePtr(uint index, out nint extensionName) { }

	private static uint Internal_GetEnabledExtensionCount() { }

	private static bool Internal_GetEnabledExtensionName(uint index, out string extensionName) { }

	private static bool Internal_GetEnabledExtensionNamePtr(uint index, out nint outName) { }

	private static uint Internal_GetExtensionVersion(string extensionName) { }

	private static bool Internal_GetLastError(out nint error) { }

	private static bool Internal_GetPluginVersion(out nint pluginVersionPtr) { }

	private static bool Internal_GetRuntimeName(out nint runtimeNamePtr) { }

	private static bool Internal_GetRuntimeVersion(out ushort major, out ushort minor, out uint patch) { }

	private static bool Internal_GetSoftRestartLoopAtInitialization() { }

	private static bool Internal_IsExtensionEnabled(string extensionName) { }

	private static bool Internal_IsExtensionRequested(string extensionName) { }

	private static void Internal_SetSoftRestartLoopAtInitialization(bool value) { }

	private static bool InvokeEvent(Func<bool> func) { }

	public static bool IsExtensionEnabled(string extensionName) { }

	internal static bool IsExtensionEnabled(string extension, string featureName) { }

	internal static bool IsExtensionRequested(string extensionName) { }

	internal static bool isRuntimeAPIVersionGreaterThan1_1() { }

	internal static void LogLastError() { }

	[CompilerGenerated]
	public static void remove_wantsToQuit(Func<bool> value) { }

	[CompilerGenerated]
	public static void remove_wantsToRestart(Func<bool> value) { }

	public static void set_retryInitializationOnFormFactorErrors(bool value) { }

	internal static bool ShouldQuit() { }

	internal static bool ShouldRestart() { }

}

