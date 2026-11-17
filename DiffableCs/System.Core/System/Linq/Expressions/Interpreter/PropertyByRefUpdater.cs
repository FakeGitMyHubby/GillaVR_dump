namespace System.Linq.Expressions.Interpreter;

internal sealed class PropertyByRefUpdater : ByRefUpdater
{
	private readonly Nullable<LocalDefinition> _object; //Field offset: 0x18
	private readonly PropertyInfo _property; //Field offset: 0x30

	public PropertyByRefUpdater(Nullable<LocalDefinition> obj, PropertyInfo property, int argumentIndex) { }

	public override void UndefineTemps(InstructionList instructions, LocalVariables locals) { }

	public override void Update(InterpretedFrame frame, object value) { }

}

