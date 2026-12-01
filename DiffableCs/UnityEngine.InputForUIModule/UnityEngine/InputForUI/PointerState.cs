namespace UnityEngine.InputForUI;

internal struct PointerState
{
	private static readonly DiscreteTime kClickDelay; //Field offset: 0x0
	private Button <LastPressedButton>k__BackingField; //Field offset: 0x0
	private ButtonsState _buttonsState; //Field offset: 0x4
	private DiscreteTime <NextPressTime>k__BackingField; //Field offset: 0x8
	private int <ClickCount>k__BackingField; //Field offset: 0x10
	private Vector2 <LastPosition>k__BackingField; //Field offset: 0x14
	private int <LastDisplayIndex>k__BackingField; //Field offset: 0x1C
	private bool <LastPositionValid>k__BackingField; //Field offset: 0x20

	public ButtonsState ButtonsState
	{
		 get { } //Length: 8
	}

	public int ClickCount
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public int LastDisplayIndex
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public Vector2 LastPosition
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool LastPositionValid
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Button LastPressedButton
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public DiscreteTime NextPressTime
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	private static PointerState() { }

	public ButtonsState get_ButtonsState() { }

	public int get_ClickCount() { }

	public int get_LastDisplayIndex() { }

	public Vector2 get_LastPosition() { }

	public bool get_LastPositionValid() { }

	public Button get_LastPressedButton() { }

	public DiscreteTime get_NextPressTime() { }

	public void OnButtonChange(DiscreteTime currentTime, Button button, bool previousState, bool newState) { }

	public void OnButtonDown(DiscreteTime currentTime, Button button) { }

	public void OnButtonUp(DiscreteTime currentTime, Button button) { }

	public void OnMove(DiscreteTime currentTime, Vector2 position, int displayIndex) { }

	public void Reset() { }

	private void set_ClickCount(int value) { }

	private void set_LastDisplayIndex(int value) { }

	private void set_LastPosition(Vector2 value) { }

	public void set_LastPositionValid(bool value) { }

	private void set_LastPressedButton(Button value) { }

	private void set_NextPressTime(DiscreteTime value) { }

}

