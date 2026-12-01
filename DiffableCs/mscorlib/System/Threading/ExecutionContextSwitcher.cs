namespace System.Threading;

internal struct ExecutionContextSwitcher
{
	internal Reader outerEC; //Field offset: 0x0
	internal bool outerECBelongsToScope; //Field offset: 0x8
	internal object hecsw; //Field offset: 0x10
	internal Thread thread; //Field offset: 0x18

	internal void Undo() { }

	internal bool UndoNoThrow() { }

}

