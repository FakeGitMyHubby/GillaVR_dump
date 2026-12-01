namespace UnityEngine;

public class AsyncInstantiateOperation : AsyncOperation
{
	internal static CancellationTokenSource s_GlobalCancellation; //Field offset: 0x0
	internal Object[] m_Result; //Field offset: 0x20
	private CancellationToken m_CancellationToken; //Field offset: 0x28

	private static AsyncInstantiateOperation() { }

	internal virtual Object[] CreateResultArray(int size) { }

	private bool IsCancellationRequested() { }

}

