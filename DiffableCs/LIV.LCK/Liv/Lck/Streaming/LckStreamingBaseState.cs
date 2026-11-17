namespace Liv.Lck.Streaming;

public abstract class LckStreamingBaseState
{

	protected LckStreamingBaseState() { }

	public abstract void EnterState(LckStreamingController controller) { }

}

