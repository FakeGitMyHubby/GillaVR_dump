namespace Fusion;

public struct NetworkSceneObjectId : Action<VFXOutputEventArgs>
{
	public SceneRef Scene; //Field offset: 0x0
	public int ObjectId; //Field offset: 0x4
	public NetworkSceneLoadId LoadId; //Field offset: 0x8

	public bool IsValid
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	[Obsolete("Use LoadId instead.")]
	public int SceneLoadId
	{
		[IsReadOnly]
		 get { } //Length: 8
	}

	public NetworkSceneObjectId(SceneRef scene, int objectId, NetworkSceneLoadId loadId = null) { }

	[IsReadOnly]
	public bool Equals(NetworkSceneObjectId other) { }

	[IsReadOnly]
	public override bool Equals(object obj) { }

	[IsReadOnly]
	public bool get_IsValid() { }

	[IsReadOnly]
	public int get_SceneLoadId() { }

	[IsReadOnly]
	public override int GetHashCode() { }

	[IsReadOnly]
	public override string ToString() { }

}

