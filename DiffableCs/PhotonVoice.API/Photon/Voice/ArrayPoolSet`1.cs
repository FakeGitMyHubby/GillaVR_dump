namespace Photon.Voice;

public class ArrayPoolSet`1 : T, ParallelForJobStruct<Painter2DJob>
{
	private Dictionary<int, ArrayPool<TInfo>> pools; //Field offset: 0x0
	private int capacity; //Field offset: 0x0
	private string name; //Field offset: 0x0
	private int defaultInfo; //Field offset: 0x0
	private int setSize; //Field offset: 0x0

	public ArrayPoolSet`1(int capacity, string name, int defaultInfo, int setSize) { }

	public void Dispose() { }

	public bool Free(TInfo[] obj) { }

	public bool Free(TInfo[] obj, int info) { }

	public TInfo[] New() { }

	public TInfo[] New(int info) { }

}

