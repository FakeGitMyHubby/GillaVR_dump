namespace System.ComponentModel;

public class NullableConverter : TypeConverter
{
	private readonly Type <NullableType>k__BackingField; //Field offset: 0x10
	private readonly Type <UnderlyingType>k__BackingField; //Field offset: 0x18
	private readonly TypeConverter <UnderlyingTypeConverter>k__BackingField; //Field offset: 0x20

	public Type NullableType
	{
		 get { } //Length: 8
	}

	public Type UnderlyingType
	{
		 get { } //Length: 8
	}

	public TypeConverter UnderlyingTypeConverter
	{
		 get { } //Length: 8
	}

	public NullableConverter(Type type) { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues) { }

	public Type get_NullableType() { }

	public Type get_UnderlyingType() { }

	public TypeConverter get_UnderlyingTypeConverter() { }

	public override bool GetCreateInstanceSupported(ITypeDescriptorContext context) { }

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	public override bool GetPropertiesSupported(ITypeDescriptorContext context) { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	public override bool IsValid(ITypeDescriptorContext context, object value) { }

}

