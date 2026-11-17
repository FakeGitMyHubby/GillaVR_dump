namespace System.Linq.Expressions.Interpreter;

internal abstract class AddOvfInstruction : Instruction
{
	private sealed class AddDouble : AddInstruction
	{

		public AddDouble() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddOvfInt16 : AddOvfInstruction
	{

		public AddOvfInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddOvfInt32 : AddOvfInstruction
	{

		public AddOvfInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddOvfInt64 : AddOvfInstruction
	{

		public AddOvfInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddOvfUInt16 : AddOvfInstruction
	{

		public AddOvfUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddOvfUInt32 : AddOvfInstruction
	{

		public AddOvfUInt32() { }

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

	private AddOvfInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

