namespace PlayFab.GroupsModels;

public class GroupApplication : PlayFabBaseModel
{
	public EntityWithLineage Entity; //Field offset: 0x10
	public DateTime Expires; //Field offset: 0x18
	public EntityKey Group; //Field offset: 0x20

	public GroupApplication() { }

}

