namespace Fusion.Internal;

public abstract class UnityValueSurrogate`2 : UnitySurrogateBase, InputFeatureUsage<Quaternion>, T
{

	public abstract T DataProperty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected UnityValueSurrogate`2() { }

	public abstract T get_DataProperty() { }

	public override void Init(int capacity) { }

	public override void Read(int* data, int capacity) { }

	public abstract void set_DataProperty(T value) { }

	public override void Write(int* data, int capacity) { }

}

