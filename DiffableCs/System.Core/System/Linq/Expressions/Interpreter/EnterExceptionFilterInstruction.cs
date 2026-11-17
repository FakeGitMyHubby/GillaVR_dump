namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterExceptionFilterInstruction : Instruction
{
	internal static readonly EnterExceptionFilterInstruction Instance; //Field offset: 0x0

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	private static EnterExceptionFilterInstruction() { }

	private EnterExceptionFilterInstruction() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	[ExcludeFromCodeCoverage]
	public override int Run(InterpretedFrame frame) { }

}

