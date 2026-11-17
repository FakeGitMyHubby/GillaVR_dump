namespace System.Resources;

internal struct ResourceLocator
{
	internal object _value; //Field offset: 0x0
	internal int _dataPos; //Field offset: 0x8

	internal int DataPosition
	{
		 get { } //Length: 8
	}

	internal object Value
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal ResourceLocator(int dataPos, object value) { }

	internal static bool CanCache(ResourceTypeCode value) { }

	internal int get_DataPosition() { }

	internal object get_Value() { }

	internal void set_Value(object value) { }

}

