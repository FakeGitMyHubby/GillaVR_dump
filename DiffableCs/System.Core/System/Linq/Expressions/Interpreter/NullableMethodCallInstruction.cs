namespace System.Linq.Expressions.Interpreter;

internal abstract class NullableMethodCallInstruction : Instruction
{
	private sealed class EqualsClass : NullableMethodCallInstruction
	{

		public override int ConsumedStack
		{
			 get { } //Length: 8
		}

		public EqualsClass() { }

		public override int get_ConsumedStack() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class GetValue : NullableMethodCallInstruction
	{

		public GetValue() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class GetValueOrDefault : NullableMethodCallInstruction
	{
		private readonly Type _defaultValueType; //Field offset: 0x10

		public GetValueOrDefault(MethodInfo mi) { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class GetValueOrDefault1 : NullableMethodCallInstruction
	{

		public override int ConsumedStack
		{
			 get { } //Length: 8
		}

		public GetValueOrDefault1() { }

		public override int get_ConsumedStack() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class HasValue : NullableMethodCallInstruction
	{

		public HasValue() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfUInt64 : SubOvfInstruction
	{

		public SubOvfUInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class ToStringClass : NullableMethodCallInstruction
	{

		public ToStringClass() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static NullableMethodCallInstruction s_hasValue; //Field offset: 0x0
	private static NullableMethodCallInstruction s_value; //Field offset: 0x8
	private static NullableMethodCallInstruction s_equals; //Field offset: 0x10
	private static NullableMethodCallInstruction s_getHashCode; //Field offset: 0x18
	private static NullableMethodCallInstruction s_getValueOrDefault1; //Field offset: 0x20
	private static NullableMethodCallInstruction s_toString; //Field offset: 0x28

	public override int ConsumedStack
	{
		 get { } //Length: 8
	}

	public override string InstructionName
	{
		 get { } //Length: 64
	}

	public override int ProducedStack
	{
		 get { } //Length: 8
	}

	private NullableMethodCallInstruction() { }

	public static Instruction Create(string method, int argCount, MethodInfo mi) { }

	public static Instruction CreateGetValue() { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

