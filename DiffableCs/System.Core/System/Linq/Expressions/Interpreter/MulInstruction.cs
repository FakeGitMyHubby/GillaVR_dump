namespace System.Linq.Expressions.Interpreter;

internal abstract class MulInstruction : Instruction
{
	private sealed class ModuloDouble : ModuloInstruction
	{

		public ModuloDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulInt16 : MulInstruction
	{

		public MulInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulInt32 : MulInstruction
	{

		public MulInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulInt64 : MulInstruction
	{

		public MulInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulSingle : MulInstruction
	{

		public MulSingle() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulUInt16 : MulInstruction
	{

		public MulUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulUInt32 : MulInstruction
	{

		public MulUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class MulUInt64 : MulInstruction
	{

		public MulUInt64() { }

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

	private MulInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

