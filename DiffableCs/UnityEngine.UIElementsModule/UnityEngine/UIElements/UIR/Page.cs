namespace UnityEngine.UIElements.UIR;

internal class Page : IEnumerator<Claim>
{
	private bool <disposed>k__BackingField; //Field offset: 0x10
	public DataSet<Vertex> vertices; //Field offset: 0x18
	public DataSet<ushort> indices; //Field offset: 0x20
	public Page next; //Field offset: 0x28
	public int framesEmpty; //Field offset: 0x30

	protected bool disposed
	{
		 get { } //Length: 8
		private set { } //Length: 8
	}

	public bool isEmpty
	{
		 get { } //Length: 72
	}

	public Page(uint vertexMaxCount, uint indexMaxCount, bool mapped) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	protected bool get_disposed() { }

	public bool get_isEmpty() { }

	private void set_disposed(bool value) { }

}

