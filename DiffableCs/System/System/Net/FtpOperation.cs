namespace System.Net;

internal enum FtpOperation : int
{
	DownloadFile = null,
	ListDirectory = null,
	ListDirectoryDetails = null,
	UploadFile = null,
	UploadFileUnique = null,
	AppendFile = null,
	DeleteFile = null,
	GetDateTimestamp = null,
	GetFileSize = null,
	Rename = null,
	MakeDirectory = null,
	RemoveDirectory = null,
	PrintWorkingDirectory = null,
	Other = null,
}

