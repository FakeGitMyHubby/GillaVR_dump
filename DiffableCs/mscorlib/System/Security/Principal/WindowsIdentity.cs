namespace System.Security.Principal;

[ComVisible(True)]
public class WindowsIdentity : ClaimsIdentity, T, TCreatedType, T, TCreatedType
{
	private static nint invalidWindows; //Field offset: 0x0
	private nint _token; //Field offset: 0x78
	private string _type; //Field offset: 0x80
	private WindowsAccountType _account; //Field offset: 0x88
	private bool _authenticated; //Field offset: 0x8C
	private string _name; //Field offset: 0x90
	private SerializationInfo _info; //Field offset: 0x98

	public sealed override string AuthenticationType
	{
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 124
	}

	[ComVisible(False)]
	[MonoTODO("not implemented")]
	public SecurityIdentifier User
	{
		 get { } //Length: 56
	}

	private static WindowsIdentity() { }

	internal WindowsIdentity(ClaimsIdentity claimsIdentity, nint userToken) { }

	public WindowsIdentity(nint userToken, string type, WindowsAccountType acctType, bool isAuthenticated) { }

	public WindowsIdentity(SerializationInfo info, StreamingContext context) { }

	internal ClaimsIdentity CloneAsBase() { }

	[ComVisible(False)]
	public void Dispose() { }

	public sealed override string get_AuthenticationType() { }

	public override string get_Name() { }

	public SecurityIdentifier get_User() { }

	public static WindowsIdentity GetCurrent() { }

	internal static nint GetCurrentToken() { }

	internal nint GetTokenInternal() { }

	private static string GetTokenName(nint token) { }

	public virtual WindowsImpersonationContext Impersonate() { }

	private void SetToken(nint token) { }

	private void System.Runtime.Serialization.IDeserializationCallback.OnDeserialization(object sender) { }

	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

}

