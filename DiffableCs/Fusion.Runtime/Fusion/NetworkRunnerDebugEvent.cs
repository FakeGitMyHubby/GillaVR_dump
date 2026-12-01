namespace Fusion;

public struct NetworkRunnerDebugEvent
{
	public readonly NetworkRunner Runner; //Field offset: 0x0
	public readonly NetworkRunnerDebugEventType Type; //Field offset: 0x8
	public readonly NetworkObjectChange Change; //Field offset: 0x10

	public NetworkRunnerDebugEvent(NetworkRunner runner, NetworkRunnerDebugEventType eventType, in NetworkObjectChange change) { }

	public override string ToString() { }

}

