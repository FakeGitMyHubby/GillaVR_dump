namespace UnityEngine;

[Obsolete("Use SubsystemWithProvider instead.", False)]
public abstract class Subsystem : IEquatable<HierarchyNode>
{

	protected Subsystem() { }

	public void Destroy() { }

	protected abstract void OnDestroy() { }

	public abstract void Start() { }

	public abstract void Stop() { }

}

