namespace UnityEngine;

[UsedByNativeCode("SubsystemDescriptorBase")]
public abstract class IntegratedSubsystemDescriptor : T
{
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.XRModule"})]
	internal nint m_Ptr; //Field offset: 0x10

	public string id
	{
		 get { } //Length: 8
	}

	protected IntegratedSubsystemDescriptor() { }

	internal abstract ISubsystem CreateImpl() { }

	public string get_id() { }

	private ISubsystem UnityEngine.ISubsystemDescriptor.Create() { }

}

