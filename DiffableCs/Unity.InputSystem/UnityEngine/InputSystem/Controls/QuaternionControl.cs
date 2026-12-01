namespace UnityEngine.InputSystem.Controls;

public class QuaternionControl
{
	private AxisControl <x>k__BackingField; //Field offset: 0x120
	private AxisControl <y>k__BackingField; //Field offset: 0x128
	private AxisControl <z>k__BackingField; //Field offset: 0x130
	private AxisControl <w>k__BackingField; //Field offset: 0x138

	public AxisControl w
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl x
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl y
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl z
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public QuaternionControl() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	protected override void FinishSetup() { }

	public AxisControl get_w() { }

	public AxisControl get_x() { }

	public AxisControl get_y() { }

	public AxisControl get_z() { }

	public override Quaternion ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_w(AxisControl value) { }

	public void set_x(AxisControl value) { }

	public void set_y(AxisControl value) { }

	public void set_z(AxisControl value) { }

	public override void WriteValueIntoState(Quaternion value, void* statePtr) { }

}

