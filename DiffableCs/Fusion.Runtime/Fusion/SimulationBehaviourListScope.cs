namespace Fusion;

public struct SimulationBehaviourListScope : Action<InputUpdateType>
{
	private BehaviourList _list; //Field offset: 0x0

	internal SimulationBehaviourListScope(BehaviourList list) { }

	public void Dispose() { }

}

