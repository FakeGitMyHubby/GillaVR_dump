namespace UnityEngine;

public abstract class SubsystemDescriptor : PlayFabRequestEvent<RedeemMicrosoftStoreInventoryItemsRequest>
{
	private string <id>k__BackingField; //Field offset: 0x10

	public string id
	{
		 get { } //Length: 8
	}

	protected SubsystemDescriptor() { }

	internal abstract ISubsystem CreateImpl() { }

	public string get_id() { }

	private ISubsystem UnityEngine.ISubsystemDescriptor.Create() { }

}

