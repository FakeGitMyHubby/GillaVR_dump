namespace UnityEngine.InputSystem.Controls;

public class TouchControl
{
	private TouchPressControl <press>k__BackingField; //Field offset: 0x170
	private IntegerControl <displayIndex>k__BackingField; //Field offset: 0x178
	private IntegerControl <touchId>k__BackingField; //Field offset: 0x180
	private Vector2Control <position>k__BackingField; //Field offset: 0x188
	private DeltaControl <delta>k__BackingField; //Field offset: 0x190
	private AxisControl <pressure>k__BackingField; //Field offset: 0x198
	private Vector2Control <radius>k__BackingField; //Field offset: 0x1A0
	private TouchPhaseControl <phase>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <indirectTouch>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <tap>k__BackingField; //Field offset: 0x1B8
	private IntegerControl <tapCount>k__BackingField; //Field offset: 0x1C0
	private DoubleControl <startTime>k__BackingField; //Field offset: 0x1C8
	private Vector2Control <startPosition>k__BackingField; //Field offset: 0x1D0

	public DeltaControl delta
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public IntegerControl displayIndex
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public ButtonControl indirectTouch
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public bool isInProgress
	{
		 get { } //Length: 104
	}

	public TouchPhaseControl phase
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector2Control position
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public TouchPressControl press
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl pressure
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector2Control radius
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public Vector2Control startPosition
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DoubleControl startTime
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public ButtonControl tap
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public IntegerControl tapCount
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public IntegerControl touchId
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public TouchControl() { }

	protected override void FinishSetup() { }

	public DeltaControl get_delta() { }

	public IntegerControl get_displayIndex() { }

	public ButtonControl get_indirectTouch() { }

	public bool get_isInProgress() { }

	public TouchPhaseControl get_phase() { }

	public Vector2Control get_position() { }

	public TouchPressControl get_press() { }

	public AxisControl get_pressure() { }

	public Vector2Control get_radius() { }

	public Vector2Control get_startPosition() { }

	public DoubleControl get_startTime() { }

	public ButtonControl get_tap() { }

	public IntegerControl get_tapCount() { }

	public IntegerControl get_touchId() { }

	public override TouchState ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_delta(DeltaControl value) { }

	public void set_displayIndex(IntegerControl value) { }

	public void set_indirectTouch(ButtonControl value) { }

	public void set_phase(TouchPhaseControl value) { }

	public void set_position(Vector2Control value) { }

	public void set_press(TouchPressControl value) { }

	public void set_pressure(AxisControl value) { }

	public void set_radius(Vector2Control value) { }

	public void set_startPosition(Vector2Control value) { }

	public void set_startTime(DoubleControl value) { }

	public void set_tap(ButtonControl value) { }

	public void set_tapCount(IntegerControl value) { }

	public void set_touchId(IntegerControl value) { }

	public override void WriteValueIntoState(TouchState value, void* statePtr) { }

}

