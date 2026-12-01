namespace UnityEngine.InputSystem.Controls;

public class Vector3Control
{
	private AxisControl <x>k__BackingField; //Field offset: 0x118
	private AxisControl <y>k__BackingField; //Field offset: 0x120
	private AxisControl <z>k__BackingField; //Field offset: 0x128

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

	public Vector3Control() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override float EvaluateMagnitude(void* statePtr) { }

	protected override void FinishSetup() { }

	public AxisControl get_x() { }

	public AxisControl get_y() { }

	public AxisControl get_z() { }

	public override Vector3 ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_x(AxisControl value) { }

	public void set_y(AxisControl value) { }

	public void set_z(AxisControl value) { }

	public override void WriteValueIntoState(Vector3 value, void* statePtr) { }

}

