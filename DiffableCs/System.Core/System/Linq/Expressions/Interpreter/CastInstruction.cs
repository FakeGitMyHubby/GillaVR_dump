namespace System.Linq.Expressions.Interpreter;

internal abstract class CastInstruction : Instruction
{
	private sealed class CastInstructionT`1 : CastInstruction
	{

		public CastInstructionT`1() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class Value : CastInstructionNoT
	{

		public Value(Type t) { }

		protected override void ConvertNull(InterpretedFrame frame) { }

	}

	private static CastInstruction s_Boolean; //Field offset: 0x0
	private static CastInstruction s_Byte; //Field offset: 0x8
	private static CastInstruction s_Char; //Field offset: 0x10
	private static CastInstruction s_DateTime; //Field offset: 0x18
	private static CastInstruction s_Decimal; //Field offset: 0x20
	private static CastInstruction s_Double; //Field offset: 0x28
	private static CastInstruction s_Int16; //Field offset: 0x30
	private static CastInstruction s_Int32; //Field offset: 0x38
	private static CastInstruction s_Int64; //Field offset: 0x40
	private static CastInstruction s_SByte; //Field offset: 0x48
	private static CastInstruction s_Single; //Field offset: 0x50
	private static CastInstruction s_String; //Field offset: 0x58
	private static CastInstruction s_UInt16; //Field offset: 0x60
	private static CastInstruction s_UInt32; //Field offset: 0x68
	private static CastInstruction s_UInt64; //Field offset: 0x70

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

	protected CastInstruction() { }

	public static Instruction Create(Type t) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

