namespace System.Linq.Expressions.Interpreter;

internal sealed class NewArrayInitInstruction : Instruction
{
	private readonly Type _elementType; //Field offset: 0x10
	private readonly int _elementCount; //Field offset: 0x18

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

	internal NewArrayInitInstruction(Type elementType, int elementCount) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

