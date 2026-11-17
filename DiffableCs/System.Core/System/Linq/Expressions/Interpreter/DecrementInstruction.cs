namespace System.Linq.Expressions.Interpreter;

internal abstract class DecrementInstruction : Instruction
{
	private sealed class AndBoolean : AndInstruction
	{

		public AndBoolean() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementInt16 : DecrementInstruction
	{

		public DecrementInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementInt32 : DecrementInstruction
	{

		public DecrementInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementInt64 : DecrementInstruction
	{

		public DecrementInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementSingle : DecrementInstruction
	{

		public DecrementSingle() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementUInt16 : DecrementInstruction
	{

		public DecrementUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementUInt32 : DecrementInstruction
	{

		public DecrementUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class DecrementUInt64 : DecrementInstruction
	{

		public DecrementUInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_Int16; //Field offset: 0x0
	private static Instruction s_Int32; //Field offset: 0x8
	private static Instruction s_Int64; //Field offset: 0x10
	private static Instruction s_UInt16; //Field offset: 0x18
	private static Instruction s_UInt32; //Field offset: 0x20
	private static Instruction s_UInt64; //Field offset: 0x28
	private static Instruction s_Single; //Field offset: 0x30
	private static Instruction s_Double; //Field offset: 0x38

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

	private DecrementInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

