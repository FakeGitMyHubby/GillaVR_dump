namespace System.Linq.Expressions.Interpreter;

internal class BranchInstruction : OffsetInstruction
{
	private static Instruction[][][] s_caches; //Field offset: 0x0
	internal readonly bool _hasResult; //Field offset: 0x14
	internal readonly bool _hasValue; //Field offset: 0x15

	public override Instruction[] Cache
	{
		 get { } //Length: 600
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

	internal BranchInstruction() { }

	public BranchInstruction(bool hasResult, bool hasValue) { }

	public override Instruction[] get_Cache() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

