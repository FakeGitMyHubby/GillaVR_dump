namespace Fusion;

[HelpURL("https://doc.photonengine.com/fusion/v2/manual/advanced/simulation-behaviour")]
[ScriptHelp(BackColor = 4)]
public abstract class SimulationBehaviour : Behaviour
{
	internal SimulationBehaviour Prev; //Field offset: 0x20
	internal SimulationBehaviour Next; //Field offset: 0x28
	internal SimulationBehaviourRuntimeFlags Flags; //Field offset: 0x30
	private NetworkRunner _runner; //Field offset: 0x38
	private NetworkObject _object; //Field offset: 0x40

	public bool CanReceiveRenderCallback
	{
		 get { } //Length: 16
	}

	public bool CanReceiveSimulationCallback
	{
		 get { } //Length: 24
	}

	public bool IsResimulationSkipped
	{
		 get { } //Length: 12
	}

	public bool IsValid
	{
		 get { } //Length: 228
	}

	public NetworkObject Object
	{
		 get { } //Length: 8
	}

	public NetworkRunner Runner
	{
		 get { } //Length: 8
	}

	protected SimulationBehaviour() { }

	[Conditional("DEBUG")]
	internal void DebugNotifyDespawned() { }

	[Conditional("DEBUG")]
	internal void DebugNotifySpawned() { }

	public virtual void FixedUpdateNetwork() { }

	public bool get_CanReceiveRenderCallback() { }

	public bool get_CanReceiveSimulationCallback() { }

	public bool get_IsResimulationSkipped() { }

	public bool get_IsValid() { }

	public NetworkObject get_Object() { }

	public NetworkRunner get_Runner() { }

	protected internal override void GetDumpString(StringBuilder builder) { }

	internal void MakeOwned(NetworkRunner runner, NetworkObject obj) { }

	internal void MakeUnowned() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	internal virtual void PreRender() { }

	public virtual void Render() { }

}

