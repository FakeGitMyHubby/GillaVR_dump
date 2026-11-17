namespace Fusion;

[IsReadOnly]
public struct NetworkObjectReleaseContext
{
	public readonly NetworkObject Object; //Field offset: 0x0
	public readonly NetworkObjectTypeId TypeId; //Field offset: 0x8
	public readonly bool IsBeingDestroyed; //Field offset: 0x10

	[Obsolete("Use TypeId instead")]
	public bool IsNestedObject
	{
		 get { } //Length: 84
	}

	public NetworkObjectReleaseContext(NetworkObject obj, NetworkObjectTypeId typeId, bool isBeingDestroyed) { }

	public bool get_IsNestedObject() { }

	public override string ToString() { }

}

