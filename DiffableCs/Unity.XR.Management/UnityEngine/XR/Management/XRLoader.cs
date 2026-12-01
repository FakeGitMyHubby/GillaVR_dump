namespace UnityEngine.XR.Management;

public abstract class XRLoader : ScriptableObject
{

	protected XRLoader() { }

	public virtual bool Deinitialize() { }

	public abstract TPriority GetLoadedSubsystem() { }

	public virtual List<GraphicsDeviceType> GetSupportedGraphicsDeviceTypes(bool buildingPlayer) { }

	public virtual bool Initialize() { }

	public virtual bool Start() { }

	public virtual bool Stop() { }

}

