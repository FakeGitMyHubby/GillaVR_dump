namespace Fusion;

public class PluginCodeExportSettingsAttribute : Attribute
{
	private readonly PluginExportOptions <Options>k__BackingField; //Field offset: 0x10

	public PluginExportOptions Options
	{
		 get { } //Length: 8
	}

	public bool ShouldExport
	{
		 get { } //Length: 12
	}

	public PluginCodeExportSettingsAttribute(PluginExportOptions options) { }

	public PluginExportOptions get_Options() { }

	public bool get_ShouldExport() { }

}

