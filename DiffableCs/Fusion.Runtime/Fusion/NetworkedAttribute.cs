namespace Fusion;

[AttributeUsage(128, AllowMultiple = False, Inherited = False)]
public sealed class NetworkedAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private string <Default>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <PluginAuthority>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private bool <AllowPrediction>k__BackingField; //Field offset: 0x19

	public bool AllowPrediction
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Default
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool PluginAuthority
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public NetworkedAttribute() { }

	[CompilerGenerated]
	public bool get_AllowPrediction() { }

	[CompilerGenerated]
	public string get_Default() { }

	[CompilerGenerated]
	public bool get_PluginAuthority() { }

	[CompilerGenerated]
	public void set_AllowPrediction(bool value) { }

	[CompilerGenerated]
	public void set_Default(string value) { }

	[CompilerGenerated]
	public void set_PluginAuthority(bool value) { }

}

