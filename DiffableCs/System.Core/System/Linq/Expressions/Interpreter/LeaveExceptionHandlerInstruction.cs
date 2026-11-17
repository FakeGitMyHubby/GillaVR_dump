namespace System.Linq.Expressions.Interpreter;

internal sealed class LeaveExceptionHandlerInstruction : IndexedBranchInstruction
{
	private static readonly LeaveExceptionHandlerInstruction[] s_cache; //Field offset: 0x0
	private readonly bool _hasValue; //Field offset: 0x14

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

	private static LeaveExceptionHandlerInstruction() { }

	private LeaveExceptionHandlerInstruction(int labelIndex, bool hasValue) { }

	internal static LeaveExceptionHandlerInstruction Create(int labelIndex, bool hasValue) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

