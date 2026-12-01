namespace UnityEngine.InputSystem.Layouts;

public sealed class InputControlLayoutAttribute : Attribute
{
	private Type <stateType>k__BackingField; //Field offset: 0x10
	private string <stateFormat>k__BackingField; //Field offset: 0x18
	private string[] <commonUsages>k__BackingField; //Field offset: 0x20
	private string <variants>k__BackingField; //Field offset: 0x28
	private bool <isNoisy>k__BackingField; //Field offset: 0x30
	internal Nullable<bool> canRunInBackgroundInternal; //Field offset: 0x31
	internal Nullable<bool> updateBeforeRenderInternal; //Field offset: 0x33
	private bool <isGenericTypeOfDevice>k__BackingField; //Field offset: 0x35
	private string <displayName>k__BackingField; //Field offset: 0x38
	private string <description>k__BackingField; //Field offset: 0x40
	private bool <hideInUI>k__BackingField; //Field offset: 0x48

	public bool canRunInBackground
	{
		 get { } //Length: 72
		 set { } //Length: 104
	}

	public string[] commonUsages
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string description
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string displayName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool hideInUI
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isGenericTypeOfDevice
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool isNoisy
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string stateFormat
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Type stateType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool updateBeforeRender
	{
		 get { } //Length: 72
		 set { } //Length: 104
	}

	public string variants
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public InputControlLayoutAttribute() { }

	public bool get_canRunInBackground() { }

	public string[] get_commonUsages() { }

	public string get_description() { }

	public string get_displayName() { }

	public bool get_hideInUI() { }

	public bool get_isGenericTypeOfDevice() { }

	public bool get_isNoisy() { }

	public string get_stateFormat() { }

	public Type get_stateType() { }

	public bool get_updateBeforeRender() { }

	public string get_variants() { }

	public void set_canRunInBackground(bool value) { }

	public void set_commonUsages(string[] value) { }

	public void set_description(string value) { }

	public void set_displayName(string value) { }

	public void set_hideInUI(bool value) { }

	public void set_isGenericTypeOfDevice(bool value) { }

	public void set_isNoisy(bool value) { }

	public void set_stateFormat(string value) { }

	public void set_stateType(Type value) { }

	public void set_updateBeforeRender(bool value) { }

	public void set_variants(string value) { }

}

