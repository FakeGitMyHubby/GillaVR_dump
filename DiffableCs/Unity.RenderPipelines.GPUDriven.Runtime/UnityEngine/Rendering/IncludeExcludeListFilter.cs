namespace UnityEngine.Rendering;

[BurstCompile]
internal struct IncludeExcludeListFilter
{
	public NativeParallelHashSet<EntityId> IncludeInstanceIDs; //Field offset: 0x0
	public NativeParallelHashSet<EntityId> ExcludeInstanceIDs; //Field offset: 0x10
	public bool IsIncludeEnabled; //Field offset: 0x20
	public bool IsExcludeEnabled; //Field offset: 0x21

	public bool IsEnabled
	{
		 get { } //Length: 32
	}

	public bool IsExcludeEmpty
	{
		 get { } //Length: 72
	}

	public bool IsIncludeEmpty
	{
		 get { } //Length: 72
	}

	public IncludeExcludeListFilter(NativeArray<EntityId> includeGameObjects, NativeArray<EntityId> includeEntities, NativeArray<EntityId> excludeGameObjects, NativeArray<EntityId> excludeEntities, Allocator allocator) { }

	public void Dispose() { }

	public JobHandle Dispose(JobHandle dependencies) { }

	public bool DoesPassFilter(EntityId instanceID) { }

	public bool get_IsEnabled() { }

	public bool get_IsExcludeEmpty() { }

	public bool get_IsIncludeEmpty() { }

	public static IncludeExcludeListFilter GetEmptyFilter(Allocator allocator) { }

}

