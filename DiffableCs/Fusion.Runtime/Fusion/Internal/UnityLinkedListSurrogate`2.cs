namespace Fusion.Internal;

public abstract class UnityLinkedListSurrogate`2 : UnitySurrogateBase
{
	private static IElementReaderWriter<T> _readerWriter; //Field offset: 0x0

	public abstract T[] DataProperty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	private static UnityLinkedListSurrogate`2() { }

	protected UnityLinkedListSurrogate`2() { }

	public abstract T[] get_DataProperty() { }

	public override void Init(int capacity) { }

	public override void Read(int* data, int capacity) { }

	public abstract void set_DataProperty(T[] value) { }

	public override void Write(int* data, int capacity) { }

}

