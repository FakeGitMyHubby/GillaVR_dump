namespace Fusion.Internal;

public abstract class UnityDictionarySurrogate`4 : UnitySurrogateBase
{
	private static IElementReaderWriter<T> _keyReaderWriter; //Field offset: 0x0
	private static IElementReaderWriter<TKeyType> _valReaderWriter; //Field offset: 0x0

	public abstract SerializableDictionary<T, TKeyType> DataProperty
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	private static UnityDictionarySurrogate`4() { }

	protected UnityDictionarySurrogate`4() { }

	public abstract SerializableDictionary<T, TKeyType> get_DataProperty() { }

	public override void Init(int capacity) { }

	public override void Read(int* data, int capacity) { }

	public abstract void set_DataProperty(SerializableDictionary<T, TKeyType> value) { }

	public override void Write(int* data, int capacity) { }

}

