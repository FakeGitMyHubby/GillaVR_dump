namespace UnityEngine.InputSystem;

public class Gamepad : InputDevice, IEquatable<Size>, T
{
	private static Gamepad <current>k__BackingField; //Field offset: 0x0
	private static int s_GamepadCount; //Field offset: 0x8
	private static Gamepad[] s_Gamepads; //Field offset: 0x10
	private ButtonControl <buttonWest>k__BackingField; //Field offset: 0x188
	private ButtonControl <buttonNorth>k__BackingField; //Field offset: 0x190
	private ButtonControl <buttonSouth>k__BackingField; //Field offset: 0x198
	private ButtonControl <buttonEast>k__BackingField; //Field offset: 0x1A0
	private ButtonControl <leftStickButton>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <rightStickButton>k__BackingField; //Field offset: 0x1B0
	private ButtonControl <startButton>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <selectButton>k__BackingField; //Field offset: 0x1C0
	private DpadControl <dpad>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <leftShoulder>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <rightShoulder>k__BackingField; //Field offset: 0x1D8
	private StickControl <leftStick>k__BackingField; //Field offset: 0x1E0
	private StickControl <rightStick>k__BackingField; //Field offset: 0x1E8
	private ButtonControl <leftTrigger>k__BackingField; //Field offset: 0x1F0
	private ButtonControl <rightTrigger>k__BackingField; //Field offset: 0x1F8
	private DualMotorRumble m_Rumble; //Field offset: 0x200

	public ButtonControl aButton
	{
		 get { } //Length: 8
	}

	public static ReadOnlyArray<Gamepad> all
	{
		 get { } //Length: 128
	}

	public ButtonControl bButton
	{
		 get { } //Length: 8
	}

	public ButtonControl buttonEast
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl buttonNorth
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl buttonSouth
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl buttonWest
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl circleButton
	{
		 get { } //Length: 8
	}

	public ButtonControl crossButton
	{
		 get { } //Length: 8
	}

	public static Gamepad current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	public DpadControl dpad
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl Item
	{
		 get { } //Length: 356
	}

	public ButtonControl leftShoulder
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public StickControl leftStick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl leftStickButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl leftTrigger
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl rightShoulder
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public StickControl rightStick
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl rightStickButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl rightTrigger
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl selectButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl squareButton
	{
		 get { } //Length: 8
	}

	public ButtonControl startButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl triangleButton
	{
		 get { } //Length: 8
	}

	public ButtonControl xButton
	{
		 get { } //Length: 8
	}

	public ButtonControl yButton
	{
		 get { } //Length: 8
	}

	public Gamepad() { }

	protected override void FinishSetup() { }

	public ButtonControl get_aButton() { }

	public static ReadOnlyArray<Gamepad> get_all() { }

	public ButtonControl get_bButton() { }

	public ButtonControl get_buttonEast() { }

	public ButtonControl get_buttonNorth() { }

	public ButtonControl get_buttonSouth() { }

	public ButtonControl get_buttonWest() { }

	public ButtonControl get_circleButton() { }

	public ButtonControl get_crossButton() { }

	public static Gamepad get_current() { }

	public DpadControl get_dpad() { }

	public ButtonControl get_Item(GamepadButton button) { }

	public ButtonControl get_leftShoulder() { }

	public StickControl get_leftStick() { }

	public ButtonControl get_leftStickButton() { }

	public ButtonControl get_leftTrigger() { }

	public ButtonControl get_rightShoulder() { }

	public StickControl get_rightStick() { }

	public ButtonControl get_rightStickButton() { }

	public ButtonControl get_rightTrigger() { }

	public ButtonControl get_selectButton() { }

	public ButtonControl get_squareButton() { }

	public ButtonControl get_startButton() { }

	public ButtonControl get_triangleButton() { }

	public ButtonControl get_xButton() { }

	public ButtonControl get_yButton() { }

	public override void MakeCurrent() { }

	protected override void OnAdded() { }

	protected override void OnRemoved() { }

	public virtual void PauseHaptics() { }

	public virtual void ResetHaptics() { }

	public virtual void ResumeHaptics() { }

	protected void set_buttonEast(ButtonControl value) { }

	protected void set_buttonNorth(ButtonControl value) { }

	protected void set_buttonSouth(ButtonControl value) { }

	protected void set_buttonWest(ButtonControl value) { }

	private static void set_current(Gamepad value) { }

	protected void set_dpad(DpadControl value) { }

	protected void set_leftShoulder(ButtonControl value) { }

	protected void set_leftStick(StickControl value) { }

	protected void set_leftStickButton(ButtonControl value) { }

	protected void set_leftTrigger(ButtonControl value) { }

	protected void set_rightShoulder(ButtonControl value) { }

	protected void set_rightStick(StickControl value) { }

	protected void set_rightStickButton(ButtonControl value) { }

	protected void set_rightTrigger(ButtonControl value) { }

	protected void set_selectButton(ButtonControl value) { }

	protected void set_startButton(ButtonControl value) { }

	public virtual void SetMotorSpeeds(float lowFrequency, float highFrequency) { }

}

