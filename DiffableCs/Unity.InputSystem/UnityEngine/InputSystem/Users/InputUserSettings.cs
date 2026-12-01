namespace UnityEngine.InputSystem.Users;

internal class InputUserSettings
{
	private string <customBindings>k__BackingField; //Field offset: 0x10
	private bool <invertMouseX>k__BackingField; //Field offset: 0x18
	private bool <invertMouseY>k__BackingField; //Field offset: 0x19
	private Nullable<float> <mouseSmoothing>k__BackingField; //Field offset: 0x1C
	private Nullable<float> <mouseSensitivity>k__BackingField; //Field offset: 0x24
	private bool <invertStickX>k__BackingField; //Field offset: 0x2C
	private bool <invertStickY>k__BackingField; //Field offset: 0x2D
	private bool <swapSticks>k__BackingField; //Field offset: 0x2E
	private bool <swapBumpers>k__BackingField; //Field offset: 0x2F
	private bool <swapTriggers>k__BackingField; //Field offset: 0x30
	private bool <swapDpadAndLeftStick>k__BackingField; //Field offset: 0x31
	private float <vibrationStrength>k__BackingField; //Field offset: 0x34
	private string m_CustomBindings; //Field offset: 0x38

	public string customBindings
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool invertMouseX
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool invertMouseY
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool invertStickX
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool invertStickY
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<float> mouseSensitivity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Nullable<float> mouseSmoothing
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool swapBumpers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool swapDpadAndLeftStick
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool swapSticks
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool swapTriggers
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public float vibrationStrength
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputUserSettings() { }

	public virtual void Apply(IInputActionCollection actions) { }

	public string get_customBindings() { }

	public bool get_invertMouseX() { }

	public bool get_invertMouseY() { }

	public bool get_invertStickX() { }

	public bool get_invertStickY() { }

	public Nullable<float> get_mouseSensitivity() { }

	public Nullable<float> get_mouseSmoothing() { }

	public bool get_swapBumpers() { }

	public bool get_swapDpadAndLeftStick() { }

	public bool get_swapSticks() { }

	public bool get_swapTriggers() { }

	public float get_vibrationStrength() { }

	public void set_customBindings(string value) { }

	public void set_invertMouseX(bool value) { }

	public void set_invertMouseY(bool value) { }

	public void set_invertStickX(bool value) { }

	public void set_invertStickY(bool value) { }

	public void set_mouseSensitivity(Nullable<float> value) { }

	public void set_mouseSmoothing(Nullable<float> value) { }

	public void set_swapBumpers(bool value) { }

	public void set_swapDpadAndLeftStick(bool value) { }

	public void set_swapSticks(bool value) { }

	public void set_swapTriggers(bool value) { }

	public void set_vibrationStrength(float value) { }

}

