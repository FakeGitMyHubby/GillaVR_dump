namespace System.Threading.Tasks;

[FriendAccessAllowed]
internal enum AsyncCausalityStatus : int
{
	Started = null,
	Completed = null,
	Canceled = null,
	Error = null,
}

