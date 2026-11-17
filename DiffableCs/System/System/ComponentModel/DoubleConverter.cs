namespace System.ComponentModel;

public class DoubleConverter : BaseNumberConverter
{

	internal override bool AllowHex
	{
		 get { } //Length: 8
	}

	internal override Type TargetType
	{
		 get { } //Length: 48
	}

	public DoubleConverter() { }

	internal override object FromString(string value, int radix) { }

	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	internal override bool get_AllowHex() { }

	internal override Type get_TargetType() { }

	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

}

