namespace System.Security.Principal;

public class GenericPrincipal : ClaimsPrincipal
{
	private IIdentity m_identity; //Field offset: 0x28
	private string[] m_roles; //Field offset: 0x30

	public GenericPrincipal(IIdentity identity, string[] roles) { }

}

