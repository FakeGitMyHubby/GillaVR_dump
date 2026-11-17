namespace System.Data;

internal sealed class AutoIncrementBigInteger : AutoIncrementValue
{
	private BigInteger _current; //Field offset: 0x18
	private long _seed; //Field offset: 0x28
	private BigInteger _step; //Field offset: 0x30

	internal override object Current
	{
		 get { } //Length: 92
		 set { } //Length: 124
	}

	internal override Type DataType
	{
		 get { } //Length: 96
	}

	internal override long Seed
	{
		 get { } //Length: 8
		 set { } //Length: 244
	}

	internal override long Step
	{
		 get { } //Length: 96
		 set { } //Length: 432
	}

	public AutoIncrementBigInteger() { }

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

