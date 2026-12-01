namespace UnityEngine.XR.WindowsMR.Input;

public class HololensHand : XRController
{
	private Vector3Control <deviceVelocity>k__BackingField; //Field offset: 0x1A8
	private ButtonControl <airTap>k__BackingField; //Field offset: 0x1B0
	private AxisControl <sourceLossRisk>k__BackingField; //Field offset: 0x1B8
	private Vector3Control <sourceLossMitigationDirection>k__BackingField; //Field offset: 0x1C0

	public ButtonControl airTap
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control deviceVelocity
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public Vector3Control sourceLossMitigationDirection
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public AxisControl sourceLossRisk
	{
		 get { } //Length: 8
		protected set { } //Length: 16
	}

	public HololensHand() { }

	protected override void FinishSetup() { }

	public ButtonControl get_airTap() { }

	public Vector3Control get_deviceVelocity() { }

	public Vector3Control get_sourceLossMitigationDirection() { }

	public AxisControl get_sourceLossRisk() { }

	protected void set_airTap(ButtonControl value) { }

	protected void set_deviceVelocity(Vector3Control value) { }

	protected void set_sourceLossMitigationDirection(Vector3Control value) { }

	protected void set_sourceLossRisk(AxisControl value) { }

}

