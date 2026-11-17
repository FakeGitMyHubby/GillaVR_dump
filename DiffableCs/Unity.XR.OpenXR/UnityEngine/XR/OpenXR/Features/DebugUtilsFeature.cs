namespace UnityEngine.XR.OpenXR.Features;

public class DebugUtilsFeature : OpenXRFeature
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Architecture targetArchitecture; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <GetEnabledApiLayers>b__0(ApiLayer layer) { }

	}

	[Flags]
	public enum MessageSeverity : int
	{
		Verbose = null,
		Info = null,
		Warning = null,
		Error = null,
	}

	[Flags]
	public enum MessageType : int
	{
		General = null,
		Validation = null,
		Performance = null,
		Conformance = null,
	}

	public const string featureId = null; //Field offset: 0x0
	internal const MessageSeverity k_AllMessageSeverities = null; //Field offset: 0x0
	internal const MessageType k_AllMessageTypes = null; //Field offset: 0x0
	private const string k_DebugLogPrefix = null; //Field offset: 0x0
	private DebugCallbackDelegate callback; //Field offset: 0x70
	[SerializeField]
	private MessageSeverity m_MessageSeverity; //Field offset: 0x78
	[SerializeField]
	private MessageType m_MessageType; //Field offset: 0x7C

	public MessageSeverity messageSeverity
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public MessageType messageType
	{
		 get { } //Length: 8
		 set { } //Length: 20
	}

	public DebugUtilsFeature() { }

	[MonoPInvokeCallback(typeof(DebugCallbackDelegate))]
	private static void DebugCallback(string msg) { }

	private static void DebugUtilsSetCallback(DebugCallbackDelegate callback) { }

	private static bool DebugUtilsSetConfig(ulong messageSeverity, ulong messageType) { }

	public MessageSeverity get_messageSeverity() { }

	public MessageType get_messageType() { }

	protected internal override nint HookGetInstanceProcAddr(nint hookGetInstanceProcAddr) { }

	protected internal override bool OnInstanceCreate(ulong xrInstance) { }

	protected internal override void OnInstanceDestroy(ulong xrInstance) { }

	public void set_messageSeverity(MessageSeverity value) { }

	public void set_messageType(MessageType value) { }

	private void SetCallback(DebugCallbackDelegate callbackDelegate) { }

	private bool SetConfig(MessageSeverity messageSeverity, MessageType messageType) { }

}

