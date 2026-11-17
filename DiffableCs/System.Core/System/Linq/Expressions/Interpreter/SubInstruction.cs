namespace System.Linq.Expressions.Interpreter;

internal abstract class SubInstruction : Instruction
{
	private sealed class RightShiftUInt64 : RightShiftInstruction
	{

		public RightShiftUInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubInt16 : SubInstruction
	{

		public SubInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubInt32 : SubInstruction
	{

		public SubInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubInt64 : SubInstruction
	{

		public SubInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubSingle : SubInstruction
	{

		public SubSingle() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubUInt16 : SubInstruction
	{

		public SubUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubUInt32 : SubInstruction
	{

		public SubUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class SubUInt64 : SubInstruction
	{

		public SubUInt64() { }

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

	private SubInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

