namespace PlayFab.MultiplayerModels;

public class WindowsCrashDumpConfiguration : PlayFabBaseModel
{
	public Nullable<int> CustomDumpFlags; //Field offset: 0x10
	public Nullable<int> DumpType; //Field offset: 0x18
	public bool IsEnabled; //Field offset: 0x20

	public WindowsCrashDumpConfiguration() { }

}

