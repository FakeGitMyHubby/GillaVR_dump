namespace Fusion;

[IsReadOnly]
internal struct SimulationMessagePacketData
{
	public readonly SimulationMessage Message; //Field offset: 0x0
	public readonly Tick Tick; //Field offset: 0x8
	public readonly ulong Sequence; //Field offset: 0x10

	public SimulationMessagePacketData(SimulationMessage message, Tick tick, ulong sequence) { }

	public override string ToString() { }

}

