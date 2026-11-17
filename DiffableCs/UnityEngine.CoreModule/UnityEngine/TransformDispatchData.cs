namespace UnityEngine;

internal struct TransformDispatchData : Action<string, string, int, string, string, Action<bool, string>>
{
	public NativeArray<EntityId> transformedID; //Field offset: 0x0
	public NativeArray<EntityId> parentID; //Field offset: 0x10
	public NativeArray<Matrix4x4> localToWorldMatrices; //Field offset: 0x20
	public NativeArray<Vector3> positions; //Field offset: 0x30
	public NativeArray<Quaternion> rotations; //Field offset: 0x40
	public NativeArray<Vector3> scales; //Field offset: 0x50

	public void Dispose() { }

}

