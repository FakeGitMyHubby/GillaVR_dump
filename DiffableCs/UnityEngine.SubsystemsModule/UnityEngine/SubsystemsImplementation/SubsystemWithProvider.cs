namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemWithProvider : T
{
	[CompilerGenerated]
	private bool <running>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private SubsystemProvider <providerBase>k__BackingField; //Field offset: 0x18

	internal SubsystemProvider providerBase
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public bool running
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	protected SubsystemWithProvider() { }

	public void Destroy() { }

	[CompilerGenerated]
	internal SubsystemProvider get_providerBase() { }

	[CompilerGenerated]
	public bool get_running() { }

	protected abstract void OnDestroy() { }

	protected abstract void OnStart() { }

	protected abstract void OnStop() { }

	[CompilerGenerated]
	private void set_running(bool value) { }

	public void Start() { }

	public void Stop() { }

}

