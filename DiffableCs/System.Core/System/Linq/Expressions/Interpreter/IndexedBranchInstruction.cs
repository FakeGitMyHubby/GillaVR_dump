namespace System.Linq.Expressions.Interpreter;

internal abstract class IndexedBranchInstruction : Instruction
{
	internal readonly int _labelIndex; //Field offset: 0x10

	public IndexedBranchInstruction(int labelIndex) { }

	public RuntimeLabel GetLabel(InterpretedFrame frame) { }

	public override string ToDebugString(int instructionIndex, object cookie, Func<int, int> labelIndexer, IReadOnlyList<object> objects) { }

	public override string ToString() { }

}

