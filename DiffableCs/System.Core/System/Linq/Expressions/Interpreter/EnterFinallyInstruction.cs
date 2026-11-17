namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterFinallyInstruction : IndexedBranchInstruction
{
	private static readonly EnterFinallyInstruction[] s_cache; //Field offset: 0x0

	public override int ConsumedContinuations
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

	private static EnterFinallyInstruction() { }

	private EnterFinallyInstruction(int labelIndex) { }

	internal static EnterFinallyInstruction Create(int labelIndex) { }

	public override int get_ConsumedContinuations() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

