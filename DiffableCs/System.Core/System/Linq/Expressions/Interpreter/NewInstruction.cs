namespace System.Linq.Expressions.Interpreter;

internal class NewInstruction : Instruction
{
	protected readonly ConstructorInfo _constructor; //Field offset: 0x10
	protected readonly int _argumentCount; //Field offset: 0x18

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

	public NewInstruction(ConstructorInfo constructor, int argumentCount) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	protected object[] GetArgs(InterpretedFrame frame, int first) { }

	public override int Run(InterpretedFrame frame) { }

	public override string ToString() { }

}

