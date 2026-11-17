namespace UnityEngine.Rendering;

public sealed class VolumeProfile : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<T> <>9; //Field offset: 0x0
		public static Func<FieldInfo, bool> <>9__9_0; //Field offset: 0x0
		public static Func<FieldInfo, int> <>9__9_1; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal bool <set_value>b__9_0(FieldInfo t) { }

		internal int <set_value>b__9_1(FieldInfo t) { }

	}

	[Flags]
	internal enum DirtyState : int
	{
		None = null,
		DirtyByComponentChange = null,
		DirtyByProfileReset = null,
		Other = null,
	}

	public List<VolumeComponent> components; //Field offset: 0x18
	internal DirtyState dirtyState; //Field offset: 0x20

	[Obsolete("This field was only public for editor access. #from(6000.0)")]
	public bool isDirty
	{
		 get { } //Length: 16
		 set { } //Length: 32
	}

	public VolumeProfile() { }

	public VolumeComponent Add(Type type, bool overrides = null) { }

	public T Add(bool overrides = null) { }

	public bool get_isDirty() { }

	internal int GetComponentListHashCode() { }

	public int GetStateHash() { }

	public bool Has(Type type) { }

	public bool Has() { }

	public bool HasSubclassOf(Type type) { }

	internal void OnDisable() { }

	private void OnEnable() { }

	public void Remove() { }

	public void Remove(Type type) { }

	public void Reset() { }

	internal void Sanitize() { }

	public void set_isDirty(bool value) { }

	public bool TryGet(out T component) { }

	public bool TryGet(Type type, out T component) { }

	public bool TryGetAllSubclassOf(Type type, List<T> result) { }

	public bool TryGetSubclassOf(Type type, out T component) { }

}

