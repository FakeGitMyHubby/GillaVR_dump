namespace System.Linq.Expressions.Interpreter;

internal class ByRefNewInstruction : NewInstruction
{
	private readonly ByRefUpdater[] _byrefArgs; //Field offset: 0x20

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	internal ByRefNewInstruction(ConstructorInfo target, int argumentCount, ByRefUpdater[] byrefArgs) { }

	public override string get_InstructionName() { }

	public sealed override int Run(InterpretedFrame frame) { }

}

