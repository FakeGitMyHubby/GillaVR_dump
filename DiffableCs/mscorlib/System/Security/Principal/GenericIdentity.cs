namespace System.Security.Principal;

public class GenericIdentity : ClaimsIdentity
{
	private readonly string m_name; //Field offset: 0x78
	private readonly string m_type; //Field offset: 0x80

	public override string AuthenticationType
	{
		 get { } //Length: 8
	}

	public override IEnumerable<Claim> Claims
	{
		 get { } //Length: 4
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public GenericIdentity(string name, string type) { }

	private GenericIdentity() { }

	protected GenericIdentity(GenericIdentity identity) { }

	private void AddNameClaim() { }

	public override ClaimsIdentity Clone() { }

	public override string get_AuthenticationType() { }

	public override IEnumerable<Claim> get_Claims() { }

	public override string get_Name() { }

}

