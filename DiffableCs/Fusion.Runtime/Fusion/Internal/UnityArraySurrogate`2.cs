namespace Fusion.Internal;

public abstract class UnityArraySurrogate`2 : UnitySurrogateBase
{

	public abstract T[] DataProperty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected UnityArraySurrogate`2() { }

	public abstract T[] get_DataProperty() { }

	public override void Init(int capacity) { }

	public override void Read(int* data, int capacity) { }

	public abstract void set_DataProperty(T[] value) { }

	public override void Write(int* data, int capacity) { }

}

