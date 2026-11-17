namespace System.Linq.Expressions.Interpreter;

internal sealed class StoreLocalBoxedInstruction : LocalAccessInstruction
{

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	internal StoreLocalBoxedInstruction(int index) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

