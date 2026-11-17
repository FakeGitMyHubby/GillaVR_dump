namespace System.Linq.Expressions.Interpreter;

internal sealed class ArrayByRefUpdater : ByRefUpdater
{
	private readonly LocalDefinition _array; //Field offset: 0x18
	private readonly LocalDefinition _index; //Field offset: 0x28

	public ArrayByRefUpdater(LocalDefinition array, LocalDefinition index, int argumentIndex) { }

	public override void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	public override void Update(InterpretedFrame frame, object value) { }

}

