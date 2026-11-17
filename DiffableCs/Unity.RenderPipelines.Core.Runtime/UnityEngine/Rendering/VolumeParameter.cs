namespace UnityEngine.Rendering;

public abstract class VolumeParameter : TResult
{
	public const string k_DebuggerDisplay = null; //Field offset: 0x0
	[SerializeField]
	protected bool m_OverrideState; //Field offset: 0x10

	public virtual bool overrideState
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected VolumeParameter() { }

	public abstract object Clone() { }

	public virtual bool get_overrideState() { }

	public T GetValue() { }

	internal abstract void Interp(VolumeParameter from, VolumeParameter to, float t) { }

	public static bool IsObjectParameter(Type type) { }

	protected internal virtual void OnDisable() { }

	protected internal virtual void OnEnable() { }

	public virtual void Release() { }

	public virtual void set_overrideState(bool value) { }

	public abstract void SetValue(VolumeParameter parameter) { }

}

