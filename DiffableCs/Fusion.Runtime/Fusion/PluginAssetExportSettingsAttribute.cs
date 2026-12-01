namespace Fusion;

public class PluginAssetExportSettingsAttribute : Attribute
{
	private PluginExportOptions <options>P; //Field offset: 0x10

	public PluginExportOptions Options
	{
		 get { } //Length: 8
	}

	public PluginAssetExportSettingsAttribute(PluginExportOptions options) { }

	public PluginExportOptions get_Options() { }

}

