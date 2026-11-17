namespace UnityEngine.XR.OpenXR.Features;

public abstract class OpenXRFeature : ScriptableObject
{
	private delegate DebugCallbackDelegate
	{

		public DebugCallbackDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string message, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(string message) { }

	}

	internal enum LoaderEvent : int
	{
		SubsystemCreate = null,
		SubsystemDestroy = null,
		SubsystemStart = null,
		SubsystemStop = null,
	}

	internal enum NativeEvent : int
	{
		XrSetupConfigValues = null,
		XrSystemIdChanged = null,
		XrInstanceChanged = null,
		XrSessionChanged = null,
		XrBeginSession = null,
		XrSessionStateChanged = null,
		XrChangedSpaceApp = null,
		XrEndSession = null,
		XrDestroySession = null,
		XrDestroyInstance = null,
		XrIdle = null,
		XrReady = null,
		XrSynchronized = null,
		XrVisible = null,
		XrFocused = null,
		XrStopping = null,
		XrExiting = null,
		XrLossPending = null,
		XrInstanceLossPending = null,
		XrRestartRequested = null,
		XrRequestRestartLoop = null,
		XrRequestGetSystemLoop = null,
	}

	[CompilerGenerated]
	private static bool <requiredFeatureFailed>k__BackingField; //Field offset: 0x0
	private const string Library = null; //Field offset: 0x0
	[FormerlySerializedAs("enabled")]
	[HideInInspector]
	[SerializeField]
	private bool m_enabled; //Field offset: 0x18
	[CompilerGenerated]
	private bool <failedInitialization>k__BackingField; //Field offset: 0x19
	[HideInInspector]
	[SerializeField]
	internal string nameUi; //Field offset: 0x20
	[HideInInspector]
	[SerializeField]
	internal string version; //Field offset: 0x28
	[HideInInspector]
	[SerializeField]
	internal string featureIdInternal; //Field offset: 0x30
	[HideInInspector]
	[SerializeField]
	internal string openxrExtensionStrings; //Field offset: 0x38
	[HideInInspector]
	[SerializeField]
	internal string company; //Field offset: 0x40
	[HideInInspector]
	[SerializeField]
	internal int priority; //Field offset: 0x48
	[HideInInspector]
	[SerializeField]
	internal string targetOpenXRApiVersion; //Field offset: 0x50
	[HideInInspector]
	[SerializeField]
	internal bool required; //Field offset: 0x58
	[HideInInspector]
	[SerializeField]
	internal string customRuntimeLoaderName; //Field offset: 0x60
	internal bool internalFieldsUpdated; //Field offset: 0x68

	public bool enabled
	{
		 get { } //Length: 236
		 set { } //Length: 348
	}

	internal bool failedInitialization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal static bool requiredFeatureFailed
	{
		[CompilerGenerated]
		 get { } //Length: 72
		[CompilerGenerated]
		private set { } //Length: 80
	}

	protected static nint xrGetInstanceProcAddr
	{
		 get { } //Length: 8
	}

	protected OpenXRFeature() { }

	protected virtual void Awake() { }

	protected void CreateSubsystem(List<TDescriptor> descriptors, string id) { }

	protected void DestroySubsystem() { }

	public bool get_enabled() { }

	[CompilerGenerated]
	internal bool get_failedInitialization() { }

	[CompilerGenerated]
	internal static bool get_requiredFeatureFailed() { }

	protected static nint get_xrGetInstanceProcAddr() { }

	protected ulong GetAction(InputDevice device, string usageName) { }

	protected ulong GetAction(InputDevice device, InputFeatureUsage usage) { }

	protected ulong GetAction(InputAction inputAction) { }

	protected static ulong GetCurrentAppSpace() { }

	protected static ulong GetCurrentInteractionProfile(string userPath) { }

	protected static ulong GetCurrentInteractionProfile(ulong userPath) { }

	protected static XrEnvironmentBlendMode GetEnvironmentBlendMode() { }

	protected static int GetViewConfigurationTypeForRenderPass(int renderPassIndex) { }

