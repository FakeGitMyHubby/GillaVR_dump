namespace System.Net;

internal enum ReadState : int
{
	None = null,
	Status = null,
	Headers = null,
	Content = null,
	Aborted = null,
}

