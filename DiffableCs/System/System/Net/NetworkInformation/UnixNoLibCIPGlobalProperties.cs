namespace System.Net.NetworkInformation;

internal sealed class UnixNoLibCIPGlobalProperties : UnixIPGlobalProperties
{

	public override string DomainName
	{
		 get { } //Length: 24
	}

	public UnixNoLibCIPGlobalProperties() { }

	public override string get_DomainName() { }

}

