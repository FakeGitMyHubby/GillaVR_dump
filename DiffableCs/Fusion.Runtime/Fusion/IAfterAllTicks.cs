namespace Fusion;

public interface IAfterAllTicks : Action<ILckCamera>
{

	public void AfterAllTicks(bool resimulation, int tickCount) { }

}

