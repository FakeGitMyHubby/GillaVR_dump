namespace UnityEngine.InputSystem.Controls;

public class Vector2Control
{
	private AxisControl <x>k__BackingField; //Field offset: 0x110
	private AxisControl <y>k__BackingField; //Field offset: 0x118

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

	public Vector2Control() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override float EvaluateMagnitude(void* statePtr) { }

	protected override void FinishSetup() { }

	public AxisControl get_x() { }

	public AxisControl get_y() { }

	public override Vector2 ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_x(AxisControl value) { }

	public void set_y(AxisControl value) { }

	public override void WriteValueIntoState(Vector2 value, void* statePtr) { }

}

