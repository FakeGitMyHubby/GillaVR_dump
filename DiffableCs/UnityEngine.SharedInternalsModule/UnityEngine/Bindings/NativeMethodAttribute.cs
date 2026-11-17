namespace UnityEngine.Bindings;

[AttributeUsage(192, AllowMultiple = False)]
[VisibleToOtherModules]
internal class NativeMethodAttribute : Attribute
{
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <IsThreadSafe>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsFreeFunction>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private bool <ThrowsException>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	private bool <HasExplicitThis>k__BackingField; //Field offset: 0x1B

	public bool HasExplicitThis
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsFreeFunction
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IsThreadSafe
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool ThrowsException
	{
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NativeMethodAttribute() { }

	public NativeMethodAttribute(string name) { }

	public NativeMethodAttribute(string name, bool isFreeFunction) { }

	public NativeMethodAttribute(string name, bool isFreeFunction, bool isThreadSafe) { }

	[CompilerGenerated]
	public void set_HasExplicitThis(bool value) { }

	[CompilerGenerated]
	public void set_IsFreeFunction(bool value) { }

	[CompilerGenerated]
	public void set_IsThreadSafe(bool value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_ThrowsException(bool value) { }

}

