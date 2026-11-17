namespace System.Linq.Expressions.Interpreter;

internal sealed class SetArrayItemInstruction : Instruction
{
	internal static readonly SetArrayItemInstruction Instance; //Field offset: 0x0

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	private static SetArrayItemInstruction() { }

	private SetArrayItemInstruction() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

