namespace UnityEngine.InputSystem.UI;

public class ExtendedPointerEventData : PointerEventData
{
	private InputControl <control>k__BackingField; //Field offset: 0x1C0
	private InputDevice <device>k__BackingField; //Field offset: 0x1C8
	private int <touchId>k__BackingField; //Field offset: 0x1D0
	private UIPointerType <pointerType>k__BackingField; //Field offset: 0x1D4
	private int <uiToolkitPointerId>k__BackingField; //Field offset: 0x1D8
	private Vector3 <trackedDevicePosition>k__BackingField; //Field offset: 0x1DC
	private Quaternion <trackedDeviceOrientation>k__BackingField; //Field offset: 0x1E8

	public InputControl control
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public InputDevice device
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public UIPointerType pointerType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int touchId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Quaternion trackedDeviceOrientation
	{
		 get { } //Length: 20
		 set { } //Length: 20
	}

	public Vector3 trackedDevicePosition
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public int uiToolkitPointerId
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public ExtendedPointerEventData(EventSystem eventSystem) { }

	public InputControl get_control() { }

	public InputDevice get_device() { }

	public UIPointerType get_pointerType() { }

	public int get_touchId() { }

	public Quaternion get_trackedDeviceOrientation() { }

	public Vector3 get_trackedDevicePosition() { }

	public int get_uiToolkitPointerId() { }

	private static int GetPenPointerId(Pen pen) { }

	private static int GetTouchPointerId(TouchControl touchControl) { }

	internal static int MakePointerIdForTouch(int deviceId, int touchId) { }

	internal void ReadDeviceState() { }

	public void set_control(InputControl value) { }

	public void set_device(InputDevice value) { }

	public void set_pointerType(UIPointerType value) { }

	public void set_touchId(int value) { }

	public void set_trackedDeviceOrientation(Quaternion value) { }

	public void set_trackedDevicePosition(Vector3 value) { }

	public void set_uiToolkitPointerId(int value) { }

	public override string ToString() { }

	internal static int TouchIdFromPointerId(int pointerId) { }

}

