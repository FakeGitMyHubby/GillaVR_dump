namespace UnityEngine.Bindings;

internal class NativeMethodAttribute : Attribute
{
	private string <Name>k__BackingField; //Field offset: 0x10
	private bool <IsThreadSafe>k__BackingField; //Field offset: 0x18
	private bool <IsFreeFunction>k__BackingField; //Field offset: 0x19
	private bool <ThrowsException>k__BackingField; //Field offset: 0x1A
	private bool <HasExplicitThis>k__BackingField; //Field offset: 0x1B

	public bool HasExplicitThis
	{
		 set { } //Length: 8
	}

	public bool IsFreeFunction
	{
		 set { } //Length: 8
	}

	public bool IsThreadSafe
	{
		 set { } //Length: 8
	}

	public string Name
	{
		 set { } //Length: 8
	}

	public bool ThrowsException
	{
		 set { } //Length: 8
	}

	public NativeMethodAttribute() { }

	public NativeMethodAttribute(string name) { }

	public NativeMethodAttribute(string name, bool isFreeFunction) { }

	public NativeMethodAttribute(string name, bool isFreeFunction, bool isThreadSafe) { }

	public void set_HasExplicitThis(bool value) { }

	public void set_IsFreeFunction(bool value) { }

	public void set_IsThreadSafe(bool value) { }

	public void set_Name(string value) { }

	public void set_ThrowsException(bool value) { }

}

