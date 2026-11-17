namespace Fusion;

public class NetworkPrefabSourceResource : T, Func<HandPoser, bool>
{
	public NetworkObjectGuid AssetGuid; //Field offset: 0x2C
	public string AssetPath; //Field offset: 0x40

	private NetworkObjectGuid Fusion.INetworkPrefabSource.AssetGuid
	{
		 get { } //Length: 16
	}

	private string Fusion.INetworkPrefabSource.AssetPath
	{
		 get { } //Length: 8
	}

	public NetworkPrefabSourceResource() { }

	private NetworkObjectGuid Fusion.INetworkPrefabSource.get_AssetGuid() { }

	private string Fusion.INetworkPrefabSource.get_AssetPath() { }

}

