namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterFaultInstruction : IndexedBranchInstruction
{
	private static readonly EnterFaultInstruction[] s_cache; //Field offset: 0x0

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	private static EnterFaultInstruction() { }

	private EnterFaultInstruction(int labelIndex) { }

	internal static EnterFaultInstruction Create(int labelIndex) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

