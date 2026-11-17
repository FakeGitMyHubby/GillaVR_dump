namespace Fusion;

internal class SimulationMessage : Action<CallbackContext>
{
	public SimulationMessageHeader Header; //Field offset: 0x10
	public int RefCount; //Field offset: 0x30
	private PooledList<byte> _payload; //Field offset: 0x38

	public Span<byte> Payload
	{
		 get { } //Length: 72
	}

	public SimulationMessage() { }

	public void Dump(StringBuilder builder) { }

	public Span<byte> get_Payload() { }

	internal void PoolInit(Simulation simulation, in SimulationMessageHeader header) { }

	public void PoolReset(Simulation simulation) { }

}

