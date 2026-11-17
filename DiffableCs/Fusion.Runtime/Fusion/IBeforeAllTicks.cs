namespace Fusion;

public interface IBeforeAllTicks : Action<IMECompositionString>
{

	public void BeforeAllTicks(bool resimulation, int tickCount) { }

}

