namespace Fusion;

public class NetworkPrefabSourceAssetBundle : T, Func<IAsyncResult, TResult>
{
	public NetworkObjectGuid AssetGuid; //Field offset: 0x34

	private NetworkObjectGuid Fusion.INetworkPrefabSource.AssetGuid
	{
		 get { } //Length: 16
	}

	public NetworkPrefabSourceAssetBundle() { }

	private NetworkObjectGuid Fusion.INetworkPrefabSource.get_AssetGuid() { }

}

