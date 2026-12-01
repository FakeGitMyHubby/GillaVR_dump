namespace Fusion;

public static class JsonNetworkObjectDB
{
	private struct <>c__DisplayClass26_0
	{
		public double priorCount; //Field offset: 0x0
		public double binCount; //Field offset: 0x8
		public double binLowerBound; //Field offset: 0x10
		public double binUpperBound; //Field offset: 0x18

	}

	public class NetworkBehaviourData : ObjectDataBase
	{
		public int WordCount; //Field offset: 0x28
		public string Data; //Field offset: 0x30

		public NetworkBehaviourData() { }

	}

	public class NetworkObjectData : ObjectDataBase
	{
		public string Name; //Field offset: 0x28
		public List<NetworkBehaviourData> NetworkedBehaviours; //Field offset: 0x30
		public NetworkObjectFlags Flags; //Field offset: 0x38

		public NetworkObjectData() { }

	}

	public class ObjectDataBase
	{
		public string TypeName; //Field offset: 0x10
		public string Id; //Field offset: 0x18
		public object UserData; //Field offset: 0x20

		public ObjectDataBase() { }

	}

	public class PrefabData
	{
		public string UnityAssetPath; //Field offset: 0x10
		public string UnityAssetGuid; //Field offset: 0x18
		public PrefabNetworkObjectData[] Objects; //Field offset: 0x20
		public object UserData; //Field offset: 0x28

		public PrefabData() { }

	}

	public class PrefabNetworkObjectData : NetworkObjectData
	{
		public int NestedObjectCount; //Field offset: 0x3C

		public PrefabNetworkObjectData() { }

	}

	public class SceneData
	{
		public string UnityAssetGuid; //Field offset: 0x10
		public string SceneRef; //Field offset: 0x18
		public string ScenePath; //Field offset: 0x20
		public NetworkObjectData[] Objects; //Field offset: 0x28
		public object UserData; //Field offset: 0x30

		public SceneData() { }

	}


}

