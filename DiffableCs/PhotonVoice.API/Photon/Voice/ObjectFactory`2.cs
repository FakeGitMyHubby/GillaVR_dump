namespace Photon.Voice;

public interface ObjectFactory`2 : ParallelForJobStruct<TessellationJob>
{

	public bool Free(T obj) { }

	public bool Free(T obj, T info) { }

	public T New() { }

	public T New(T info) { }

}

