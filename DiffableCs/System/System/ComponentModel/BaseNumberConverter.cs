namespace System.ComponentModel;

public abstract class BaseNumberConverter : TypeConverter
{

	internal virtual bool AllowHex
	{
		 get { } //Length: 8
	}

	internal abstract Type TargetType
	{
		 get { } //Length: 0
	}

	internal BaseNumberConverter() { }

	public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType) { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	internal abstract object FromString(string value, int radix) { }

	internal abstract object FromString(string value, NumberFormatInfo formatInfo) { }

	internal virtual bool get_AllowHex() { }

	internal abstract Type get_TargetType() { }

	internal abstract string ToString(object value, NumberFormatInfo formatInfo) { }

}

