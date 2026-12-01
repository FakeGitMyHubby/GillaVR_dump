namespace Fusion;

public struct NetworkSceneObjectId : T
{
	public SceneRef Scene; //Field offset: 0x0
	public int ObjectId; //Field offset: 0x4
	public NetworkSceneLoadId LoadId; //Field offset: 0x8

	public bool IsValid
	{
		 get { } //Length: 8
	}

	public int SceneLoadId
	{
		 get { } //Length: 8
	}

	public NetworkSceneObjectId(SceneRef scene, int objectId, NetworkSceneLoadId loadId = null) { }

	public bool Equals(NetworkSceneObjectId other) { }

	public override bool Equals(object obj) { }

	public bool get_IsValid() { }

	public int get_SceneLoadId() { }

	public override int GetHashCode() { }

	public override string ToString() { }

}

