namespace UnityEngine.InputSystem.Controls;

public class DeltaControl : Vector2Control
{
	private AxisControl <up>k__BackingField; //Field offset: 0x120
	private AxisControl <down>k__BackingField; //Field offset: 0x128
	private AxisControl <left>k__BackingField; //Field offset: 0x130
	private AxisControl <right>k__BackingField; //Field offset: 0x138

	public AxisControl down
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl left
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl right
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public AxisControl up
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DeltaControl() { }

	protected override void FinishSetup() { }

	public AxisControl get_down() { }

	public AxisControl get_left() { }

	public AxisControl get_right() { }

	public AxisControl get_up() { }

	public void set_down(AxisControl value) { }

	public void set_left(AxisControl value) { }

	public void set_right(AxisControl value) { }

	public void set_up(AxisControl value) { }

}

