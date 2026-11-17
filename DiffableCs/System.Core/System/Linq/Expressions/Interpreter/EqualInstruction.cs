namespace System.Linq.Expressions.Interpreter;

internal abstract class EqualInstruction : Instruction
{
	private sealed class DivDouble : DivInstruction
	{

		public DivDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualBoolean : EqualInstruction
	{

		public EqualBoolean() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualBooleanLiftedToNull : EqualInstruction
	{

		public EqualBooleanLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualByte : EqualInstruction
	{

		public EqualByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualByteLiftedToNull : EqualInstruction
	{

		public EqualByteLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualChar : EqualInstruction
	{

		public EqualChar() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualCharLiftedToNull : EqualInstruction
	{

		public EqualCharLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualDouble : EqualInstruction
	{

		public EqualDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt16 : EqualInstruction
	{

		public EqualInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt16LiftedToNull : EqualInstruction
	{

		public EqualInt16LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt32 : EqualInstruction
	{

		public EqualInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt32LiftedToNull : EqualInstruction
	{

		public EqualInt32LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt64 : EqualInstruction
	{

		public EqualInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualInt64LiftedToNull : EqualInstruction
	{

		public EqualInt64LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualReference : EqualInstruction
	{

		public EqualReference() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualSByte : EqualInstruction
	{

		public EqualSByte() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualSByteLiftedToNull : EqualInstruction
	{

		public EqualSByteLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualSingle : EqualInstruction
	{

		public EqualSingle() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualSingleLiftedToNull : EqualInstruction
	{

		public EqualSingleLiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt16 : EqualInstruction
	{

		public EqualUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt16LiftedToNull : EqualInstruction
	{

		public EqualUInt16LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt32 : EqualInstruction
	{

		public EqualUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt32LiftedToNull : EqualInstruction
	{

		public EqualUInt32LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt64 : EqualInstruction
	{

		public EqualUInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class EqualUInt64LiftedToNull : EqualInstruction
	{

		public EqualUInt64LiftedToNull() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private static Instruction s_reference; //Field offset: 0x0
	private static Instruction s_Boolean; //Field offset: 0x8
	private static Instruction s_SByte; //Field offset: 0x10
	private static Instruction s_Int16; //Field offset: 0x18
	private static Instruction s_Char; //Field offset: 0x20
	private static Instruction s_Int32; //Field offset: 0x28
	private static Instruction s_Int64; //Field offset: 0x30
	private static Instruction s_Byte; //Field offset: 0x38
	private static Instruction s_UInt16; //Field offset: 0x40
	private static Instruction s_UInt32; //Field offset: 0x48
	private static Instruction s_UInt64; //Field offset: 0x50
	private static Instruction s_Single; //Field offset: 0x58
	private static Instruction s_Double; //Field offset: 0x60
	private static Instruction s_BooleanLiftedToNull; //Field offset: 0x68
	private static Instruction s_SByteLiftedToNull; //Field offset: 0x70
	private static Instruction s_Int16LiftedToNull; //Field offset: 0x78
	private static Instruction s_CharLiftedToNull; //Field offset: 0x80
	private static Instruction s_Int32LiftedToNull; //Field offset: 0x88
	private static Instruction s_Int64LiftedToNull; //Field offset: 0x90
	private static Instruction s_ByteLiftedToNull; //Field offset: 0x98
	private static Instruction s_UInt16LiftedToNull; //Field offset: 0xA0
	private static Instruction s_UInt32LiftedToNull; //Field offset: 0xA8
	private static Instruction s_UInt64LiftedToNull; //Field offset: 0xB0
	private static Instruction s_SingleLiftedToNull; //Field offset: 0xB8
	private static Instruction s_DoubleLiftedToNull; //Field offset: 0xC0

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

	private EqualInstruction() { }

	public static Instruction Create(Type type, bool liftedToNull) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

