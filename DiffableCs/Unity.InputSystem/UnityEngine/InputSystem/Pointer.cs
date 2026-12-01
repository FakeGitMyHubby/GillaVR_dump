namespace UnityEngine.InputSystem;

public class Pointer : InputDevice, T
{
	private static Pointer <current>k__BackingField; //Field offset: 0x0
	private Vector2Control <position>k__BackingField; //Field offset: 0x188
	private DeltaControl <delta>k__BackingField; //Field offset: 0x190
	private Vector2Control <radius>k__BackingField; //Field offset: 0x198
	private AxisControl <pressure>k__BackingField; //Field offset: 0x1A0
	private ButtonControl <press>k__BackingField; //Field offset: 0x1A8
	private IntegerControl <displayIndex>k__BackingField; //Field offset: 0x1B0

	public static Pointer current
	{
		 get { } //Length: 72
		internal set { } //Length: 88
	}

	public DeltaControl delta
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public IntegerControl displayIndex
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control position
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl press
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl pressure
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control radius
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Pointer() { }

	protected override void FinishSetup() { }

	public static Pointer get_current() { }

	public DeltaControl get_delta() { }

	public IntegerControl get_displayIndex() { }

	public Vector2Control get_position() { }

	public ButtonControl get_press() { }

	public AxisControl get_pressure() { }

	public Vector2Control get_radius() { }

	public override void MakeCurrent() { }

	protected void OnNextUpdate() { }

	protected override void OnRemoved() { }

	protected void OnStateEvent(InputEventPtr eventPtr) { }

	internal static void set_current(Pointer value) { }

	protected void set_delta(DeltaControl value) { }

	protected void set_displayIndex(IntegerControl value) { }

	protected void set_position(Vector2Control value) { }

	protected void set_press(ButtonControl value) { }

	protected void set_pressure(AxisControl value) { }

	protected void set_radius(Vector2Control value) { }

	private bool UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.GetStateOffsetForEvent(InputControl control, InputEventPtr eventPtr, ref uint offset) { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnNextUpdate() { }

	private void UnityEngine.InputSystem.LowLevel.IInputStateCallbackReceiver.OnStateEvent(InputEventPtr eventPtr) { }

}

