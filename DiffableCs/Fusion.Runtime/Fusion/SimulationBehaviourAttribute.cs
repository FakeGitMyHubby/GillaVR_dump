namespace Fusion;

public class SimulationBehaviourAttribute : Attribute
{
	internal const SimulationStages ALL_STAGES = null; //Field offset: 0x0
	internal const SimulationModes ALL_MODES = null; //Field offset: 0x0
	internal const Topologies ALL_TOPOLOGIES = null; //Field offset: 0x0
	private SimulationStages <Stages>k__BackingField; //Field offset: 0x10
	private SimulationModes <Modes>k__BackingField; //Field offset: 0x14
	private Topologies <Topologies>k__BackingField; //Field offset: 0x18

	public SimulationModes Modes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SimulationStages Stages
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public Topologies Topologies
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public SimulationBehaviourAttribute() { }

	public SimulationModes get_Modes() { }

	public SimulationStages get_Stages() { }

	public Topologies get_Topologies() { }

	public void set_Modes(SimulationModes value) { }

	public void set_Stages(SimulationStages value) { }

	public void set_Topologies(Topologies value) { }

}

