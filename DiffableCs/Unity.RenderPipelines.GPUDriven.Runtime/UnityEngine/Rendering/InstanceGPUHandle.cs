namespace UnityEngine.Rendering;

internal struct InstanceGPUHandle : T, IEnumerable<TSource>
{
	public static readonly InstanceGPUHandle Invalid; //Field offset: 0x0
	private int m_Data; //Field offset: 0x0

	public GPUArchetypeHandle archetype
	{
		 get { } //Length: 88
	}

	public int archetypeInstanceIndex
	{
		 get { } //Length: 12
	}

	public bool isValid
	{
		 get { } //Length: 16
	}

	private static InstanceGPUHandle() { }

	public int CompareTo(InstanceGPUHandle other) { }

	public static InstanceGPUHandle Create(GPUArchetypeHandle gpuArchetype, int gpuPerArchetypeIndex) { }

	public bool Equals(InstanceGPUHandle other) { }

	public GPUArchetypeHandle get_archetype() { }

	public int get_archetypeInstanceIndex() { }

	public bool get_isValid() { }

	public override int GetHashCode() { }

}

