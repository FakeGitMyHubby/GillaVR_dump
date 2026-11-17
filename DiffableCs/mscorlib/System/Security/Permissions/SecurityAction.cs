namespace System.Security.Permissions;

[ComVisible(True)]
[Obsolete("CAS support is not available with Silverlight applications.")]
public enum SecurityAction : int
{
	Demand = null,
	Assert = null,
	Deny = null,
	PermitOnly = null,
	LinkDemand = null,
	InheritanceDemand = null,
	RequestMinimum = null,
	RequestOptional = null,
	RequestRefuse = null,
}

