namespace SouthPointe.Serialization.MessagePack;

public sealed class Lazy`1
{
	private readonly object padlock; //Field offset: 0x0
	private readonly Func<T> createValue; //Field offset: 0x0
	private bool isValueCreated; //Field offset: 0x0
	private T value; //Field offset: 0x0

	public bool IsValueCreated
	{
		 get { } //Length: 240
	}

	public T Value
	{
		 get { } //Length: 308
	}

	public Lazy`1(Func<T> createValue) { }

	public bool get_IsValueCreated() { }

	public T get_Value() { }

	public override string ToString() { }

}

