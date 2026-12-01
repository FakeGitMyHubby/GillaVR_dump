namespace UnityEngine.InputSystem.Controls;

public class KeyControl : ButtonControl
{
	private Key <keyCode>k__BackingField; //Field offset: 0x140
	private int m_ScanCode; //Field offset: 0x144

	public Key keyCode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public int scanCode
	{
		 get { } //Length: 28
	}

	public KeyControl() { }

	public Key get_keyCode() { }

	public int get_scanCode() { }

	protected override void RefreshConfiguration() { }

	public void set_keyCode(Key value) { }

}

