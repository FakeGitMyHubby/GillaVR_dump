namespace System.Linq.Expressions.Interpreter;

internal sealed class ThrowInstruction : Instruction
{
	internal static readonly ThrowInstruction Throw; //Field offset: 0x0
	internal static readonly ThrowInstruction VoidThrow; //Field offset: 0x8
	internal static readonly ThrowInstruction Rethrow; //Field offset: 0x10
	internal static readonly ThrowInstruction VoidRethrow; //Field offset: 0x18
	private readonly bool _hasResult; //Field offset: 0x10
	private readonly bool _rethrow; //Field offset: 0x11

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

	private static ThrowInstruction() { }

	private ThrowInstruction(bool hasResult, bool isRethrow) { }

	public override int get_ConsumedStack() { }

	public override string get_InstructionName() { }

	public override int get_ProducedStack() { }

	public override int Run(InterpretedFrame frame) { }

	private static Exception WrapThrownObject(object thrown) { }

}

