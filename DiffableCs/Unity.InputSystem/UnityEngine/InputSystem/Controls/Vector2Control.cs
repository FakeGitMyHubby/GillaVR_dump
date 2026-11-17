namespace UnityEngine.InputSystem.Controls;

public class Vector2Control
{
	[CompilerGenerated]
	private AxisControl <x>k__BackingField; //Field offset: 0x110
	[CompilerGenerated]
	private AxisControl <y>k__BackingField; //Field offset: 0x118

	[InputControl(offset = 0, displayName = "X")]
	public AxisControl x
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	[InputControl(offset = 4, displayName = "Y")]
	public AxisControl y
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector2Control() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override float EvaluateMagnitude(void* statePtr) { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public AxisControl get_x() { }

	[CompilerGenerated]
	public AxisControl get_y() { }

	public override Vector2 ReadUnprocessedValueFromState(void* statePtr) { }

	[CompilerGenerated]
	public void set_x(AxisControl value) { }

	[CompilerGenerated]
	public void set_y(AxisControl value) { }

	public override void WriteValueIntoState(Vector2 value, void* statePtr) { }

}

