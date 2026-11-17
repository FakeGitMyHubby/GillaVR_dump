namespace Fusion;

internal class SimulationPacketEnvelope
{
	public Tick Tick; //Field offset: 0x10
	public PooledList<NetworkObjectPacketData> Objects; //Field offset: 0x18
	public PooledList<SimulationMessagePacketData> Messages; //Field offset: 0x38
	public int RefCount; //Field offset: 0x68

	public SimulationPacketEnvelope() { }

	internal void PoolInit(Simulation simulation, Tick tick) { }

	internal void PoolReset(Simulation simulation) { }

}

