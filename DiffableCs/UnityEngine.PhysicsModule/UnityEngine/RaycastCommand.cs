namespace UnityEngine;

public struct RaycastCommand
{
	private Vector3 <from>k__BackingField; //Field offset: 0x0
	private Vector3 <direction>k__BackingField; //Field offset: 0xC
	private PhysicsScene <physicsScene>k__BackingField; //Field offset: 0x18
	private float <distance>k__BackingField; //Field offset: 0x20
	public QueryParameters queryParameters; //Field offset: 0x24

	public Vector3 direction
	{
		 set { } //Length: 12
	}

	public float distance
	{
		 set { } //Length: 8
	}

	public Vector3 from
	{
		 set { } //Length: 12
	}

	public PhysicsScene physicsScene
	{
		 set { } //Length: 8
	}

	public RaycastCommand(Vector3 from, Vector3 direction, QueryParameters queryParameters, float distance = null) { }

	public static JobHandle ScheduleBatch(NativeArray<RaycastCommand> commands, NativeArray<RaycastHit> results, int minCommandsPerJob, int maxHits, JobHandle dependsOn = null) { }

	private static JobHandle ScheduleRaycastBatch(ref JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, int maxHits) { }

	private static void ScheduleRaycastBatch_Injected(ref JobScheduleParameters parameters, void* commands, int commandLen, void* result, int resultLen, int minCommandsPerJob, int maxHits, out JobHandle ret) { }

	public void set_direction(Vector3 value) { }

	public void set_distance(float value) { }

	public void set_from(Vector3 value) { }

	public void set_physicsScene(PhysicsScene value) { }

}

