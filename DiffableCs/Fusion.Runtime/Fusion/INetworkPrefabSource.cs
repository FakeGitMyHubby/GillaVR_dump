namespace Fusion;

public interface INetworkPrefabSource : T
{

	public NetworkObjectGuid AssetGuid
	{
		 get { } //Length: 0
	}

	public string AssetPath
	{
		 get { } //Length: 8
	}

	public NetworkObjectGuid get_AssetGuid() { }

	public string get_AssetPath() { }

}

