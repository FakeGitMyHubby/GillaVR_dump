namespace UnityEngine.InputSystem.UI;

public class ExtendedPointerEventData : PointerEventData
{
	[CompilerGenerated]
	private InputControl <control>k__BackingField; //Field offset: 0x1C0
	[CompilerGenerated]
	private InputDevice <device>k__BackingField; //Field offset: 0x1C8
	[CompilerGenerated]
	private int <touchId>k__BackingField; //Field offset: 0x1D0
	[CompilerGenerated]
	private UIPointerType <pointerType>k__BackingField; //Field offset: 0x1D4
	[CompilerGenerated]
	private int <uiToolkitPointerId>k__BackingField; //Field offset: 0x1D8
	[CompilerGenerated]
	private Vector3 <trackedDevicePosition>k__BackingField; //Field offset: 0x1DC
	[CompilerGenerated]
	private Quaternion <trackedDeviceOrientation>k__BackingField; //Field offset: 0x1E8

	public InputControl control
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public InputDevice device
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public UIPointerType pointerType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public int touchId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public Quaternion trackedDeviceOrientation
	{
		[CompilerGenerated]
		 get { } //Length: 20
		[CompilerGenerated]
		 set { } //Length: 20
	}

	public Vector3 trackedDevicePosition
	{
		[CompilerGenerated]
		 get { } //Length: 16
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public int uiToolkitPointerId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ExtendedPointerEventData(EventSystem eventSystem) { }

	[CompilerGenerated]
	public InputControl get_control() { }

	[CompilerGenerated]
	public InputDevice get_device() { }

	[CompilerGenerated]
	public UIPointerType get_pointerType() { }

	[CompilerGenerated]
	public int get_touchId() { }

	[CompilerGenerated]
	public Quaternion get_trackedDeviceOrientation() { }

	[CompilerGenerated]
	public Vector3 get_trackedDevicePosition() { }

	[CompilerGenerated]
	public int get_uiToolkitPointerId() { }

	private static int GetPenPointerId(Pen pen) { }

	private static int GetTouchPointerId(TouchControl touchControl) { }

	internal static int MakePointerIdForTouch(int deviceId, int touchId) { }

	internal void ReadDeviceState() { }

	[CompilerGenerated]
	public void set_control(InputControl value) { }

	[CompilerGenerated]
	public void set_device(InputDevice value) { }

	[CompilerGenerated]
	public void set_pointerType(UIPointerType value) { }

	[CompilerGenerated]
	public void set_touchId(int value) { }

	[CompilerGenerated]
	public void set_trackedDeviceOrientation(Quaternion value) { }

	[CompilerGenerated]
	public void set_trackedDevicePosition(Vector3 value) { }

	[CompilerGenerated]
	public void set_uiToolkitPointerId(int value) { }

	public override string ToString() { }

	internal static int TouchIdFromPointerId(int pointerId) { }

}

