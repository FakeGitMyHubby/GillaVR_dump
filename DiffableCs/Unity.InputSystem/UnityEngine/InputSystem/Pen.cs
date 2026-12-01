namespace UnityEngine.InputSystem;

public class Pen : Pointer
{
	private static Pen <current>k__BackingField; //Field offset: 0x0
	private ButtonControl <tip>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <eraser>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <firstBarrelButton>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <secondBarrelButton>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <thirdBarrelButton>k__BackingField; //Field offset: 0x1D8
	private ButtonControl <fourthBarrelButton>k__BackingField; //Field offset: 0x1E0
	private ButtonControl <inRange>k__BackingField; //Field offset: 0x1E8
	private Vector2Control <tilt>k__BackingField; //Field offset: 0x1F0
	private AxisControl <twist>k__BackingField; //Field offset: 0x1F8

	public static Pen current
	{
		 get { } //Length: 72
		internal set { } //Length: 88
	}

	public ButtonControl eraser
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl firstBarrelButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl fourthBarrelButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl inRange
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl Item
	{
		 get { } //Length: 272
	}

	public ButtonControl secondBarrelButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl thirdBarrelButton
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector2Control tilt
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl tip
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl twist
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Pen() { }

	protected override void FinishSetup() { }

	public static Pen get_current() { }

	public ButtonControl get_eraser() { }

	public ButtonControl get_firstBarrelButton() { }

	public ButtonControl get_fourthBarrelButton() { }

	public ButtonControl get_inRange() { }

	public ButtonControl get_Item(PenButton button) { }

	public ButtonControl get_secondBarrelButton() { }

	public ButtonControl get_thirdBarrelButton() { }

	public Vector2Control get_tilt() { }

	public ButtonControl get_tip() { }

	public AxisControl get_twist() { }

	public override void MakeCurrent() { }

	protected override void OnRemoved() { }

	internal static void set_current(Pen value) { }

	protected void set_eraser(ButtonControl value) { }

	protected void set_firstBarrelButton(ButtonControl value) { }

	protected void set_fourthBarrelButton(ButtonControl value) { }

	protected void set_inRange(ButtonControl value) { }

	protected void set_secondBarrelButton(ButtonControl value) { }

	protected void set_thirdBarrelButton(ButtonControl value) { }

	protected void set_tilt(Vector2Control value) { }

	protected void set_tip(ButtonControl value) { }

	protected void set_twist(AxisControl value) { }

}

