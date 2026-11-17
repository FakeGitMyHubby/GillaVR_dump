namespace System.Linq.Expressions.Interpreter;

internal abstract class RightShiftInstruction : Instruction
{
	private sealed class OrBoolean : OrInstruction
	{

		public OrBoolean() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftByte : RightShiftInstruction
	{

		public RightShiftByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftInt16 : RightShiftInstruction
	{

		public RightShiftInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftInt32 : RightShiftInstruction
	{

		public RightShiftInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftInt64 : RightShiftInstruction
	{

		public RightShiftInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftSByte : RightShiftInstruction
	{

		public RightShiftSByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftUInt16 : RightShiftInstruction
	{

		public RightShiftUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class RightShiftUInt32 : RightShiftInstruction
	{

		public RightShiftUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_SByte; //Field offset: 0x0
	private static Instruction s_Int16; //Field offset: 0x8
	private static Instruction s_Int32; //Field offset: 0x10
	private static Instruction s_Int64; //Field offset: 0x18
	private static Instruction s_Byte; //Field offset: 0x20
	private static Instruction s_UInt16; //Field offset: 0x28
	private static Instruction s_UInt32; //Field offset: 0x30
	private static Instruction s_UInt64; //Field offset: 0x38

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

	private RightShiftInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

