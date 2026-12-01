namespace System.IO.Compression;

internal sealed class DeflaterManaged
{
	private struct <WriteAsyncCore>d__47 : PlayFabRequestEvent<JoinLobbyRequest>
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public DeflateManagedStream <>4__this; //Field offset: 0x20
		public byte[] array; //Field offset: 0x28
		public int offset; //Field offset: 0x30
		public int count; //Field offset: 0x34
		public CancellationToken cancellationToken; //Field offset: 0x38
		private ConfiguredTaskAwaiter <>u__1; //Field offset: 0x40

		private void MoveNext() { }

		private void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private readonly FastEncoder _deflateEncoder; //Field offset: 0x10
	private readonly CopyEncoder _copyEncoder; //Field offset: 0x18
	private readonly DeflateInput _input; //Field offset: 0x20
	private readonly OutputBuffer _output; //Field offset: 0x28
	private DeflaterState _processingState; //Field offset: 0x30
	private DeflateInput _inputFromHistory; //Field offset: 0x38

	public void Dispose() { }

	internal bool Finish(byte[] outputBuffer, out int bytesRead) { }

	private void FlushInputWindows() { }

	internal int GetDeflateOutput(byte[] outputBuffer) { }

	internal bool NeedsInput() { }

	internal void SetInput(byte[] inputBuffer, int startIndex, int count) { }

	private bool UseCompressed(double ratio) { }

	private void WriteFinal() { }

}

