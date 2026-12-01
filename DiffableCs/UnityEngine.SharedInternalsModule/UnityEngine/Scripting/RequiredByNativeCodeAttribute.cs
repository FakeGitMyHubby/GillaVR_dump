namespace UnityEngine.Scripting;

internal class RequiredByNativeCodeAttribute : Attribute
{
	private string <Name>k__BackingField; //Field offset: 0x10
	private bool <Optional>k__BackingField; //Field offset: 0x18
	private bool <GenerateProxy>k__BackingField; //Field offset: 0x19

	public bool GenerateProxy
	{
		 set { } //Length: 8
	}

	public string Name
	{
		 set { } //Length: 8
	}

	public bool Optional
	{
		 set { } //Length: 8
	}

	public RequiredByNativeCodeAttribute() { }

	public RequiredByNativeCodeAttribute(string name) { }

	public RequiredByNativeCodeAttribute(bool optional) { }

	public void set_GenerateProxy(bool value) { }

	public void set_Name(string value) { }

	public void set_Optional(bool value) { }

}

