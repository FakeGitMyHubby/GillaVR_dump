namespace System.Linq.Expressions.Interpreter;

internal abstract class SubOvfInstruction : Instruction
{
	private sealed class SubDouble : SubInstruction
	{

		public SubDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfInt16 : SubOvfInstruction
	{

		public SubOvfInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfInt32 : SubOvfInstruction
	{

		public SubOvfInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfInt64 : SubOvfInstruction
	{

		public SubOvfInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfUInt16 : SubOvfInstruction
	{

		public SubOvfUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubOvfUInt32 : SubOvfInstruction
	{

		public SubOvfUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_Int16; //Field offset: 0x0
	private static Instruction s_Int32; //Field offset: 0x8
	private static Instruction s_Int64; //Field offset: 0x10
	private static Instruction s_UInt16; //Field offset: 0x18
	private static Instruction s_UInt32; //Field offset: 0x20
	private static Instruction s_UInt64; //Field offset: 0x28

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

	private SubOvfInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

