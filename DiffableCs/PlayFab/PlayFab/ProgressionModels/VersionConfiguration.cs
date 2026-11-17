namespace PlayFab.ProgressionModels;

public class VersionConfiguration : PlayFabBaseModel
{
	public int MaxQueryableVersions; //Field offset: 0x10
	public ResetInterval ResetInterval; //Field offset: 0x14

	public VersionConfiguration() { }

}

