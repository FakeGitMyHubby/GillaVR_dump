namespace Fusion.LagCompensation;

public delegate PreProcessingDelegate
{

	public PreProcessingDelegate(object object, nint method) { }

	public virtual IAsyncResult BeginInvoke(Query query, HashSet<HitboxRoot> rootCandidates, HashSet<int> processedColliderIndices, AsyncCallback callback, object object) { }

	public virtual void EndInvoke(IAsyncResult result) { }

	public virtual void Invoke(Query query, HashSet<HitboxRoot> rootCandidates, HashSet<int> processedColliderIndices) { }

}

