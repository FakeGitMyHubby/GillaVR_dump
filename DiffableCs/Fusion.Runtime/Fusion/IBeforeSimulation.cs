namespace Fusion;

public interface IBeforeSimulation : Action<IPanelInputProvider>
{

	public void BeforeSimulation(int forwardTickCount) { }

}

