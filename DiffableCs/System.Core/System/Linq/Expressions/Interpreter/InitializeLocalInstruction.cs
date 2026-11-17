namespace System.Linq.Expressions.Interpreter;

internal abstract class InitializeLocalInstruction : LocalAccessInstruction
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass74_0
	{
		public MethodInfo targetMethod; //Field offset: 0x10
		public Type delegateType; //Field offset: 0x18

		public <>c__DisplayClass74_0() { }

		internal Delegate <MakeRunDelegateCtor>b__0(LightLambda lambda) { }

	}

	internal sealed class ImmutableBox : InitializeLocalInstruction
	{
		private readonly object _defaultValue; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal ImmutableBox(int index, object defaultValue) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ImmutableRefBox : InitializeLocalInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal ImmutableRefBox(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ImmutableValue : InitializeLocalInstruction, IComparable<T>
	{
		private readonly object _defaultValue; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal ImmutableValue(int index, object defaultValue) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class MutableValue : InitializeLocalInstruction, IComparable<T>
	{
		private readonly Type _type; //Field offset: 0x18

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal MutableValue(int index, Type type) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class Parameter : InitializeLocalInstruction, T
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal Parameter(int index) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class ParameterBox : InitializeLocalInstruction
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		public ParameterBox(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}

	internal sealed class Reference : InitializeLocalInstruction, T
	{

		public override string InstructionName
		{
			 get { } //Length: 64
		}

		internal Reference(int index) { }

		public Instruction BoxIfIndexMatches(int index) { }

		public override string get_InstructionName() { }

		public override int Run(InterpretedFrame frame) { }

	}


	internal InitializeLocalInstruction(int index) { }

}

