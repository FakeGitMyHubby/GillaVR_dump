namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemDescriptorWithProvider : T
{
	private string <id>k__BackingField; //Field offset: 0x10

	public string id
	{
		 get { } //Length: 8
	}

	protected SubsystemDescriptorWithProvider() { }

	internal abstract ISubsystem CreateImpl() { }

	public string get_id() { }

	private ISubsystem UnityEngine.ISubsystemDescriptor.Create() { }

}

