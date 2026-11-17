namespace UnityEngine.InputSystem.Controls;

public class Vector3Control
{
	[CompilerGenerated]
	private AxisControl <x>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private AxisControl <y>k__BackingField; //Field offset: 0x120
	[CompilerGenerated]
	private AxisControl <z>k__BackingField; //Field offset: 0x128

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

	[InputControl(offset = 8, displayName = "Z")]
	public AxisControl z
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public Vector3Control() { }

	protected override FourCC CalculateOptimizedControlDataType() { }

	public override float EvaluateMagnitude(void* statePtr) { }

	protected override void FinishSetup() { }

	[CompilerGenerated]
	public AxisControl get_x() { }

	[CompilerGenerated]
	public AxisControl get_y() { }

	[CompilerGenerated]
	public AxisControl get_z() { }

	public override Vector3 ReadUnprocessedValueFromState(void* statePtr) { }

	[CompilerGenerated]
	public void set_x(AxisControl value) { }

	[CompilerGenerated]
	public void set_y(AxisControl value) { }

	[CompilerGenerated]
	public void set_z(AxisControl value) { }

	public override void WriteValueIntoState(Vector3 value, void* statePtr) { }

}

