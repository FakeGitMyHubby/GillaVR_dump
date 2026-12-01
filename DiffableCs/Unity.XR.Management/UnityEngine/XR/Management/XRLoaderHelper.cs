namespace UnityEngine.XR.Management;

public abstract class XRLoaderHelper : XRLoader
{
	protected Dictionary<Type, ISubsystem> m_SubsystemInstanceMap; //Field offset: 0x18

	protected XRLoaderHelper() { }

	protected void CreateIntegratedSubsystem(List<TDescriptor> descriptors, string id) { }

	protected void CreateStandaloneSubsystem(List<TDescriptor> descriptors, string id) { }

	protected void CreateSubsystem(List<T> descriptors, string id) { }

	public override bool Deinitialize() { }

	protected void DestroySubsystem() { }

	public override T GetLoadedSubsystem() { }

	protected void StartSubsystem() { }

	protected void StopSubsystem() { }

}

