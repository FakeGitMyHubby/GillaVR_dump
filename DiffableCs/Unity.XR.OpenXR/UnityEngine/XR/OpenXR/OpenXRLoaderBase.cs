namespace UnityEngine.XR.OpenXR;

public class OpenXRLoaderBase : XRLoaderHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<string, string> <>9__9_0; //Field offset: 0x8
		public static Func<string, string> <>9__9_1; //Field offset: 0x10
		public static Func<OpenXRFeature, bool> <>9__9_2; //Field offset: 0x18
		public static Func<OpenXRFeature, string> <>9__9_3; //Field offset: 0x20
		public static Func<OpenXRFeature, bool> <>9__9_4; //Field offset: 0x28
		public static Func<OpenXRFeature, string> <>9__9_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal string <CreateInitializeEvent>b__9_0(string ext) { }

		internal string <CreateInitializeEvent>b__9_1(string ext) { }

		internal bool <CreateInitializeEvent>b__9_2(OpenXRFeature f) { }

		internal string <CreateInitializeEvent>b__9_3(OpenXRFeature f) { }

		internal bool <CreateInitializeEvent>b__9_4(OpenXRFeature f) { }

		internal string <CreateInitializeEvent>b__9_5(OpenXRFeature f) { }

	}

	private class FeatureLoggingInfo
	{
		public string m_nameUi; //Field offset: 0x10
		public string m_version; //Field offset: 0x18
		public string m_company; //Field offset: 0x20
		public string m_openxrExtensionStrings; //Field offset: 0x28

		public FeatureLoggingInfo(string nameUi, string version, string company, string extensionStrings) { }

	}

	internal enum LoaderState : int
	{
		Uninitialized = null,
		InitializeAttempted = null,
		Initialized = null,
		StartAttempted = null,
		Started = null,
		StopAttempted = null,
		Stopped = null,
		DeinitializeAttempted = null,
	}

	internal delegate ReceiveNativeEventDelegate
	{

		public ReceiveNativeEventDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(NativeEvent e, ulong payload, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(NativeEvent e, ulong payload) { }

	}

	private const string K_defaultOpenXRLoaderName = null; //Field offset: 0x0
	private const double k_IdlePollingWaitTimeInSeconds = null; //Field offset: 0x0
	private const string LibraryName = null; //Field offset: 0x0
	internal static Action<OpenXRLoaderBase> deinitializedInternal; //Field offset: 0x0
	private static List<XRDisplaySubsystemDescriptor> s_DisplaySubsystemDescriptors; //Field offset: 0x8
	private static List<XRInputSubsystemDescriptor> s_InputSubsystemDescriptors; //Field offset: 0x10
	[CompilerGenerated]
	private static OpenXRLoaderBase <Instance>k__BackingField; //Field offset: 0x18
	private List<FeatureLoggingInfo> featureLoggingInfo; //Field offset: 0x20
	[CompilerGenerated]
	private LoaderState <currentLoaderState>k__BackingField; //Field offset: 0x28
	private List<LoaderState> validLoaderInitStates; //Field offset: 0x30
	private List<LoaderState> validLoaderStartStates; //Field offset: 0x38
	private List<LoaderState> validLoaderStopStates; //Field offset: 0x40
	private List<LoaderState> validLoaderDeinitStates; //Field offset: 0x48
	private List<LoaderState> runningStates; //Field offset: 0x50
	private NativeEvent currentOpenXRState; //Field offset: 0x58
	private bool actionSetsAttached; //Field offset: 0x5C
	private UnhandledExceptionEventHandler unhandledExceptionHandler; //Field offset: 0x60
	internal bool DisableValidationChecksOnEnteringPlaymode; //Field offset: 0x68
	private double lastPollCheckTime; //Field offset: 0x70

	internal LoaderState currentLoaderState
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal XRDisplaySubsystem displaySubsystem
	{
		 get { } //Length: 100
	}

	internal XRInputSubsystem inputSubsystem
	{
		 get { } //Length: 212
	}

	internal static OpenXRLoaderBase Instance
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		private set { } //Length: 96
	}

	private bool isInitialized
	{
		 get { } //Length: 20
	}

	private bool isStarted
	{
		 get { } //Length: 84
	}

	private static OpenXRLoaderBase() { }

	public OpenXRLoaderBase() { }

	internal void CreateSubsystem(List<TDescriptor> descriptors, string id) { }

	private bool CreateSubsystems() { }

	private static void DebugLogEnabledSpecExtensions() { }

	public override bool Deinitialize() { }

	internal void DestroySubsystem() { }

	private static void ExceptionHandler(object sender, UnhandledExceptionEventArgs args) { }

	[CompilerGenerated]
	internal LoaderState get_currentLoaderState() { }

	internal XRDisplaySubsystem get_displaySubsystem() { }

	internal XRInputSubsystem get_inputSubsystem() { }

	[CompilerGenerated]
	internal static OpenXRLoaderBase get_Instance() { }

	private bool get_isInitialized() { }

	private bool get_isStarted() { }

	private static string GetLoaderPath() { }

	public override bool Initialize() { }

	private bool InitializeInternal() { }

	internal static void Internal_BeginSession() { }

	internal static bool Internal_CreateSessionIfNeeded() { }

	internal static void Internal_DestroySession() { }

	internal static void Internal_EndSession() { }

	internal static bool Internal_InitializeSession() { }

	private static bool Internal_IsExtensionEnabled(string extensionName) { }

	internal static bool Internal_LoadOpenXRLibrary(byte[] loaderPath) { }

	private static void Internal_PumpMessageLoop() { }

	internal static bool Internal_RequestEnableExtensionString(string extensionString) { }

	internal static void Internal_RequestExitSession() { }

	private static void Internal_RequestOpenXRApiVersion(uint majorVersion, uint minorVersion, uint patchVersion) { }

	private static void Internal_SetApplicationInfo(string applicationName, string applicationVersion, uint applicationVersionHash, string engineVersion) { }

	private static void Internal_SetCallbacks(ReceiveNativeEventDelegate callback) { }

	internal static void Internal_SetSuccessfullyInitialized(bool value) { }

	internal static void Internal_UnloadOpenXRLibrary() { }

	private static bool LoadOpenXRSymbols() { }

	private void LogRequestedOpenXRFeatures() { }

	[OnCodeUnloading]
	private static void OnCodeUnloading() { }

	internal void ProcessOpenXRMessageLoop() { }

	[MonoPInvokeCallback(typeof(ReceiveNativeEventDelegate))]
	private static void ReceiveNativeEvent(NativeEvent e, ulong payload) { }

	internal static void RegisterOpenXRCallbacks() { }

	private void RequestOpenXRFeatures() { }

	[CompilerGenerated]
	private void set_currentLoaderState(LoaderState value) { }

	[CompilerGenerated]
	private static void set_Instance(OpenXRLoaderBase value) { }

	private static void SetApplicationInfo() { }

	public override bool Start() { }

	private bool StartInternal() { }

	internal void StartSubsystem() { }

	public override bool Stop() { }

	private void StopInternal() { }

	internal void StopSubsystem() { }

	internal static byte[] StringToWCHAR_T(string s) { }

	[CompilerGenerated]
	internal static void UnityEngine_XR_OpenXR_OpenXRLoaderBase_OnCodeUnloading_RegisterLifecycleMethod() { }

}

