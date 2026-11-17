namespace UnityEngine.InputSystem.UI;

internal struct PointerModel
{
	public enum CursorLockBehavior : int
	{
		OutsideScreen = null,
		ScreenCenter = null,
	}

	public bool changedThisFrame; //Field offset: 0x0
	public ButtonState leftButton; //Field offset: 0x8
	public ButtonState rightButton; //Field offset: 0xC0
	public ButtonState middleButton; //Field offset: 0x178
	public ExtendedPointerEventData eventData; //Field offset: 0x230
	private Vector2 m_ScreenPosition; //Field offset: 0x238
	private Vector2 m_ScrollDelta; //Field offset: 0x240
	private Vector3 m_WorldPosition; //Field offset: 0x248
	private Quaternion m_WorldOrientation; //Field offset: 0x254
	private float m_Pressure; //Field offset: 0x264
	private float m_AzimuthAngle; //Field offset: 0x268
	private float m_AltitudeAngle; //Field offset: 0x26C
	private float m_Twist; //Field offset: 0x270
	private Vector2 m_Radius; //Field offset: 0x274

	public float altitudeAngle
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public float azimuthAngle
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public UIPointerType pointerType
	{
		 get { } //Length: 24
	}

	public float pressure
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Vector2 radius
	{
		 get { } //Length: 12
		 set { } //Length: 64
	}

	public Vector2 screenPosition
	{
		 get { } //Length: 12
		 set { } //Length: 64
	}

	public Vector2 scrollDelta
	{
		 get { } //Length: 12
		 set { } //Length: 64
	}

	public float twist
	{
		 get { } //Length: 8
		 set { } //Length: 32
	}

	public Quaternion worldOrientation
	{
		 get { } //Length: 20
		 set { } //Length: 88
	}

	public Vector3 worldPosition
	{
		 get { } //Length: 16
		 set { } //Length: 84
	}

	public PointerModel(ExtendedPointerEventData eventData) { }

	public void CopyTouchOrPenStateFrom(PointerEventData eventData) { }

	public float get_altitudeAngle() { }

	public float get_azimuthAngle() { }

	public UIPointerType get_pointerType() { }

	public float get_pressure() { }

	public Vector2 get_radius() { }

	public Vector2 get_screenPosition() { }

	public Vector2 get_scrollDelta() { }

	public float get_twist() { }

	public Quaternion get_worldOrientation() { }

	public Vector3 get_worldPosition() { }

	public void OnFrameFinished() { }

	public void set_altitudeAngle(float value) { }

	public void set_azimuthAngle(float value) { }

	public void set_pressure(float value) { }

	public void set_radius(Vector2 value) { }

	public void set_screenPosition(Vector2 value) { }

	public void set_scrollDelta(Vector2 value) { }

	public void set_twist(float value) { }

	public void set_worldOrientation(Quaternion value) { }

	public void set_worldPosition(Vector3 value) { }

}

