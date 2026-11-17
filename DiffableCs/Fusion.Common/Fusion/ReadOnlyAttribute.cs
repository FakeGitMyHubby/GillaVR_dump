namespace Fusion;

[AttributeUsage(256, AllowMultiple = False)]
public class ReadOnlyAttribute : DecoratingPropertyAttribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <InPlayMode>k__BackingField; //Field offset: 0x16
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <InEditMode>k__BackingField; //Field offset: 0x17

	public bool InEditMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool InPlayMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public ReadOnlyAttribute() { }

	[CompilerGenerated]
	public bool get_InEditMode() { }

	[CompilerGenerated]
	public bool get_InPlayMode() { }

	[CompilerGenerated]
	public void set_InEditMode(bool value) { }

	[CompilerGenerated]
	public void set_InPlayMode(bool value) { }

}

