namespace System.Threading.Tasks;

internal sealed class BeginEndAwaitableAdapter
{
	private sealed class ValueTaskSourceAsTask
	{
		private sealed class ValueTaskSourceAsTask
		{
			[CompilerGenerated]
			private sealed class <>c__DisplayClass3_0
			{
				public AsyncCallback callback; //Field offset: 0x10
				public IAsyncResult asyncResult; //Field offset: 0x18

				public <>c__DisplayClass3_0() { }

				internal void <InvokeCallbackWhenTaskCompletes>b__0() { }

			}

			private static readonly Action<object> s_completionAction; //Field offset: 0x0
			private IValueTaskSource _source; //Field offset: 0x58
			private readonly short _token; //Field offset: 0x60

			private static ValueTaskSourceAsTask() { }

			public ValueTaskSourceAsTask(IValueTaskSource source, short token) { }

		}

		private static readonly Action<object> s_completionAction; //Field offset: 0x0
		private IValueTaskSource<TResult> _source; //Field offset: 0x0
		private readonly short _token; //Field offset: 0x0

		private static ValueTaskSourceAsTask() { }

		public ValueTaskSourceAsTask(IValueTaskSource<TResult> source, short token) { }

	}

	public static readonly AsyncCallback Callback; //Field offset: 0x0

	private static BeginEndAwaitableAdapter() { }

	public BeginEndAwaitableAdapter() { }

}

