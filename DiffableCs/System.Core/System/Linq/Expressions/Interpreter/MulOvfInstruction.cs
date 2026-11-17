namespace System.Linq.Expressions.Interpreter;

internal abstract class MulOvfInstruction : Instruction
{
	private sealed class MulDouble : MulInstruction
	{

		public MulDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulOvfInt16 : MulOvfInstruction
	{

		public MulOvfInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulOvfInt32 : MulOvfInstruction
	{

		public MulOvfInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulOvfInt64 : MulOvfInstruction
	{

		public MulOvfInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulOvfUInt16 : MulOvfInstruction
	{

		public MulOvfUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulOvfUInt32 : MulOvfInstruction
	{

		public MulOvfUInt32() { }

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

	private MulOvfInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

