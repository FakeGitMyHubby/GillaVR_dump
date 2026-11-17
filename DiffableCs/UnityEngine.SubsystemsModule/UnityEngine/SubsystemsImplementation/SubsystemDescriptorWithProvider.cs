namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemDescriptorWithProvider : IEquatable<HierarchyNodeType>
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected SubsystemDescriptorWithProvider() { }

	internal abstract ISubsystem CreateImpl() { }

	[CompilerGenerated]
	public string get_id() { }

	private ISubsystem UnityEngine.ISubsystemDescriptor.Create() { }

}

