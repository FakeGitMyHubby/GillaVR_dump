namespace System.Linq.Expressions.Interpreter;

internal abstract class ExclusiveOrInstruction : Instruction
{
	private sealed class EqualDoubleLiftedToNull : EqualInstruction
	{

		public EqualDoubleLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrByte : ExclusiveOrInstruction
	{

		public ExclusiveOrByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrInt16 : ExclusiveOrInstruction
	{

		public ExclusiveOrInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrInt32 : ExclusiveOrInstruction
	{

		public ExclusiveOrInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrInt64 : ExclusiveOrInstruction
	{

		public ExclusiveOrInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrSByte : ExclusiveOrInstruction
	{

		public ExclusiveOrSByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrUInt16 : ExclusiveOrInstruction
	{

		public ExclusiveOrUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrUInt32 : ExclusiveOrInstruction
	{

		public ExclusiveOrUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ExclusiveOrUInt64 : ExclusiveOrInstruction
	{

		public ExclusiveOrUInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_SByte; //Field offset: 0x0
	private static Instruction s_Int16; //Field offset: 0x8
	private static Instruction s_Int32; //Field offset: 0x10
	private static Instruction s_Int64; //Field offset: 0x18
	private static Instruction s_Byte; //Field offset: 0x20
	private static Instruction s_UInt16; //Field offset: 0x28
	private static Instruction s_UInt32; //Field offset: 0x30
	private static Instruction s_UInt64; //Field offset: 0x38
	private static Instruction s_Boolean; //Field offset: 0x40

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

	private ExclusiveOrInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

