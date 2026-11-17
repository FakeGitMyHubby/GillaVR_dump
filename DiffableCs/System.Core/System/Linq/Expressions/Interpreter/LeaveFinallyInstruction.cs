namespace System.Linq.Expressions.Interpreter;

internal sealed class LeaveFinallyInstruction : Instruction
{
	internal static readonly Instruction Instance; //Field offset: 0x0

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	private static LeaveFinallyInstruction() { }

	private LeaveFinallyInstruction() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

