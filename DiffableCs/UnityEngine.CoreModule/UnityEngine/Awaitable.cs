namespace UnityEngine;

[AsyncMethodBuilder(typeof(AwaitableAsyncMethodBuilder))]
[NativeHeader("Runtime/Mono/DelayedCallAwaitable.h")]
[NativeHeader("Runtime/Mono/AsyncOperationAwaitable.h")]
[NativeHeader("Runtime/Mono/Awaitable.h")]
public class Awaitable : T
{
	[CompilerGenerated]
	private static class <>O
	{
		public static SendOrPostCallback <1>__DoRunContinuationOnSynchonizationContext; //Field offset: 0x0

	}

	private struct AwaitableAndFrameIndex
	{
		[CompilerGenerated]
		private readonly Awaitable <Awaitable>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		private readonly int <FrameIndex>k__BackingField; //Field offset: 0x8

		public Awaitable Awaitable
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		public int FrameIndex
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 8
		}

		[CompilerGenerated]
		[IsReadOnly]
		public Awaitable get_Awaitable() { }

		[CompilerGenerated]
		[IsReadOnly]
		public int get_FrameIndex() { }

	}

	[ExcludeFromDocs]
	public struct AwaitableAsyncMethodBuilder
	{
		internal static class BindingsMarshaller
		{

			public static AsyncOperation ConvertToManaged(nint ptr) { }

			public static nint ConvertToNative(AsyncOperation asyncOperation) { }

		}

		private IStateMachineBox _stateMachineBox; //Field offset: 0x0
		private Awaitable _resultingCoroutine; //Field offset: 0x8

	}

	[IsReadOnly]
	private struct AwaitableHandle
	{
		public static AwaitableHandle ManagedHandle; //Field offset: 0x0
		public static AwaitableHandle NullHandle; //Field offset: 0x8
		private readonly nint _handle; //Field offset: 0x0

		public bool IsManaged
		{
			 get { } //Length: 104
		}

		public bool IsNull
		{
			 get { } //Length: 16
		}

		private static AwaitableHandle() { }

		public AwaitableHandle(nint handle) { }

		public bool get_IsManaged() { }

		public bool get_IsNull() { }

		public static nint op_Implicit(AwaitableHandle handle) { }

	}

	internal enum AwaiterCompletionThreadAffinity : int
	{
		None = null,
		MainThread = null,
		BackgroundThread = null,
	}

	private class DoubleBufferedAwaitableList
	{
		private List<AwaitableAndFrameIndex> _awaitables; //Field offset: 0x10
		private List<AwaitableAndFrameIndex> _scratch; //Field offset: 0x18

		public DoubleBufferedAwaitableList() { }

		public void Clear() { }

		public void SwapAndComplete() { }

	}

	private interface IStateMachineBox : AlignOfHelper<T>
	{

	}

	private static bool _nextFrameAndEndOfFrameWiredUp; //Field offset: 0x0
	private static CancellationTokenRegistration _nextFrameAndEndOfFrameWiredUpCTRegistration; //Field offset: 0x8
	private static readonly DoubleBufferedAwaitableList _nextFrameAwaitables; //Field offset: 0x20
	private static readonly DoubleBufferedAwaitableList _endOfFrameAwaitables; //Field offset: 0x28
	private static SynchronizationContext _synchronizationContext; //Field offset: 0x30
	private static int _mainThreadId; //Field offset: 0x38
	private static readonly ThreadLocal<ObjectPool<Awaitable>> _pool; //Field offset: 0x40
	private SpinLock _spinLock; //Field offset: 0x10
	private AwaitableHandle _handle; //Field offset: 0x18
	private ExceptionDispatchInfo _exceptionToRethrow; //Field offset: 0x20
	private bool _managedAwaitableDone; //Field offset: 0x28
	private AwaiterCompletionThreadAffinity _completionThreadAffinity; //Field offset: 0x2C
	private Action _continuation; //Field offset: 0x30
	private Nullable<CancellationTokenRegistration> _cancelTokenRegistration; //Field offset: 0x38
	private DoubleBufferedAwaitableList _managedCompletionQueue; //Field offset: 0x58

	public bool IsCompleted
	{
		 get { } //Length: 324
	}

	private bool IsCompletedNoLock
	{
		 get { } //Length: 404
	}

	internal bool IsDettachedOrCompleted
	{
		 get { } //Length: 684
	}

	private object System.Collections.IEnumerator.Current
	{
		 get { } //Length: 8
	}

	private static Awaitable() { }

	private Awaitable() { }

	private AwaitableHandle CheckPointerValidity() { }

	private static void DoRunContinuationOnSynchonizationContext(object continuation) { }

	public bool get_IsCompleted() { }

	private bool get_IsCompletedNoLock() { }

	internal bool get_IsDettachedOrCompleted() { }

	[FreeFunction("Scripting::Awaitables::IsCompleted", IsThreadSafe = True)]
	private static int IsNativeAwaitableCompleted(nint nativeAwaitable) { }

	private static bool MatchCompletionThreadAffinity(AwaiterCompletionThreadAffinity awaiterCompletionThreadAffinity) { }

	[RequiredByNativeCode]
	private static void OnDelayedCallManagerCleared() { }

	[RequiredByNativeCode]
	private static void OnEndOfFrame() { }

	[RequiredByNativeCode]
	private static void OnUpdate() { }

	internal void PropagateExceptionAndRelease() { }

	internal void RaiseManagedCompletion() { }

	[FreeFunction("Scripting::Awaitables::Release", IsThreadSafe = True)]
	private static void ReleaseNativeAwaitable(nint nativeAwaitable) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private void RunContinuation() { }

	private void RunOrScheduleContinuation(AwaiterCompletionThreadAffinity awaiterCompletionThreadAffinity, Action continuation) { }

	[RequiredByNativeCode(GenerateProxy = True)]
	private void SetExceptionFromNative(Exception ex) { }

	internal static void SetSynchronizationContext(UnitySynchronizationContext synchronizationContext) { }

	private object System.Collections.IEnumerator.get_Current() { }

	private bool System.Collections.IEnumerator.MoveNext() { }

	private void System.Collections.IEnumerator.Reset() { }

}

