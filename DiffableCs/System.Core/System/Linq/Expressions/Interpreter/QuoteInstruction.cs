namespace System.Linq.Expressions.Interpreter;

internal sealed class QuoteInstruction : Instruction
{
	private abstract class CastInstructionNoT : CastInstruction
	{
		private sealed class GetHashCodeClass : NullableMethodCallInstruction
		{

			public GetHashCodeClass() { }

			public override int Run(InterpretedFrame frame) { }

		}

		private sealed class Ref : CastInstructionNoT
		{

			public Ref(Type t) { }

			protected override void ConvertNull(InterpretedFrame frame) { }

		}

		private readonly Type _t; //Field offset: 0x10

		protected CastInstructionNoT(Type t) { }

		protected abstract void ConvertNull(InterpretedFrame frame) { }

		public static CastInstruction Create(Type t) { }

		public override int Run(InterpretedFrame frame) { }

	}

	private readonly Expression _operand; //Field offset: 0x10
	private readonly Dictionary<ParameterExpression, LocalVariable> _hoistedVariables; //Field offset: 0x18

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	public QuoteInstruction(Expression operand, Dictionary<ParameterExpression, LocalVariable> hoistedVariables) { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

}

