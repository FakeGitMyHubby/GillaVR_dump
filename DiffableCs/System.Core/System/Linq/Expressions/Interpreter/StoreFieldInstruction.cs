namespace System.Linq.Expressions.Interpreter;

internal sealed class StoreFieldInstruction : FieldInstruction
{

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public StoreFieldInstruction(FieldInfo field) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

