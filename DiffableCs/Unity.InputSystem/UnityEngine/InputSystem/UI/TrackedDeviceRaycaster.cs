namespace UnityEngine.InputSystem.UI;

[AddComponentMenu("Event/Tracked Device Raycaster")]
[HelpURL("https://docs.unity3d.com/Packages/com.unity.inputsystem@1.19/manual/TrackedInputDevices.html#tracked-device-raycaster")]
[RequireComponent(typeof(Canvas))]
public class TrackedDeviceRaycaster : BaseRaycaster
{
	public struct ButtonState
	{
		private bool m_IsPressed; //Field offset: 0x0
		private FramePressState m_FramePressState; //Field offset: 0x4
		private float m_PressTime; //Field offset: 0x8
		private RaycastResult m_PressRaycast; //Field offset: 0x10
		private GameObject m_PressObject; //Field offset: 0x80
		private GameObject m_RawPressObject; //Field offset: 0x88
		private GameObject m_LastPressObject; //Field offset: 0x90
		private GameObject m_DragObject; //Field offset: 0x98
		private Vector2 m_PressPosition; //Field offset: 0xA0
		private float m_ClickTime; //Field offset: 0xA8
		private int m_ClickCount; //Field offset: 0xAC
		private bool m_Dragging; //Field offset: 0xB0
		private bool m_ClickedOnSameGameObject; //Field offset: 0xB1
		private bool m_IgnoreNextClick; //Field offset: 0xB2

		public bool clickedOnSameGameObject
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool ignoreNextClick
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool isPressed
		{
			 get { } //Length: 8
			 set { } //Length: 84
		}

		public float pressTime
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool wasPressedThisFrame
		{
			 get { } //Length: 16
		}

		public bool wasReleasedThisFrame
		{
			 get { } //Length: 20
		}

		public void CopyPressStateFrom(PointerEventData eventData) { }

		public void CopyPressStateTo(PointerEventData eventData) { }

		public bool get_clickedOnSameGameObject() { }

		public bool get_ignoreNextClick() { }

		public bool get_isPressed() { }

		public float get_pressTime() { }

		public bool get_wasPressedThisFrame() { }

		public bool get_wasReleasedThisFrame() { }

		public void OnEndFrame() { }

		public void set_clickedOnSameGameObject(bool value) { }

		public void set_ignoreNextClick(bool value) { }

		public void set_isPressed(bool value) { }

		public void set_pressTime(float value) { }

	}

	private struct RaycastHitData
	{
		[CompilerGenerated]
		private readonly Graphic <graphic>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly Vector3 <worldHitPosition>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		private readonly Vector2 <screenPosition>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		private readonly float <distance>k__BackingField; //Field offset: 0x1C

		public float distance
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public Graphic graphic
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public Vector2 screenPosition
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public Vector3 worldHitPosition
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 12
		}

		public RaycastHitData(Graphic graphic, Vector3 worldHitPosition, Vector2 screenPosition, float distance) { }

		[CompilerGenerated]
		[IsReadOnly]
		public float get_distance() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Graphic get_graphic() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Vector2 get_screenPosition() { }

		[CompilerGenerated]
		[IsReadOnly]
		public Vector3 get_worldHitPosition() { }

	}

	internal static InlinedArray<TrackedDeviceRaycaster> s_Instances; //Field offset: 0x0
	private static readonly List<RaycastHitData> s_SortedGraphics; //Field offset: 0x18
	private List<RaycastHitData> m_RaycastResultsCache; //Field offset: 0x28
	[FormerlySerializedAs("ignoreReversedGraphics")]
	[SerializeField]
	private bool m_IgnoreReversedGraphics; //Field offset: 0x30
	[FormerlySerializedAs("checkFor2DOcclusion")]
	[SerializeField]
	private bool m_CheckFor2DOcclusion; //Field offset: 0x31
	[FormerlySerializedAs("checkFor3DOcclusion")]
	[SerializeField]
	private bool m_CheckFor3DOcclusion; //Field offset: 0x32
	[SerializeField]
	[Tooltip("Maximum distance (in 3D world space) that rays are traced to find a hit.")]
	private float m_MaxDistance; //Field offset: 0x34
	[SerializeField]
	private LayerMask m_BlockingMask; //Field offset: 0x38
	private Canvas m_Canvas; //Field offset: 0x40

	public LayerMask blockingMask
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private Canvas canvas
	{
		 get { } //Length: 160
	}

	public bool checkFor2DOcclusion
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool checkFor3DOcclusion
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override Camera eventCamera
	{
		 get { } //Length: 148
	}

	public bool ignoreReversedGraphics
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float maxDistance
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	private static TrackedDeviceRaycaster() { }

	public TrackedDeviceRaycaster() { }

	public LayerMask get_blockingMask() { }

	private Canvas get_canvas() { }

	public bool get_checkFor2DOcclusion() { }

	public bool get_checkFor3DOcclusion() { }

	public override Camera get_eventCamera() { }

	public bool get_ignoreReversedGraphics() { }

	public float get_maxDistance() { }

	protected override void OnDisable() { }

	protected override void OnEnable() { }

	internal void PerformRaycast(ExtendedPointerEventData eventData, List<RaycastResult> resultAppendList) { }

	public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	private static bool RayIntersectsRectTransform(RectTransform transform, Ray ray, out Vector3 worldPosition, out float distance) { }

	public void set_blockingMask(LayerMask value) { }

	public void set_checkFor2DOcclusion(bool value) { }

	public void set_checkFor3DOcclusion(bool value) { }

	public void set_ignoreReversedGraphics(bool value) { }

	public void set_maxDistance(float value) { }

	private void SortedRaycastGraphics(Canvas canvas, Ray ray, List<RaycastHitData> results) { }

}

