namespace UnityEngine.XR.OpenXR.Features;

public abstract class OpenXRInteractionFeature : OpenXRFeature
{
	protected internal class ActionBinding
	{
		public string interactionProfileName; //Field offset: 0x10
		public string interactionPath; //Field offset: 0x18
		public List<string> userPaths; //Field offset: 0x20

		public ActionBinding() { }

	}

	protected internal class ActionConfig
	{
		public string name; //Field offset: 0x10
		public ActionType type; //Field offset: 0x18
		public string localizedName; //Field offset: 0x20
		public List<ActionBinding> bindings; //Field offset: 0x28
		public List<string> usages; //Field offset: 0x30
		public bool isAdditive; //Field offset: 0x38

		public ActionConfig() { }

	}

	protected internal class ActionMapConfig
	{
		public string name; //Field offset: 0x10
		public string localizedName; //Field offset: 0x18
		public List<DeviceConfig> deviceInfos; //Field offset: 0x20
		public List<ActionConfig> actions; //Field offset: 0x28
		public string desiredInteractionProfile; //Field offset: 0x30
		public string manufacturer; //Field offset: 0x38
		public string serialNumber; //Field offset: 0x40

		public ActionMapConfig() { }

	}

	protected internal enum ActionType : int
	{
		Binary = null,
		Axis1D = null,
		Axis2D = null,
		Pose = null,
		Vibrate = null,
		Count = null,
	}

	protected internal class DeviceConfig
	{
		public InputDeviceCharacteristics characteristics; //Field offset: 0x10
		public string userPath; //Field offset: 0x18

		public DeviceConfig() { }

	}

	[Flags]
	protected internal enum StatFlags : int
	{
		StatOptionNone = null,
		ClearOnUpdate = null,
		All = null,
	}

	public static class UserPaths
	{
		public const string leftHand = null; //Field offset: 0x0
		public const string rightHand = null; //Field offset: 0x0
		public const string head = null; //Field offset: 0x0
		public const string gamepad = null; //Field offset: 0x0
		public const string treadmill = null; //Field offset: 0x0

	}

	private static List<ActionMapConfig> m_CreatedActionMaps; //Field offset: 0x0
	private static Dictionary<InteractionProfileType, Dictionary<string, bool>> m_InteractionProfileEnabledMaps; //Field offset: 0x8

	protected internal virtual bool IsAdditive
	{
		 get { } //Length: 8
	}

	private static OpenXRInteractionFeature() { }

	protected OpenXRInteractionFeature() { }

	protected void AddActionMap(ActionMapConfig map) { }

	protected internal virtual void AddAdditiveActions(List<ActionMapConfig> actionMaps, ActionMapConfig additiveMap) { }

	internal void CreateActionMaps(List<ActionMapConfig> configs) { }

	protected internal virtual bool get_IsAdditive() { }

	protected virtual string GetDeviceLayoutName() { }

	protected virtual InteractionProfileType GetInteractionProfileType() { }

	protected internal override void OnEnabledChange() { }

	protected internal override bool OnInstanceCreate(ulong xrSession) { }

	protected virtual void RegisterActionMapsWithRuntime() { }

	protected virtual void RegisterDeviceLayout() { }

	internal static void RegisterLayouts() { }

	internal static void SendAdditiveAnalyticsData(OpenXRInteractionFeature feature) { }

	protected virtual void UnregisterDeviceLayout() { }

}

