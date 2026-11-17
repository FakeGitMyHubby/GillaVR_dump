namespace System.Linq.Expressions.Interpreter;

internal sealed class ParameterByRefUpdater : ByRefUpdater
{
	private readonly LocalVariable _parameter; //Field offset: 0x18

	public ParameterByRefUpdater(LocalVariable parameter, int argumentIndex) { }

	public override void Update(InterpretedFrame frame, object value) { }

}

