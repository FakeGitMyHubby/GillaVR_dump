namespace System.ComponentModel;

public class DecimalConverter : BaseNumberConverter
{

	internal override bool AllowHex
	{
		 get { } //Length: 8
	}

	internal override Type TargetType
	{
		 get { } //Length: 96
	}

	public DecimalConverter() { }

	public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType) { }

	public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType) { }

	internal override object FromString(string value, int radix) { }

	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	internal override bool get_AllowHex() { }

	internal override Type get_TargetType() { }

	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

}

