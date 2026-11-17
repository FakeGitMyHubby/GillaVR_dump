namespace System.Data;

internal abstract class AutoIncrementValue
{
	[CompilerGenerated]
	private bool <Auto>k__BackingField; //Field offset: 0x10

	internal bool Auto
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	internal abstract object Current
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal abstract Type DataType
	{
		 get { } //Length: 0
	}

	internal abstract long Seed
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	internal abstract long Step
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	protected AutoIncrementValue() { }

	internal AutoIncrementValue Clone() { }

	[CompilerGenerated]
	internal bool get_Auto() { }

	internal abstract object get_Current() { }

	internal abstract Type get_DataType() { }

	internal abstract long get_Seed() { }

	internal abstract long get_Step() { }

	internal abstract void MoveAfter() { }

	[CompilerGenerated]
	internal void set_Auto(bool value) { }

	internal abstract void set_Current(object value) { }

	internal abstract void set_Seed(long value) { }

	internal abstract void set_Step(long value) { }

	internal abstract void SetCurrent(object value, IFormatProvider formatProvider) { }

	internal abstract void SetCurrentAndIncrement(object value) { }

}

