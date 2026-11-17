namespace System.Security.Cryptography.X509Certificates;

public enum X509FindType : int
{
	FindByThumbprint = null,
	FindBySubjectName = null,
	FindBySubjectDistinguishedName = null,
	FindByIssuerName = null,
	FindByIssuerDistinguishedName = null,
	FindBySerialNumber = null,
	FindByTimeValid = null,
	FindByTimeNotYetValid = null,
	FindByTimeExpired = null,
	FindByTemplateName = null,
	FindByApplicationPolicy = null,
	FindByCertificatePolicy = null,
	FindByExtension = null,
	FindByKeyUsage = null,
	FindBySubjectKeyIdentifier = null,
}

