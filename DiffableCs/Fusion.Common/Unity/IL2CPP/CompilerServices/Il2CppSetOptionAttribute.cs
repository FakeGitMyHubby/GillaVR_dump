namespace Unity.IL2CPP.CompilerServices;

[AttributeUsage(4301, Inherited = False, AllowMultiple = True)]
public class Il2CppSetOptionAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private Option <Option>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private object <Value>k__BackingField; //Field offset: 0x18

	public Option Option
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public object Value
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public Il2CppSetOptionAttribute(Option option, object value) { }

	[CompilerGenerated]
	public Option get_Option() { }

	[CompilerGenerated]
	public object get_Value() { }

	[CompilerGenerated]
	private void set_Option(Option value) { }

	[CompilerGenerated]
	private void set_Value(object value) { }

}

