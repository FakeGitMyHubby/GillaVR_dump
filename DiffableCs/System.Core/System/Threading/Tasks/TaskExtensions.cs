namespace System.Threading.Tasks;

public static class TaskExtensions
{

	public static Task Unwrap(Task<Task> task) { }

	public static Task<T> Unwrap(Task<Task<T>> task) { }

}

