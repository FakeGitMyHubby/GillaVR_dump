namespace System.Linq.Expressions.Interpreter;

internal sealed class EnterExceptionHandlerInstruction : Instruction
{
	internal static readonly EnterExceptionHandlerInstruction Void; //Field offset: 0x0
	internal static readonly EnterExceptionHandlerInstruction NonVoid; //Field offset: 0x8
	private readonly bool _hasValue; //Field offset: 0x10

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

	private static EnterExceptionHandlerInstruction() { }

	private EnterExceptionHandlerInstruction(bool hasValue) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	[ExcludeFromCodeCoverage]
	public override int Run(InterpretedFrame frame) { }

}

