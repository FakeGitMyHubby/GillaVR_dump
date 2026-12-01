namespace UnityEngine.InputSystem.Controls;

public class StickControl : Vector2Control
{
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

	public StickControl() { }

	protected override void FinishSetup() { }

	public ButtonControl get_down() { }

	public ButtonControl get_left() { }

	public ButtonControl get_right() { }

	public ButtonControl get_up() { }

	public void set_down(ButtonControl value) { }

	public void set_left(ButtonControl value) { }

	public void set_right(ButtonControl value) { }

	public void set_up(ButtonControl value) { }

}

