namespace System.Security;

[ComVisible(True)]
[MonoTODO("CAS support is experimental (and unsupported).")]
public class PermissionSet : T, TKey, T, TKey
{
	private static object[] psUnrestricted; //Field offset: 0x0
	private static object[] action; //Field offset: 0x8
	private PermissionState state; //Field offset: 0x10
	private ArrayList list; //Field offset: 0x18
	private bool _declsec; //Field offset: 0x20
	private bool[] _ignored; //Field offset: 0x28

	public virtual int Count
	{
		 get { } //Length: 32
	}

	public virtual bool IsSynchronized
	{
		 get { } //Length: 32
	}

	public virtual object SyncRoot
	{
		 get { } //Length: 4
	}

	private static PermissionSet() { }

	internal PermissionSet(IPermission perm) { }

	internal PermissionSet() { }

	public PermissionSet(PermissionState state) { }

	internal void CasOnlyDemand(int skip) { }

	public virtual void CopyTo(Array array, int index) { }

	public void Demand() { }

	[ComVisible(False)]
	public override bool Equals(object obj) { }

	public virtual int get_Count() { }

	public virtual bool get_IsSynchronized() { }

	public virtual object get_SyncRoot() { }

	public IEnumerator GetEnumerator() { }

	[ComVisible(False)]
	public override int GetHashCode() { }

	public bool IsEmpty() { }

	public bool IsUnrestricted() { }

	[MonoTODO("may not be required")]
	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	public override string ToString() { }

	public virtual SecurityElement ToXml() { }

}

