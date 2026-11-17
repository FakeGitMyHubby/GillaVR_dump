namespace System.Net;

[Flags]
internal enum FtpMethodFlags : int
{
	None = null,
	IsDownload = null,
	IsUpload = null,
	TakesParameter = null,
	MayTakeParameter = null,
	DoesNotTakeParameter = null,
	ParameterIsDirectory = null,
	ShouldParseForResponseUri = null,
	HasHttpCommand = null,
	MustChangeWorkingDirectoryToPath = null,
}

