namespace System.Linq.Expressions.Interpreter;

internal sealed class TypeEqualsInstruction : Instruction
{
	public static readonly TypeEqualsInstruction Instance; //Field offset: 0x0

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

	private static TypeEqualsInstruction() { }

	private TypeEqualsInstruction() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

