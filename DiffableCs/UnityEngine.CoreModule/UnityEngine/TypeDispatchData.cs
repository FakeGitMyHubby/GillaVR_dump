namespace UnityEngine;

internal struct TypeDispatchData : T
{
	public Object[] changed; //Field offset: 0x0
	public NativeArray<EntityId> changedID; //Field offset: 0x8
	public NativeArray<EntityId> destroyedID; //Field offset: 0x18

	public void Dispose() { }

}

