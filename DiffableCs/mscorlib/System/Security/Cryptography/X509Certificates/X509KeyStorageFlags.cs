namespace System.Security.Cryptography.X509Certificates;

[Flags]
public enum X509KeyStorageFlags : int
{
	DefaultKeySet = null,
	UserKeySet = null,
	MachineKeySet = null,
	Exportable = null,
	UserProtected = null,
	PersistKeySet = null,
	EphemeralKeySet = null,
}

