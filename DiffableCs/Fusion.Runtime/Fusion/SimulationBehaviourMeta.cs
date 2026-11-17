namespace Fusion;

[IsReadOnly]
internal struct SimulationBehaviourMeta
{
	public readonly SimulationStages Stages; //Field offset: 0x0
	public readonly SimulationModes Modes; //Field offset: 0x4
	public readonly Topologies Topologies; //Field offset: 0x8
	public readonly Nullable<int> StaticWordCount; //Field offset: 0xC
	public readonly Dictionary<string, NetworkPropertyMeta> Properties; //Field offset: 0x18

	public SimulationBehaviourMeta(SimulationStages stages, SimulationModes modes, Topologies topologies, Nullable<int> staticWordCount) { }

}

