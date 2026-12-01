namespace Fusion;

public class NetworkSimulationConfiguration : T
{
	public bool Enabled; //Field offset: 0x10
	public WaveShape DelayShape; //Field offset: 0x14
	public double DelayMin; //Field offset: 0x18
	public double DelayMax; //Field offset: 0x20
	public double DelayPeriod; //Field offset: 0x28
	public double DelayThreshold; //Field offset: 0x30
	public double AdditionalJitter; //Field offset: 0x38
	public WaveShape LossChanceShape; //Field offset: 0x40
	public double LossChanceMin; //Field offset: 0x48
	public double LossChanceMax; //Field offset: 0x50
	public double LossChanceThreshold; //Field offset: 0x58
	public double LossChancePeriod; //Field offset: 0x60
	public double AdditionalLoss; //Field offset: 0x68

	public NetworkSimulationConfiguration() { }

	public NetworkSimulationConfiguration Clone() { }

	public NetConfigSimulation Create() { }

	public void SanityCheck() { }

}

