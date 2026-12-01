namespace UnityEngine.InputSystem.Controls;

public class DpadControl : Vector2Control
{
	public class DpadAxisControl : AxisControl
	{
		private int <component>k__BackingField; //Field offset: 0x12C

		public int component
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public DpadAxisControl() { }

		protected override void FinishSetup() { }

		public int get_component() { }

		public override float ReadUnprocessedValueFromState(void* statePtr) { }

		public void set_component(int value) { }

	}

	public enum WriteMode : int
	{
		WriteDisabled = null,
		WriteNullAndMaxValue = null,
	}

	private ButtonControl <up>k__BackingField; //Field offset: 0x120
	private ButtonControl <down>k__BackingField; //Field offset: 0x128
	private ButtonControl <left>k__BackingField; //Field offset: 0x130
	private ButtonControl <right>k__BackingField; //Field offset: 0x138

	public ButtonControl down
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public ButtonControl left
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public ButtonControl right
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public ButtonControl up
	{
		 get { } //Length: 8
		 set { } //Length: 16
	}

	public DpadControl() { }

	protected override void FinishSetup() { }

	public ButtonControl get_down() { }

	public ButtonControl get_left() { }

	public ButtonControl get_right() { }

	public ButtonControl get_up() { }

	public static Vector2 MakeDpadVector(bool up, bool down, bool left, bool right, bool normalize = null) { }

	public static Vector2 MakeDpadVector(float up, float down, float left, float right) { }

	public override Vector2 ReadUnprocessedValueFromState(void* statePtr) { }

	public void set_down(ButtonControl value) { }

	public void set_left(ButtonControl value) { }

	public void set_right(ButtonControl value) { }

	public void set_up(ButtonControl value) { }

	public override void WriteValueIntoState(Vector2 value, void* statePtr) { }

}