	protected internal virtual nint HookGetInstanceProcAddr(nint func) { }

	internal static void HookGetInstanceProcAddr() { }

	internal static void Initialize() { }

	internal static bool Internal_GetAppSpace(out ulong appSpace) { }

	private static bool Internal_GetCurrentInteractionProfile(ulong pathId, out ulong interactionProfile) { }

	private static XrEnvironmentBlendMode Internal_GetEnvironmentBlendMode() { }

	private static int Internal_GetFormFactor() { }

	internal static nint Internal_GetProcAddressPtr(bool loaderDefault) { }

	private static void Internal_GetSessionState(out int oldState, out int newState) { }

	private static int Internal_GetViewConfigurationType() { }

	private static int Internal_GetViewTypeFromRenderIndex(int renderPassIndex) { }

	internal static bool Internal_GetXRSession(out ulong xrSession) { }

	private static bool Internal_PathToStringPtr(ulong pathId, out nint path) { }

	private static void Internal_SetEnvironmentBlendMode(XrEnvironmentBlendMode xrEnvironmentBlendMode) { }

	internal static void Internal_SetProcAddressPtrAndLoadStage1(nint func) { }

	private static bool Internal_StringToPath(string str, out ulong pathId) { }

	protected internal virtual void OnAppSpaceChange(ulong xrSpace) { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected internal virtual void OnEnabledChange() { }

	protected internal virtual void OnEnvironmentBlendModeChange(XrEnvironmentBlendMode xrEnvironmentBlendMode) { }

	protected internal virtual void OnFormFactorChange(int xrFormFactor) { }

	protected internal virtual bool OnInstanceCreate(ulong xrInstance) { }

	protected internal virtual void OnInstanceDestroy(ulong xrInstance) { }

	protected internal virtual void OnInstanceLossPending(ulong xrInstance) { }

	protected internal virtual void OnSessionBegin(ulong xrSession) { }

	protected internal virtual void OnSessionCreate(ulong xrSession) { }

	protected internal virtual void OnSessionDestroy(ulong xrSession) { }

	protected internal virtual void OnSessionEnd(ulong xrSession) { }

	protected internal virtual void OnSessionExiting(ulong xrSession) { }

	protected internal virtual void OnSessionLossPending(ulong xrSession) { }

	protected internal virtual void OnSessionStateChange(int oldState, int newState) { }

	protected internal virtual void OnSubsystemCreate() { }

	protected internal virtual void OnSubsystemDestroy() { }

	protected internal virtual void OnSubsystemStart() { }

	protected internal virtual void OnSubsystemStop() { }

	protected internal virtual void OnSystemChange(ulong xrSystem) { }

	protected internal virtual void OnViewConfigurationTypeChange(int xrViewConfigurationType) { }

	protected static string PathToString(ulong path) { }

	internal static bool ReceiveLoaderEvent(OpenXRLoaderBase loader, LoaderEvent e) { }

	internal static void ReceiveNativeEvent(NativeEvent e, ulong payload) { }

	protected internal static ulong RegisterStatsDescriptor(string statName, StatFlags statFlags) { }

	internal static ulong runtime_RegisterStatsDescriptor(string statName, StatFlags statFlags) { }

	internal static void runtime_SetStatAsFloat(ulong statId, float value) { }

	internal static void runtime_SetStatAsUInt(ulong statId, uint value) { }

	public void set_enabled(bool value) { }

	[CompilerGenerated]
	private void set_failedInitialization(bool value) { }

	[CompilerGenerated]
	private static void set_requiredFeatureFailed(bool value) { }

	protected static void SetEnvironmentBlendMode(XrEnvironmentBlendMode xrEnvironmentBlendMode) { }

	protected internal static void SetStatAsFloat(ulong statId, float value) { }

	protected internal static void SetStatAsUInt(ulong statId, uint value) { }

	protected void StartSubsystem() { }

	protected void StopSubsystem() { }

	protected static ulong StringToPath(string str) { }

}

