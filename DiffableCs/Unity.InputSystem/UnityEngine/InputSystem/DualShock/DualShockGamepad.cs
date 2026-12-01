namespace UnityEngine.InputSystem.DualShock;

public class DualShockGamepad : Gamepad, IEventWithResult<TResult>, T, IGrouping<TKey, TElement>
{
	private static DualShockGamepad <current>k__BackingField; //Field offset: 0x0
	private ButtonControl <touchpadButton>k__BackingField; //Field offset: 0x208
	private ButtonControl <optionsButton>k__BackingField; //Field offset: 0x210
	private ButtonControl <shareButton>k__BackingField; //Field offset: 0x218
	private ButtonControl <L1>k__BackingField; //Field offset: 0x220
	private ButtonControl <R1>k__BackingField; //Field offset: 0x228
	private ButtonControl <L2>k__BackingField; //Field offset: 0x230
	private ButtonControl <R2>k__BackingField; //Field offset: 0x238
	private ButtonControl <L3>k__BackingField; //Field offset: 0x240
	private ButtonControl <R3>k__BackingField; //Field offset: 0x248
	private HIDDeviceDescriptor <hidDescriptor>k__BackingField; //Field offset: 0x250

	public static DualShockGamepad current
	{
		 get { } //Length: 72
		private set { } //Length: 88
	}

	internal HIDDeviceDescriptor hidDescriptor
	{
		 get { } //Length: 20
		private set { } //Length: 36
	}

	public ButtonControl L1
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl L2
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl L3
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl optionsButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl R1
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl R2
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl R3
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl shareButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl touchpadButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public DualShockGamepad() { }

	protected override void FinishSetup() { }

	public static DualShockGamepad get_current() { }

	internal HIDDeviceDescriptor get_hidDescriptor() { }

	public ButtonControl get_L1() { }

	public ButtonControl get_L2() { }

	public ButtonControl get_L3() { }

	public ButtonControl get_optionsButton() { }

	public ButtonControl get_R1() { }

	public ButtonControl get_R2() { }

	public ButtonControl get_R3() { }

	public ButtonControl get_shareButton() { }

	public ButtonControl get_touchpadButton() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	private static void set_current(DualShockGamepad value) { }

	private void set_hidDescriptor(HIDDeviceDescriptor value) { }

	protected void set_L1(ButtonControl value) { }

	protected void set_L2(ButtonControl value) { }

	protected void set_L3(ButtonControl value) { }

	protected void set_optionsButton(ButtonControl value) { }

	protected void set_R1(ButtonControl value) { }

	protected void set_R2(ButtonControl value) { }

	protected void set_R3(ButtonControl value) { }

	protected void set_shareButton(ButtonControl value) { }

	protected void set_touchpadButton(ButtonControl value) { }

	public virtual void SetLightBarColor(Color color) { }

}

