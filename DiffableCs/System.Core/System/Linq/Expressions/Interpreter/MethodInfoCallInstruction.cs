namespace System.Linq.Expressions.Interpreter;

internal class MethodInfoCallInstruction : CallInstruction
{
	protected readonly MethodInfo _target; //Field offset: 0x10
	protected readonly int _argumentCount; //Field offset: 0x18

	public override int ArgumentCount
	{
		 get { } //Length: 8
	}

	public override int ProducedStack
	{
		 get { } //Length: 120
	}

	internal MethodInfoCallInstruction(MethodInfo target, int argumentCount) { }

	public override int get_ArgumentCount() { }

	public override int get_ProducedStack() { }

	protected object[] GetArgs(InterpretedFrame frame, int first, int skip) { }

	public override int Run(InterpretedFrame frame) { }

	public override string ToString() { }

}

