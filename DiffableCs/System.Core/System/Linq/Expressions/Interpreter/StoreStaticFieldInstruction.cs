namespace System.Linq.Expressions.Interpreter;

internal sealed class StoreStaticFieldInstruction : FieldInstruction
{

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public StoreStaticFieldInstruction(FieldInfo field) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int Run(InterpretedFrame frame) { }

}

