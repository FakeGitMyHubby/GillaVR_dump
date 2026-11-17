namespace UnityEngine.Rendering;

public sealed class DebugDisplaySerializer
{
	public enum Package : int
	{
		Builtin = null,
		Root = null,
		BuiltinExtra = null,
	}

	private static Lazy<DebugDisplaySerializer> s_Instance; //Field offset: 0x0
	[SerializeReference]
	private List<ISerializedDebugDisplaySettings> m_Settings; //Field offset: 0x10
	[SerializeField]
	private SerializedDictionary<string, bool> m_FoldoutStates; //Field offset: 0x18

	public static DebugDisplaySerializer instance
	{
		 get { } //Length: 120
	}

	private static DebugDisplaySerializer() { }

	public DebugDisplaySerializer() { }

	public static void Clear() { }

	private ISerializedDebugDisplaySettings Get(Type type) { }

	public static T Get() { }

	public static DebugDisplaySerializer get_instance() { }

	private ISerializedDebugDisplaySettings GetOrCreate(Type type) { }

	public static T GetOrCreate() { }

	public static void LoadFoldoutStates() { }

	public static void SaveFoldoutStates() { }

}

