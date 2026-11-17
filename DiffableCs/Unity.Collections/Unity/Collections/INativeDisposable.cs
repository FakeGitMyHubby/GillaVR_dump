namespace Unity.Collections;

public interface INativeDisposable : FixedList512Bytes<T>
{

	public JobHandle Dispose(JobHandle inputDeps) { }

}

