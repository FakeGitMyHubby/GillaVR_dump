namespace UnityEngine;

[Obsolete("Use SubsystemDescriptorWithProvider instead.", False)]
public abstract class SubsystemDescriptor : T
{
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x10

	public string id
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	protected SubsystemDescriptor() { }

	internal abstract ISubsystem CreateImpl() { }

	[CompilerGenerated]
	public string get_id() { }

	private ISubsystem UnityEngine.ISubsystemDescriptor.Create() { }

}

