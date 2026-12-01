namespace Fusion.Internal;

public abstract class UnitySurrogateBase : T
{

	protected UnitySurrogateBase() { }

	public abstract void Init(int capacity) { }

	public abstract void Read(int* data, int capacity) { }

	public abstract void Write(int* data, int capacity) { }

}

