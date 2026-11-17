namespace System.Linq.Expressions.Interpreter;

internal sealed class StringSwitchInstruction : Instruction
{
	private readonly Dictionary<string, int> _cases; //Field offset: 0x10
	private readonly StrongBox<int> _nullCase; //Field offset: 0x18

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	internal StringSwitchInstruction(Dictionary<string, int> cases, StrongBox<int> nullCase) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

