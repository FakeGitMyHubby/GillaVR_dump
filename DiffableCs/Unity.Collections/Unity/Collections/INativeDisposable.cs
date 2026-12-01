namespace Unity.Collections;

public interface INativeDisposable : T
{

	public JobHandle Dispose(JobHandle inputDeps) { }

}

