namespace Fusion;

[IsByRefLike]
[Obsolete("Types with embedded references are not supported in this version of your compiler.", True)]
public struct NetworkRunnerDebugEvent
{
	public readonly NetworkRunner Runner; //Field offset: 0x0
	public readonly NetworkRunnerDebugEventType Type; //Field offset: 0x8
	public readonly NetworkObjectChange Change; //Field offset: 0x10

	public NetworkRunnerDebugEvent(NetworkRunner runner, NetworkRunnerDebugEventType eventType, in NetworkObjectChange change) { }

	[IsReadOnly]
	public override string ToString() { }

}

