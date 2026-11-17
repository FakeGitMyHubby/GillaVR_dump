namespace System.Linq.Expressions.Interpreter;

internal sealed class LocalVariables
{
	internal sealed class MutableBox : InitializeLocalInstruction
	{
		private readonly Type _type; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal MutableBox(int index, Type type) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private readonly HybridReferenceDictionary<ParameterExpression, VariableScope> _variables; //Field offset: 0x10
	private Dictionary<ParameterExpression, LocalVariable> _closureVariables; //Field offset: 0x18
	private int _localCount; //Field offset: 0x20
	private int _maxLocalCount; //Field offset: 0x24

	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
	{
		 get { } //Length: 8
	}

	public int LocalCount
	{
		 get { } //Length: 8
	}

	public LocalVariables() { }

	internal LocalVariable AddClosureVariable(ParameterExpression variable) { }

	internal void Box(ParameterExpression variable, InstructionList instructions) { }

	public LocalDefinition DefineLocal(ParameterExpression variable, int start) { }

	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	public int get_LocalCount() { }

	public bool TryGetLocalOrClosure(ParameterExpression var, out LocalVariable local) { }

	public void UndefineLocal(LocalDefinition definition, int end) { }

}

