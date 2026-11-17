namespace System.Linq.Expressions.Interpreter;

internal sealed class LoadStaticFieldInstruction : FieldInstruction
{

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	public LoadStaticFieldInstruction(FieldInfo field) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

