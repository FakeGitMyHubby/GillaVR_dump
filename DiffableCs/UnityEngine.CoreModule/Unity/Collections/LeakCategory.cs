namespace Unity.Collections;

internal enum LeakCategory : int
{
	Invalid = null,
	Malloc = null,
	TempJob = null,
	Persistent = null,
	LightProbesQuery = null,
	NativeTest = null,
	MeshDataArray = null,
	TransformAccessArray = null,
	NavMeshQuery = null,
	NavQueryBuffer = null,
}

