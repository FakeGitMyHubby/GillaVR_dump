namespace PlayFab.MultiplayerModels;

public class InstrumentationConfiguration : PlayFabBaseModel
{
	public Nullable<bool> IsEnabled; //Field offset: 0x10
	public List<string> ProcessesToMonitor; //Field offset: 0x18

	public InstrumentationConfiguration() { }

}

