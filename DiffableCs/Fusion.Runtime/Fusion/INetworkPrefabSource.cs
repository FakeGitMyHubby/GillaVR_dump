namespace Fusion;

public interface INetworkPrefabSource : IStyleValue<Font>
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

