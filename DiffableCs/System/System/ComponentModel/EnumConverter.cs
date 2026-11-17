namespace System.ComponentModel;

public class EnumConverter : TypeConverter
{
	private StandardValuesCollection values; //Field offset: 0x10
	private Type type; //Field offset: 0x18

	protected virtual IComparer Comparer
	{
		 get { } //Length: 88
	}

	protected Type EnumType
	{
		 get { } //Length: 8
	}

	protected StandardValuesCollection Values
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public EnumConverter(Type type) { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	protected virtual IComparer get_Comparer() { }

	protected Type get_EnumType() { }

	protected StandardValuesCollection get_Values() { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	public override bool IsValid(ITypeDescriptorContext context, object value) { }

	protected void set_Values(StandardValuesCollection value) { }

}

