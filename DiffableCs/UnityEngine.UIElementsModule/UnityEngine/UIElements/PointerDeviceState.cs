namespace UnityEngine.UIElements;

internal static class PointerDeviceState
{
	internal enum LocationFlag : int
	{
		None = null,
		OutsidePanel = null,
	}

	private struct PointerLocation
	{
		private Vector3 <Position>k__BackingField; //Field offset: 0x0
		private IPanel <Panel>k__BackingField; //Field offset: 0x10
		private LocationFlag <Flags>k__BackingField; //Field offset: 0x18

		internal LocationFlag Flags
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		internal IPanel Panel
		{
			 get { } //Length: 8
			private set { } //Length: 8
		}

		internal Vector3 Position
		{
			 get { } //Length: 12
			private set { } //Length: 12
		}

		internal LocationFlag get_Flags() { }

		internal IPanel get_Panel() { }

		internal Vector3 get_Position() { }

		private void set_Flags(LocationFlag value) { }

		private void set_Panel(IPanel value) { }

		private void set_Position(Vector3 value) { }

		internal void SetLocation(Vector3 position, IPanel panel) { }

	}

	public struct RaycastHit
	{
		public float distance; //Field offset: 0x0
		public Collider collider; //Field offset: 0x8
		public IPanelComponent panelComponent; //Field offset: 0x10
		public VisualElement element; //Field offset: 0x18

	}

	public class RuntimePointerState
	{
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

			internal DetachFromPanelEvent <.cctor>b__0_0() { }

		}

		public RaycastHit hit; //Field offset: 0x10
		public int updateFrameCount; //Field offset: 0x30

		public RuntimePointerState() { }

		public virtual void Reset() { }

	}

	public class ScreenPointerState : RuntimePointerState
	{
		public Vector2 mousePosition; //Field offset: 0x34
		public Nullable<int> targetDisplay; //Field offset: 0x3C

		public ScreenPointerState() { }

		public override void Reset() { }

	}

	private static RuntimePointerState[] s_RuntimePointerStates; //Field offset: 0x0
	private static PointerLocation[] s_PlayerPointerLocations; //Field offset: 0x8
	private static int[] s_PressedButtons; //Field offset: 0x10
	private static readonly BaseVisualElementPanel[] s_PlayerPanelWithSoftPointerCapture; //Field offset: 0x18
	private static readonly IPanelComponent[] s_WorldSpacePanelComponentWithSoftPointerCapture; //Field offset: 0x20
	private static readonly Camera[] s_CameraWithSoftPointerCapture; //Field offset: 0x28

	private static PointerDeviceState() { }

	internal static Camera GetCameraWithSoftPointerCapture(int pointerId) { }

	public static IPanel GetPanel(int pointerId, ContextType contextType) { }

	internal static IRuntimePanel GetPlayerPanelWithSoftPointerCapture(int pointerId) { }

	public static Vector3 GetPointerDeltaPosition(int pointerId, ContextType contextType, Vector3 newPosition) { }

	public static Vector3 GetPointerPosition(int pointerId, ContextType contextType) { }

	public static int GetPressedButtons(int pointerId) { }

	internal static ScreenPointerState GetScreenPointerState(int pointerId, bool createIfNull = null) { }

	internal static TrackedPointerState GetTrackedState(int pointerId, bool createIfNull = null) { }

	internal static IPanelComponent GetWorldSpacePanelComponentWithSoftPointerCapture(int pointerId) { }

	internal static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId) { }

	private static bool HasFlagFast(LocationFlag flagSet, LocationFlag flag) { }

	public static bool HasLocationFlag(int pointerId, ContextType contextType, LocationFlag flag) { }

	public static void PressButton(int pointerId, int buttonId) { }

	public static void ReleaseAllButtons(int pointerId) { }

	public static void ReleaseButton(int pointerId, int buttonId) { }

	internal static void RemovePanelComponentData(IPanelComponent panelComponent) { }

	internal static void RemovePanelData(IPanel panel) { }

	internal static void RemoveTrackedState(int pointerId) { }

	public static void SavePointerPosition(int pointerId, Vector3 position, IPanel panel, ContextType contextType) { }

	internal static void SetElementWithSoftPointerCapture(int pointerId, VisualElement element, Camera camera) { }

}

