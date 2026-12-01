namespace System.Net;

public sealed class SocketPermission : CodeAccessPermission, IEquatable<T>
{
	public const int AllPorts = null; //Field offset: 0x0
	private ArrayList m_acceptList; //Field offset: 0x10
	private ArrayList m_connectList; //Field offset: 0x18
	private bool m_noRestriction; //Field offset: 0x20

	public IEnumerator AcceptList
	{
		 get { } //Length: 32
	}

	public IEnumerator ConnectList
	{
		 get { } //Length: 32
	}

	public SocketPermission(PermissionState state) { }

	public SocketPermission(NetworkAccess access, TransportType transport, string hostName, int portNumber) { }

	public void AddPermission(NetworkAccess access, TransportType transport, string hostName, int portNumber) { }

	public override IPermission Copy() { }

	public override void FromXml(SecurityElement securityElement) { }

	private void FromXml(ArrayList endpoints, NetworkAccess access) { }

	public IEnumerator get_AcceptList() { }

	public IEnumerator get_ConnectList() { }

	private void Intersect(ArrayList list1, ArrayList list2, ArrayList result) { }

	public override IPermission Intersect(IPermission target) { }

	private bool IntersectEmpty(SocketPermission permission) { }

	public override bool IsSubsetOf(IPermission target) { }

	private bool IsSubsetOf(ArrayList list1, ArrayList list2) { }

	public bool IsUnrestricted() { }

	public override SecurityElement ToXml() { }

	private void ToXml(SecurityElement root, string childName, IEnumerator enumerator) { }

	public override IPermission Union(IPermission target) { }

}

