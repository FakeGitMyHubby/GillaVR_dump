namespace System.ComponentModel;

public class ArrayConverter : CollectionConverter
{
	private sealed class ListEntry
	{
		internal ListEntry _next; //Field offset: 0x10
		internal object _key; //Field offset: 0x18
		internal Delegate _handler; //Field offset: 0x20

		public ListEntry(object key, Delegate handler, ListEntry next) { }

	}


	public ArrayConverter() { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	public override bool GetPropertiesSupported(ITypeDescriptorContext context) { }

}

