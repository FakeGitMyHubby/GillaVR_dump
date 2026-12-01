namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemWithProvider : PlayFabRequestEvent<RedeemSteamInventoryItemsRequest>
{
	private bool <running>k__BackingField; //Field offset: 0x10
	private SubsystemProvider <providerBase>k__BackingField; //Field offset: 0x18

	internal SubsystemProvider providerBase
	{
		 get { } //Length: 8
	}

	public bool running
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	protected SubsystemWithProvider() { }

	public void Destroy() { }

	internal SubsystemProvider get_providerBase() { }

	public bool get_running() { }

	protected abstract void OnDestroy() { }

	protected abstract void OnStart() { }

	protected abstract void OnStop() { }

	private void set_running(bool value) { }

	public void Start() { }

	public void Stop() { }

}

