namespace System.Linq.Expressions.Interpreter;

internal abstract class NegateCheckedInstruction : Instruction
{
	private sealed class NegateCheckedInt16 : NegateCheckedInstruction
	{

		public NegateCheckedInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class NegateCheckedInt32 : NegateCheckedInstruction
	{

		public NegateCheckedInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class NegateDouble : NegateInstruction
	{

		public NegateDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_Int16; //Field offset: 0x0
	private static Instruction s_Int32; //Field offset: 0x8
	private static Instruction s_Int64; //Field offset: 0x10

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

	private NegateCheckedInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

