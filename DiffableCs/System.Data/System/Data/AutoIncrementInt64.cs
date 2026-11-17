namespace System.Data;

internal sealed class AutoIncrementInt64 : AutoIncrementValue
{
	private long _current; //Field offset: 0x18
	private long _seed; //Field offset: 0x20
	private long _step; //Field offset: 0x28

	internal override object Current
	{
		 get { } //Length: 40
		 set { } //Length: 72
	}

	internal override Type DataType
	{
		 get { } //Length: 48
	}

	internal override long Seed
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	internal override long Step
	{
		 get { } //Length: 8
		 set { } //Length: 128
	}

	public AutoIncrementInt64() { }

	private bool BoundaryCheck(BigInteger value) { }

	internal override object get_Current() { }

	internal override Type get_DataType() { }

	internal override long get_Seed() { }

	internal override long get_Step() { }

	internal override void MoveAfter() { }

	internal override void set_Current(object value) { }

	internal override void set_Seed(long value) { }

	internal override void set_Step(long value) { }

	internal override void SetCurrent(object value, IFormatProvider formatProvider) { }

	internal override void SetCurrentAndIncrement(object value) { }

}

