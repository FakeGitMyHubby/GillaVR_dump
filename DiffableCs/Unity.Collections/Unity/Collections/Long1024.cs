namespace Unity.Collections;

internal struct Long1024 : FixedList512Bytes<T>
{
	internal Long512 f0; //Field offset: 0x0
	internal Long512 f1; //Field offset: 0x1000

	public int Length
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public long ElementAt(int index) { }

	public int get_Length() { }

	public void set_Length(int value) { }

}

