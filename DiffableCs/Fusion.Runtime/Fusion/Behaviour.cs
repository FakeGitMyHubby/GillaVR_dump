namespace Fusion;

[ScriptHelp]
public abstract class Behaviour : MonoBehaviour, Action<JoinLobbyResult>, T
{
	private const string NameUnavailable = null; //Field offset: 0x0
	private const string NameDestroyed = null; //Field offset: 0x0

	internal string DebugNameThreadSafe
	{
		 get { } //Length: 264
	}

	protected Behaviour() { }

	public T AddBehaviour() { }

	public static void DestroyBehaviour(Behaviour behaviour) { }

	private void Fusion.ILogDumpable.Dump(StringBuilder builder) { }

	internal string get_DebugNameThreadSafe() { }

	public T GetBehaviour() { }

	protected internal virtual void GetDumpString(StringBuilder builder) { }

	public bool TryGetBehaviour(out T behaviour) { }

}

