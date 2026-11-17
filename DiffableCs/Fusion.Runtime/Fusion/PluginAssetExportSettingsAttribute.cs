namespace Fusion;

[AttributeUsage(4)]
public class PluginAssetExportSettingsAttribute : Attribute
{
	[CompilerGenerated]
	[DebuggerBrowsable(0)]
	private PluginExportOptions <options>P; //Field offset: 0x10

	public PluginExportOptions Options
	{
		 get { } //Length: 8
	}

	public PluginAssetExportSettingsAttribute(PluginExportOptions options) { }

	public PluginExportOptions get_Options() { }

}

