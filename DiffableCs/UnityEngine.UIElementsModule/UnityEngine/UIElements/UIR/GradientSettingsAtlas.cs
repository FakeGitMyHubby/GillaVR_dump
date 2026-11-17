namespace UnityEngine.UIElements.UIR;

internal class GradientSettingsAtlas : T2
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal int <.cctor>b__44_0(DataSet<T> a, DataSet<T> b) { }

	}

	private static ProfilerMarker s_MarkerWrite; //Field offset: 0x0
	private static ProfilerMarker s_MarkerCommit; //Field offset: 0x8
	private static int s_TextureCounter; //Field offset: 0x10
	private readonly int m_Length; //Field offset: 0x10
	private readonly int m_ElemWidth; //Field offset: 0x14
	private BestFitAllocator m_Allocator; //Field offset: 0x18
	private Texture2D m_Atlas; //Field offset: 0x20
	private RawTexture m_RawAtlas; //Field offset: 0x28
	[CompilerGenerated]
	private bool <disposed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <MustCommit>k__BackingField; //Field offset: 0x39

	public Texture2D atlas
	{
		 get { } //Length: 8
	}

	protected bool disposed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	internal int length
	{
		 get { } //Length: 8
	}

	public bool MustCommit
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	private static GradientSettingsAtlas() { }

	public GradientSettingsAtlas(int length = null) { }

	public Alloc Add(int count) { }

	public void Commit() { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	public Texture2D get_atlas() { }

	[CompilerGenerated]
	protected bool get_disposed() { }

	internal int get_length() { }

	[CompilerGenerated]
	public bool get_MustCommit() { }

	private void PrepareAtlas() { }

	public void Remove(Alloc alloc) { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_disposed(bool value) { }

	[CompilerGenerated]
	private void set_MustCommit(bool value) { }

	public void Write(Alloc alloc, GradientSettings[] settings, GradientRemap remap) { }

}

