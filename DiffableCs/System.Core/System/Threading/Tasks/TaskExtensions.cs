namespace System.Threading.Tasks;

[Extension]
public static class TaskExtensions
{

	[Extension]
	public static Task Unwrap(Task<Task> task) { }

	[Extension]
	public static Task<TResult> Unwrap(Task<Task<TResult>> task) { }

}

