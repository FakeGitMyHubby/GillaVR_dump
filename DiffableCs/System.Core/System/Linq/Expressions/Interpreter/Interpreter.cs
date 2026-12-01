namespace System.Linq.Expressions.Interpreter;

internal sealed class Interpreter
{
	internal static readonly object NoValue; //Field offset: 0x0
	private readonly InstructionArray _instructions; //Field offset: 0x10
	internal readonly object[] _objects; //Field offset: 0x38
	internal readonly RuntimeLabel[] _labels; //Field offset: 0x40
	internal readonly DebugInfo[] _debugInfos; //Field offset: 0x48
	private readonly string <Name>k__BackingField; //Field offset: 0x50
	private readonly int <LocalCount>k__BackingField; //Field offset: 0x58
	private readonly Dictionary<ParameterExpression, LocalVariable> <ClosureVariables>k__BackingField; //Field offset: 0x60

	internal int ClosureSize
	{
		 get { } //Length: 88
	}

	internal Dictionary<ParameterExpression, LocalVariable> ClosureVariables
	{
		 get { } //Length: 8
	}

	internal InstructionArray Instructions
	{
		 get { } //Length: 20
	}

	internal int LocalCount
	{
		 get { } //Length: 8
	}

	internal string Name
	{
		 get { } //Length: 8
	}

	private static Interpreter() { }

	internal Interpreter(string name, LocalVariables locals, InstructionArray instructions, DebugInfo[] debugInfos) { }

	internal int get_ClosureSize() { }

	internal Dictionary<ParameterExpression, LocalVariable> get_ClosureVariables() { }

	internal InstructionArray get_Instructions() { }

	internal int get_LocalCount() { }

	internal string get_Name() { }

	public void Run(InterpretedFrame frame) { }

}

