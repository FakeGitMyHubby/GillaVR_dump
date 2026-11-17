namespace UnityEngine;

[NativeAsStruct]
[UsedByNativeCode]
public sealed class TreePrototype
{
	[NativeName("prefab")]
	internal GameObject m_Prefab; //Field offset: 0x10
	[NativeName("bendFactor")]
	internal float m_BendFactor; //Field offset: 0x18
	[NativeName("navMeshLod")]
	internal int m_NavMeshLod; //Field offset: 0x1C

	public float bendFactor
	{
		 get { } //Length: 8
	}

	public int navMeshLod
	{
		 get { } //Length: 8
	}

	public GameObject prefab
	{
		 get { } //Length: 8
	}

	public TreePrototype() { }

	public override bool Equals(object obj) { }

	private bool Equals(TreePrototype other) { }

	public float get_bendFactor() { }

	public int get_navMeshLod() { }

	public GameObject get_prefab() { }

	public override int GetHashCode() { }

}

