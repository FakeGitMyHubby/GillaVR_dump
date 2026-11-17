namespace System.Linq.Expressions.Interpreter;

internal class ByRefMethodInfoCallInstruction : MethodInfoCallInstruction
{
	private readonly ByRefUpdater[] _byrefArgs; //Field offset: 0x20

	public override int ProducedStack
	{
		 get { } //Length: 120
	}

	internal ByRefMethodInfoCallInstruction(MethodInfo target, int argumentCount, ByRefUpdater[] byrefArgs) { }

	public override int get_ProducedStack() { }

	public sealed override int Run(InterpretedFrame frame) { }

}

