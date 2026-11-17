namespace System.IO;

[Flags]
public enum FileAttributes : int
{
	ReadOnly = null,
	Hidden = null,
	System = null,
	Directory = null,
	Archive = null,
	Device = null,
	Normal = null,
	Temporary = null,
	SparseFile = null,
	ReparsePoint = null,
	Compressed = null,
	Offline = null,
	NotContentIndexed = null,
	Encrypted = null,
	IntegrityStream = null,
	NoScrubData = null,
}

