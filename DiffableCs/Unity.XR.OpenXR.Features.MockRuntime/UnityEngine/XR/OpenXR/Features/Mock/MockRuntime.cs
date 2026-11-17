namespace UnityEngine.XR.OpenXR.Features.Mock;

public class MockRuntime : OpenXRFeature
{
	public delegate BeforeFunctionDelegate
	{

		public BeforeFunctionDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(string functionName, AsyncCallback callback, object object) { }

		public virtual XrResult EndInvoke(IAsyncResult result) { }

		public virtual XrResult Invoke(string functionName) { }

	}

	private struct MonoScriptData
	{
		public byte[] FilePathsData; //Field offset: 0x0
		public byte[] TypesData; //Field offset: 0x8
		public int TotalTypes; //Field offset: 0x10
		public int TotalFiles; //Field offset: 0x14
		public bool IsEditorOnly; //Field offset: 0x18

	}

	public enum ScriptEvent : int
	{
		Unknown = null,
		EndFrame = null,
		HapticImpulse = null,
		HapticStop = null,
	}

	public delegate ScriptEventDelegate
	{

		public ScriptEventDelegate(object object, nint method) { }

		public virtual IAsyncResult BeginInvoke(ScriptEvent evt, ulong param, AsyncCallback callback, object object) { }

		public virtual void EndInvoke(IAsyncResult result) { }

		public virtual void Invoke(ScriptEvent evt, ulong param) { }

	}

	private static Dictionary<string, AfterFunctionDelegate> s_AfterFunctionCallbacks; //Field offset: 0x0
	public const string featureId = null; //Field offset: 0x0
	private const string extLib = null; //Field offset: 0x0
	private static Dictionary<string, BeforeFunctionDelegate> s_BeforeFunctionCallbacks; //Field offset: 0x8
	[CompilerGenerated]
	private static ScriptEventDelegate onScriptEvent; //Field offset: 0x10
	[Tooltip("Don't fail to build if there are validation errors.")]
	public bool ignoreValidationErrors; //Field offset: 0x69
	internal Func<nint, nint> MockFunctionInterceptor; //Field offset: 0x70

	public static event ScriptEventDelegate onScriptEvent
	{
		[CompilerGenerated]
		 add { } //Length: 188
		[CompilerGenerated]
		 remove { } //Length: 188
	}

	public static MockRuntime Instance
	{
		 get { } //Length: 72
	}

	public MockRuntime() { }

	internal static void ActivateSecondaryView(XrViewConfigurationType viewConfigurationType, bool activate) { }

	[CompilerGenerated]
	public static void add_onScriptEvent(ScriptEventDelegate value) { }

	internal void AddTestHookGetInstanceProcAddr(Func<nint, nint> nativeFunctionHook) { }

	[MonoPInvokeCallback(typeof(AfterFunctionDelegate))]
	private static void AfterFunctionCallback(string function, XrResult result) { }

	[MonoPInvokeCallback(typeof(BeforeFunctionDelegate))]
	private static XrResult BeforeFunctionCallback(string function) { }

	public static void CauseInstanceLoss() { }

	public static void CauseRecommendedResolutionChangedEvent() { }

	public static void CauseUserPresenceChange(bool hasUserPresent) { }

	public static void ChangeRecommendedImageRectExtents(uint width, uint height) { }

	public static void ClearFunctionCallbacks() { }

	internal void ClearTestHookGetInstanceProcAddr() { }

	public static MockRuntime get_Instance() { }

	public static AfterFunctionDelegate GetAfterFunctionCallback(string function) { }

	public static BeforeFunctionDelegate GetBeforeFunctionCallback(string function) { }

	internal static void GetEndFrameStats(out int primaryLayerCount, out int secondaryLayerCount) { }

	internal static ulong GetRegisteredAndroidThreadsCount() { }

	public static nint HookCreateInstance(nint func) { }

	private static ulong Internal_GetRegisteredAndroidThreadsCount() { }

	private static XrSessionState Internal_GetSessionState() { }

	private static bool Internal_IsAndroidThreadTypeRegistered(uint threadType) { }

	private static XrResult Internal_RegisterScriptEventCallback(ScriptEventDelegate callback) { }

	private static bool Internal_TransitionToState(XrSessionState state, bool forceTransition) { }

	internal static bool IsAndroidThreadTypeRegistered(uint threadType) { }

	internal static void MetaPerformanceMetrics_SeedCounterOnce_Float(string xrPathString, float value, uint unit) { }

	private static void MockRuntime_RegisterFunctionCallbacks(BeforeFunctionDelegate hookBefore, AfterFunctionDelegate hookAfter) { }

	protected internal override void OnInstanceDestroy(ulong instance) { }

	internal static void PerformanceSettings_CauseNotification(PerformanceDomain domain, PerformanceSubDomain subDomain, PerformanceNotificationLevel level) { }

	internal static PerformanceLevelHint PerformanceSettings_GetPerformanceLevelHint(PerformanceDomain domain) { }

	[MonoPInvokeCallback(typeof(ScriptEventDelegate))]
	private static void ReceiveScriptEvent(ScriptEvent evt, ulong param) { }

	[CompilerGenerated]
	public static void remove_onScriptEvent(ScriptEventDelegate value) { }

	public static void RequestExitSession() { }

	public static void ResetDefaults() { }

	public static void SetFunctionCallback(string function, AfterFunctionDelegate afterCallback) { }

	public static void SetFunctionCallback(string function, BeforeFunctionDelegate beforeCallback) { }

	public static void SetFunctionCallback(string function, BeforeFunctionDelegate beforeCallback, AfterFunctionDelegate afterCallback) { }

	public static void SetKeepFunctionCallbacks(bool value) { }

	internal static void SetReferenceSpaceBounds(XrReferenceSpaceType referenceSpace, Vector2 bounds) { }

	public static void SetSpace(XrReferenceSpaceType referenceSpace, Vector3 position, Quaternion orientation, XrSpaceLocationFlags locationFlags) { }

	public static void SetSpace(ulong actionHandle, Vector3 position, Quaternion orientation, XrSpaceLocationFlags locationFlags) { }

	public static void SetViewPose(XrViewConfigurationType viewConfigurationType, int viewIndex, Vector3 position, Quaternion orientation, Vector4 fov) { }

	public static void SetViewState(XrViewConfigurationType viewConfigurationType, XrViewStateFlags viewStateFlags) { }

}

