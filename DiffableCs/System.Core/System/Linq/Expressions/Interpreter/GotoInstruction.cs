namespace System.Linq.Expressions.Interpreter;

internal sealed class GotoInstruction : IndexedBranchInstruction
{
	private static readonly GotoInstruction[] s_cache; //Field offset: 0x0
	private readonly bool _hasResult; //Field offset: 0x14
	private readonly bool _hasValue; //Field offset: 0x15
	private readonly bool _labelTargetGetsValue; //Field offset: 0x16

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

	private static GotoInstruction() { }

	private GotoInstruction(int targetIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	internal static GotoInstruction Create(int labelIndex, bool hasResult, bool hasValue, bool labelTargetGetsValue) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

