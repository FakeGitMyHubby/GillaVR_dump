namespace System.Linq.Expressions.Interpreter;

internal sealed class CoalescingBranchInstruction : OffsetInstruction
{
	private static Instruction[] s_cache; //Field offset: 0x0

	public override Instruction[] Cache
	{
		 get { } //Length: 148
	}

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

	public CoalescingBranchInstruction() { }

	public override Instruction[] get_Cache() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

