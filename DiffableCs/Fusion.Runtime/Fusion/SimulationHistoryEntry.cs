namespace Fusion;

[GenerateIntrusiveLinkedList("_node", GenerateAsClass = True)]
internal class SimulationHistoryEntry
{
	private class DebuggerProxy
	{
		[DebuggerBrowsable(3)]
		public readonly SimulationHistoryEntry[] Items; //Field offset: 0x10

		public DebuggerProxy(List list) { }

	}

	private IntrusiveLinkedListNode<SimulationHistoryEntry> _node; //Field offset: 0x10
	public Tick Tick; //Field offset: 0x20
	public double Time; //Field offset: 0x28

	public SimulationHistoryEntry() { }

}

