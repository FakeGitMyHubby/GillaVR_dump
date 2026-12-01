namespace UnityEngine;

public abstract class Subsystem : T
{

	protected Subsystem() { }

	public void Destroy() { }

	protected abstract void OnDestroy() { }

	public abstract void Start() { }

	public abstract void Stop() { }

}

