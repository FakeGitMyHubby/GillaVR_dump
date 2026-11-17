namespace PlayFab.GroupsModels;

public class ApplyToGroupResponse : PlayFabResultCommon
{
	public EntityWithLineage Entity; //Field offset: 0x20
	public DateTime Expires; //Field offset: 0x28
	public EntityKey Group; //Field offset: 0x30

	public ApplyToGroupResponse() { }

}

