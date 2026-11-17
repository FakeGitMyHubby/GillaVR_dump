namespace Fusion;

[AttributeUsage(476)]
public class PluginCodeExportSettingsAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private readonly PluginExportOptions <Options>k__BackingField; //Field offset: 0x10

	public PluginExportOptions Options
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool ShouldExport
	{
		 get { } //Length: 12
	}

	public PluginCodeExportSettingsAttribute(PluginExportOptions options) { }

	[CompilerGenerated]
	public PluginExportOptions get_Options() { }

	public bool get_ShouldExport() { }

}

