namespace System.Linq.Expressions.Interpreter;

internal sealed class LeaveExceptionFilterInstruction : Instruction
{
	internal static readonly LeaveExceptionFilterInstruction Instance; //Field offset: 0x0

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	private static LeaveExceptionFilterInstruction() { }

	private LeaveExceptionFilterInstruction() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	[ExcludeFromCodeCoverage]
	public override int Run(InterpretedFrame frame) { }

}

