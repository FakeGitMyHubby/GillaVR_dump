namespace System.ComponentModel;

public class NullableConverter : TypeConverter
{
	[CompilerGenerated]
	private readonly Type <NullableType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Type <UnderlyingType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly TypeConverter <UnderlyingTypeConverter>k__BackingField; //Field offset: 0x20

	public Type NullableType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public Type UnderlyingType
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public TypeConverter UnderlyingTypeConverter
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public NullableConverter(Type type) { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues) { }

	[CompilerGenerated]
	public Type get_NullableType() { }

	[CompilerGenerated]
	public Type get_UnderlyingType() { }

	[CompilerGenerated]
	public TypeConverter get_UnderlyingTypeConverter() { }

	public override bool GetCreateInstanceSupported(ITypeDescriptorContext context) { }

	public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes) { }

	public override bool GetPropertiesSupported(ITypeDescriptorContext context) { }

	public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesExclusive(ITypeDescriptorContext context) { }

	public override bool GetStandardValuesSupported(ITypeDescriptorContext context) { }

	public override bool IsValid(ITypeDescriptorContext context, object value) { }

}

