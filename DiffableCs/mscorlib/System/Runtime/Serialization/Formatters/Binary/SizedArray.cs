namespace System.Runtime.Serialization.Formatters.Binary;

internal sealed class SizedArray : IDictionary<string, Command>
{
	internal object[] objects; //Field offset: 0x10
	internal object[] negObjects; //Field offset: 0x18

	internal object Item
	{
		 get { } //Length: 116
		 set { } //Length: 272
	}

	internal SizedArray() { }

	internal SizedArray(int length) { }

	private SizedArray(SizedArray sizedArray) { }

	public object Clone() { }

	internal object get_Item(int index) { }

	internal void IncreaseCapacity(int index) { }

	internal void set_Item(int index, object value) { }

}

