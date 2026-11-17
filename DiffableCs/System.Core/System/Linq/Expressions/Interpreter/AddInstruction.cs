namespace System.Linq.Expressions.Interpreter;

internal abstract class AddInstruction : Instruction
{
	[CompilerGenerated]
	private sealed class <>c__3`2
	{
		public static readonly <>c__3<T1, T2> <>9; //Field offset: 0x0
		public static Func<object, object> <>9__3_0; //Field offset: 0x0

		private static <>c__3`2() { }

		public <>c__3`2() { }

		internal object <RunOnEmptyStack>b__3_0(object s) { }

	}

	private sealed class AddInt16 : AddInstruction
	{

		public AddInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddInt32 : AddInstruction
	{

		public AddInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddInt64 : AddInstruction
	{

		public AddInt64() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddSingle : AddInstruction
	{

		public AddSingle() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddUInt16 : AddInstruction
	{

		public AddUInt16() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddUInt32 : AddInstruction
	{

		public AddUInt32() { }

		public override int Run(InterpretedFrame frame) { }

	}

	private sealed class AddUInt64 : AddInstruction
	{

		public AddUInt64() { }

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

	private AddInstruction() { }

	public static Instruction Create(Type type) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

}

