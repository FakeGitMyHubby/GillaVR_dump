namespace System.ComponentModel;

public class Int64Converter : BaseNumberConverter
{

	internal override Type TargetType
	{
		 get { } //Length: 48
	}

	public Int64Converter() { }

	internal override object FromString(string value, int radix) { }

	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	internal override Type get_TargetType() { }

	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

}

