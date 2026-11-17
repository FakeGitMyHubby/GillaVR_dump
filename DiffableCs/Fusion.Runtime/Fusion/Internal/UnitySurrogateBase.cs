namespace Fusion.Internal;

public abstract class UnitySurrogateBase : Action<RebindingOperation>
{

	protected UnitySurrogateBase() { }

	public abstract void Init(int capacity) { }

	public abstract void Read(int* data, int capacity) { }

	public abstract void Write(int* data, int capacity) { }

}

