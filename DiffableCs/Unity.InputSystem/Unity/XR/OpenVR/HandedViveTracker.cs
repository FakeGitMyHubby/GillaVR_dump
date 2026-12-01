namespace Unity.XR.OpenVR;

public class HandedViveTracker : ViveTracker
{
	private AxisControl <grip>k__BackingField; //Field offset: 0x1B8
	private ButtonControl <gripPressed>k__BackingField; //Field offset: 0x1C0
	private ButtonControl <primary>k__BackingField; //Field offset: 0x1C8
	private ButtonControl <trackpadPressed>k__BackingField; //Field offset: 0x1D0
	private ButtonControl <triggerPressed>k__BackingField; //Field offset: 0x1D8

	public AxisControl grip
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl gripPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl primary
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl trackpadPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public ButtonControl triggerPressed
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public HandedViveTracker() { }

	protected override void FinishSetup() { }

	public AxisControl get_grip() { }

	public ButtonControl get_gripPressed() { }

	public ButtonControl get_primary() { }

	public ButtonControl get_trackpadPressed() { }

	public ButtonControl get_triggerPressed() { }

	protected void set_grip(AxisControl value) { }

	protected void set_gripPressed(ButtonControl value) { }

	protected void set_primary(ButtonControl value) { }

	protected void set_trackpadPressed(ButtonControl value) { }

	protected void set_triggerPressed(ButtonControl value) { }

}

