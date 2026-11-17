namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterTryFaultInstruction : IndexedBranchInstruction
{
	private TryFaultHandler _tryHandler; //Field offset: 0x18

	internal TryFaultHandler Handler
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedContinuations
	{
		 get { } //Length: 8
	}

	internal EnterTryFaultInstruction(int targetIndex) { }

	internal TryFaultHandler get_Handler() { }

	public override string get_InstructionName() { }

	public override int get_ProducedContinuations() { }

	public override int Run(InterpretedFrame frame) { }

	internal void SetTryHandler(TryFaultHandler tryHandler) { }

}

