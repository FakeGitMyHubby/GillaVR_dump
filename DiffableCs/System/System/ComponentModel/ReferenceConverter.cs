namespace System.ComponentModel;

public class ReferenceConverter : TypeConverter
{
	private class PropertyDescriptorEnumerator : T, IEquatable<T>
	{
		private PropertyDescriptorCollection _owner; //Field offset: 0x10
		private int _index; //Field offset: 0x18

		public object Current
		{
			 get { } //Length: 100
		}

		public DictionaryEntry Entry
		{
			 get { } //Length: 104
		}

		public object Key
		{
			 get { } //Length: 60
		}

		public object Value
		{
			 get { } //Length: 60
		}

		public PropertyDescriptorEnumerator(PropertyDescriptorCollection owner) { }

		public object get_Current() { }

		public DictionaryEntry get_Entry() { }

		public object get_Key() { }

		public object get_Value() { }

		public bool MoveNext() { }

		public void Reset() { }

	}

	private static readonly string s_none; //Field offset: 0x0
	private Type _type; //Field offset: 0x10

	private static ReferenceConverter() { }

	public ReferenceConverter(Type type) { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	protected virtual bool IsValueAllowed(ITypeDescriptorContext context, object value) { }

}

