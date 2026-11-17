namespace Fusion;

internal class NetworkInterestedObjectList
{
	private HashSet<NetworkObjectConnectionData> _active; //Field offset: 0x10

	public Enumerator<NetworkObjectConnectionData> Active
	{
		 get { } //Length: 116
	}

	public NetworkInterestedObjectList() { }

	public Enumerator<NetworkObjectConnectionData> get_Active() { }

	public bool IsActive(NetworkObjectConnectionData data) { }

	public void Remove(NetworkObjectConnectionData item) { }

	public void SetActive(NetworkObjectConnectionData item, NetworkObjectMeta meta) { }

	public void SetIdle(NetworkObjectConnectionData item) { }

}

