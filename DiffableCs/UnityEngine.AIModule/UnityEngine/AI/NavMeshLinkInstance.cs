namespace UnityEngine.AI;

public struct NavMeshLinkInstance
{
	[CompilerGenerated]
	private int <id>k__BackingField; //Field offset: 0x0

	internal int id
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	[Obsolete("valid has been deprecated. Use NavMesh.IsLinkValid() instead.")]
	public bool valid
	{
		 get { } //Length: 60
	}

	[CompilerGenerated]
	[IsReadOnly]
	internal int get_id() { }

	public bool get_valid() { }

	[Obsolete("Remove() has been deprecated. Use NavMesh.RemoveLink() instead.")]
	public void Remove() { }

	[CompilerGenerated]
	internal void set_id(int value) { }

}

