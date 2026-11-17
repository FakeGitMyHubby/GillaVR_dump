namespace Fusion;

public class NetworkPrefabSourceStatic : T, Func<GillaSplashPool, Hall>
{
	public NetworkObjectGuid AssetGuid; //Field offset: 0x18
	public string AssetPath; //Field offset: 0x28

	private NetworkObjectGuid Fusion.INetworkPrefabSource.AssetGuid
	{
		 get { } //Length: 12
	}

	private string Fusion.INetworkPrefabSource.AssetPath
	{
		 get { } //Length: 8
	}

	public NetworkPrefabSourceStatic() { }

	private NetworkObjectGuid Fusion.INetworkPrefabSource.get_AssetGuid() { }

	private string Fusion.INetworkPrefabSource.get_AssetPath() { }

}

