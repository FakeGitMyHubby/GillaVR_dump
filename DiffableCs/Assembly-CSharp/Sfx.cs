//Type is in global namespace

public static class Sfx
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<Part> <>9__26_1; //Field offset: 0x8
		public static Predicate<SkinnedMeshRenderer> <>9__26_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <Yank>b__26_0(SkinnedMeshRenderer r) { }

		internal bool <Yank>b__26_1(Part p) { }

	}

	private const int MostAtOnce = null; //Field offset: 0x0
	private const int SameAtOnce = null; //Field offset: 0x0
	private const float Moment = null; //Field offset: 0x0
	private const float Near = null; //Field offset: 0x0
	private static readonly List<float> ending; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"clips", "at", "t"})]
	private static readonly List<ValueTuple<AudioClip[], Vector3, float>> lately; //Field offset: 0x8

	private static Sfx() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Fresh() { }

	public static void Play(AudioClip[] clips, Vector3 at, float volume, float pitchMin, float pitchMax) { }

	private static bool Room(AudioClip[] clips, Vector3 at, float now) { }

}

