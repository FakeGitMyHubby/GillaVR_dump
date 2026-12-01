namespace UnityEngine.EventSystems;

public class PointerEventData : BaseEventData
{
	private sealed class <>c__DisplayClass38_0
	{
		public UIToolkitInteroperabilityBridge <>4__this; //Field offset: 0x10
		public IRuntimePanel panel; //Field offset: 0x18

		public <>c__DisplayClass38_0() { }

		internal void <CreatePanelGameObject>b__0() { }

	}

	public enum InputButton : int
	{
		Left = null,
		Right = null,
		Middle = null,
	}

	private GameObject <pointerEnter>k__BackingField; //Field offset: 0x20
	private GameObject m_PointerPress; //Field offset: 0x28
	private GameObject <lastPress>k__BackingField; //Field offset: 0x30
	private GameObject <rawPointerPress>k__BackingField; //Field offset: 0x38
	private GameObject <pointerDrag>k__BackingField; //Field offset: 0x40
	private GameObject <pointerClick>k__BackingField; //Field offset: 0x48
	private RaycastResult <pointerCurrentRaycast>k__BackingField; //Field offset: 0x50
	private RaycastResult <pointerPressRaycast>k__BackingField; //Field offset: 0xC0
	public List<GameObject> hovered; //Field offset: 0x130
	private bool <eligibleForClick>k__BackingField; //Field offset: 0x138
	private int <displayIndex>k__BackingField; //Field offset: 0x13C
	private int <pointerId>k__BackingField; //Field offset: 0x140
	private Vector2 <position>k__BackingField; //Field offset: 0x144
	private Vector2 <delta>k__BackingField; //Field offset: 0x14C
	private Vector2 <pressPosition>k__BackingField; //Field offset: 0x154
	private Vector3 <worldPosition>k__BackingField; //Field offset: 0x15C
	private Vector3 <worldNormal>k__BackingField; //Field offset: 0x168
	private float <clickTime>k__BackingField; //Field offset: 0x174
	private int <clickCount>k__BackingField; //Field offset: 0x178
	private Vector2 <scrollDelta>k__BackingField; //Field offset: 0x17C
	private bool <useDragThreshold>k__BackingField; //Field offset: 0x184
	private bool <dragging>k__BackingField; //Field offset: 0x185
	private InputButton <button>k__BackingField; //Field offset: 0x188
	private float <pressure>k__BackingField; //Field offset: 0x18C
	private float <tangentialPressure>k__BackingField; //Field offset: 0x190
	private float <altitudeAngle>k__BackingField; //Field offset: 0x194
	private float <azimuthAngle>k__BackingField; //Field offset: 0x198
	private float <twist>k__BackingField; //Field offset: 0x19C
	private Vector2 <tilt>k__BackingField; //Field offset: 0x1A0
	private PenStatus <penStatus>k__BackingField; //Field offset: 0x1A8
	private Vector2 <radius>k__BackingField; //Field offset: 0x1AC
	private Vector2 <radiusVariance>k__BackingField; //Field offset: 0x1B4
	private bool <fullyExited>k__BackingField; //Field offset: 0x1BC
	private bool <reentered>k__BackingField; //Field offset: 0x1BD

	public float altitudeAngle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float azimuthAngle
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputButton button
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int clickCount
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float clickTime
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 delta
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public int displayIndex
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool dragging
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool eligibleForClick
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Camera enterEventCamera
	{
		 get { } //Length: 144
	}

	public bool fullyExited
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GameObject lastPress
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public PenStatus penStatus
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GameObject pointerClick
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public RaycastResult pointerCurrentRaycast
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public GameObject pointerDrag
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GameObject pointerEnter
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int pointerId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public GameObject pointerPress
	{
		 get { } //Length: 8
		 set { } //Length: 164
	}

	public RaycastResult pointerPressRaycast
	{
		 get { } //Length: 16
		 set { } //Length: 36
	}

	public Vector2 position
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Camera pressEventCamera
	{
		 get { } //Length: 144
	}

	public Vector2 pressPosition
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float pressure
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 radius
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public Vector2 radiusVariance
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public GameObject rawPointerPress
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool reentered
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 scrollDelta
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float tangentialPressure
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector2 tilt
	{
		 get { } //Length: 12
		 set { } //Length: 12
	}

	public float twist
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool useDragThreshold
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Vector3 worldNormal
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public Vector3 worldPosition
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public PointerEventData(EventSystem eventSystem) { }

	public float get_altitudeAngle() { }

	public float get_azimuthAngle() { }

	public InputButton get_button() { }

	public int get_clickCount() { }

	public float get_clickTime() { }

	public Vector2 get_delta() { }

	public int get_displayIndex() { }

	public bool get_dragging() { }

	public bool get_eligibleForClick() { }

	public Camera get_enterEventCamera() { }

	public bool get_fullyExited() { }

	public GameObject get_lastPress() { }

	public PenStatus get_penStatus() { }

	public GameObject get_pointerClick() { }

	public RaycastResult get_pointerCurrentRaycast() { }

	public GameObject get_pointerDrag() { }

	public GameObject get_pointerEnter() { }

	public int get_pointerId() { }

	public GameObject get_pointerPress() { }

	public RaycastResult get_pointerPressRaycast() { }

	public Vector2 get_position() { }

	public Camera get_pressEventCamera() { }

	public Vector2 get_pressPosition() { }

	public float get_pressure() { }

	public Vector2 get_radius() { }

	public Vector2 get_radiusVariance() { }

	public GameObject get_rawPointerPress() { }

	public bool get_reentered() { }

	public Vector2 get_scrollDelta() { }

	public float get_tangentialPressure() { }

	public Vector2 get_tilt() { }

	public float get_twist() { }

	public bool get_useDragThreshold() { }

	public Vector3 get_worldNormal() { }

	public Vector3 get_worldPosition() { }

	public bool IsPointerMoving() { }

	public bool IsScrolling() { }

	public void set_altitudeAngle(float value) { }

	public void set_azimuthAngle(float value) { }

	public void set_button(InputButton value) { }

	public void set_clickCount(int value) { }

	public void set_clickTime(float value) { }

	public void set_delta(Vector2 value) { }

	public void set_displayIndex(int value) { }

	public void set_dragging(bool value) { }

	public void set_eligibleForClick(bool value) { }

	public void set_fullyExited(bool value) { }

	private void set_lastPress(GameObject value) { }

	public void set_penStatus(PenStatus value) { }

	public void set_pointerClick(GameObject value) { }

	public void set_pointerCurrentRaycast(RaycastResult value) { }

	public void set_pointerDrag(GameObject value) { }

	public void set_pointerEnter(GameObject value) { }

	public void set_pointerId(int value) { }

	public void set_pointerPress(GameObject value) { }

	public void set_pointerPressRaycast(RaycastResult value) { }

	public void set_position(Vector2 value) { }

	public void set_pressPosition(Vector2 value) { }

	public void set_pressure(float value) { }

	public void set_radius(Vector2 value) { }

	public void set_radiusVariance(Vector2 value) { }

	public void set_rawPointerPress(GameObject value) { }

	public void set_reentered(bool value) { }

	public void set_scrollDelta(Vector2 value) { }

	public void set_tangentialPressure(float value) { }

	public void set_tilt(Vector2 value) { }

	public void set_twist(float value) { }

	public void set_useDragThreshold(bool value) { }

	public void set_worldNormal(Vector3 value) { }

	public void set_worldPosition(Vector3 value) { }

	public override string ToString() { }

}

