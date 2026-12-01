//Type is in global namespace

public static class GillaAudioVolume
{
	private sealed class <>c__DisplayClass83_0
	{
		public SkinnedMeshRenderer skin; //Field offset: 0x10

		public <>c__DisplayClass83_0() { }

		internal bool <Follows>b__0(ValueTuple<SkinnedMeshRenderer, int, int> a) { }

	}

	public enum Kind : int
	{
		Sfx = null,
		Music = null,
		Ambience = null,
	}

	private static readonly string[] Keys; //Field offset: 0x0
	private static readonly string[] Params; //Field offset: 0x8
	private static readonly string[] GroupNames; //Field offset: 0x10
	private static readonly int[] percent; //Field offset: 0x18
	private static bool loaded; //Field offset: 0x20
	private static AudioMixer mixer; //Field offset: 0x28
	private static readonly AudioMixerGroup[] groups; //Field offset: 0x30
	private static float nextMixerTry; //Field offset: 0x38
	private static readonly HashSet<string> MusicClips; //Field offset: 0x40
	private static readonly HashSet<string> AmbienceClips; //Field offset: 0x48

	private static GillaAudioVolume() { }

	private static void Apply(Kind kind) { }

	public static void ApplyAll() { }

	private static void Boot() { }

	private static void Forget() { }

	public static int Get(Kind kind) { }

	public static AudioMixerGroup Group(Kind kind) { }

	public static Kind KindOf(AudioSource s) { }

	private static AudioMixer Mixer() { }

	private static void Ready() { }

	public static void Route(AudioSource s) { }

	public static void Route(AudioSource s, Kind kind) { }

	public static void Set(Kind kind, int value) { }

}

