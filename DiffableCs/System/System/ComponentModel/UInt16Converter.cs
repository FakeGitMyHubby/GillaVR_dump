namespace System.ComponentModel;

public class UInt16Converter : BaseNumberConverter
{

	internal override Type TargetType
	{
		 get { } //Length: 48
	}

	public UInt16Converter() { }

	internal override object FromString(string value, int radix) { }

	internal override object FromString(string value, NumberFormatInfo formatInfo) { }

	internal override Type get_TargetType() { }

	internal override string ToString(object value, NumberFormatInfo formatInfo) { }

}

