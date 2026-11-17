namespace System.Linq.Expressions.Interpreter;

internal abstract class NumericConvertInstruction : Instruction
{
	internal sealed class Checked : NumericConvertInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		public Checked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

		protected override object Convert(object obj) { }

		private object ConvertDouble(double obj) { }

		private object ConvertInt32(int obj) { }

		private object ConvertInt64(long obj) { }

		private object ConvertUInt64(ulong obj) { }

		public override string get_InstructionName() { }

	}

	private sealed class NotSByte : NotInstruction
	{

		public NotSByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class Unchecked : NumericConvertInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		public Unchecked(TypeCode from, TypeCode to, bool isLiftedToNull) { }

		protected override object Convert(object obj) { }

		private object ConvertDouble(double obj) { }

		private object ConvertInt32(int obj) { }

		private object ConvertInt64(long obj) { }

		private object ConvertUInt64(ulong obj) { }

		public override string get_InstructionName() { }

	}

	internal readonly TypeCode _from; //Field offset: 0x10
	internal readonly TypeCode _to; //Field offset: 0x14
	private readonly bool _isLiftedToNull; //Field offset: 0x18

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	protected NumericConvertInstruction(TypeCode from, TypeCode to, bool isLiftedToNull) { }

	protected abstract object Convert(object obj) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public sealed override int Run(InterpretedFrame frame) { }

	public override string ToString() { }

}

