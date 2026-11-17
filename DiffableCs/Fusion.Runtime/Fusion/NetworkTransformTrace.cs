namespace Fusion;

public class NetworkTransformTrace
{
	public class BufferedData`1
	{
		internal const int BufferSize = null; //Field offset: 0x0
		private T[] DataBuffer; //Field offset: 0x0
		private int BufferWriteIndex; //Field offset: 0x0
		private int TotalSamplesWritten; //Field offset: 0x0

		public bool HasData
		{
			 get { } //Length: 16
		}

		public T Recent
		{
			 get { } //Length: 336
		}

		internal int SamplesWritten
		{
			 get { } //Length: 8
		}

		public BufferedData`1() { }

		public bool get_HasData() { }

		public T get_Recent() { }

		internal int get_SamplesWritten() { }

		public int GetSamplesInOrder(T[] output) { }

		public bool TryGetSample(int sampleIndex, out T value) { }

		internal void Write(T data) { }

	}

	public struct BufferedDataReader`1
	{
		private int _readIndex; //Field offset: 0x0
		private BufferedData<T> _bufferedData; //Field offset: 0x0

		public T Recent
		{
			[IsReadOnly]
			 get { } //Length: 372
		}

		public BufferedDataReader`1(BufferedData<T> bufferedData) { }

		[IsReadOnly]
		public T get_Recent() { }

		public bool Read(out T value) { }

	}

	public struct ForecastData
	{
		public Vector3 PreviousVelocity; //Field offset: 0x0
		public Vector3 NewVelocity; //Field offset: 0xC
		public Vector3 DesiredVelocity; //Field offset: 0x18
		public float LerpAlpha; //Field offset: 0x24

	}

	[IsReadOnly]
	public struct NormalizedStallHeuristic
	{
		private readonly float _minimumLinearError; //Field offset: 0x0
		private readonly float _directionSimilarityThreshold; //Field offset: 0x4
		private readonly float _correctionFractionThreshold; //Field offset: 0x8
		private readonly float _errorRatioThreshold; //Field offset: 0xC
		public readonly CustomErrorDetectionDelegate Delegate; //Field offset: 0x10

		public NormalizedStallHeuristic(float minimumLinearError = null, float directionSimilarityThreshold = null, float correctionFractionThreshold = null, float errorRatioThreshold = null) { }

		private float StalledErrorCorrectionDetection(NetworkTransform networkTransform, float physicsDt, AbstractPhysicsBody physicsBody, Vector3 previousLocalPosition, Vector3 previousExtrapolatedPosition, ref KinematicSnapshot localSnapshot, ref KinematicSnapshot extrapolatedSnapshot) { }

	}

	public struct StallData
	{
		public float StallScore; //Field offset: 0x0
		public float StallProgress; //Field offset: 0x4

	}

	public struct StallHeuristicData
	{
		public float ErrorSimilarity; //Field offset: 0x0
		public float CorrectionProgress; //Field offset: 0x4

	}

	public readonly BufferedData<ForecastData> ForecastBuffer; //Field offset: 0x10
	public readonly BufferedData<StallHeuristicData> StallHeuristicBuffer; //Field offset: 0x18
	public readonly BufferedData<StallData> StallBuffer; //Field offset: 0x20
	public readonly BufferedData<CollisionEnterData> CollisionEnterBuffer; //Field offset: 0x28

	public NetworkTransformTrace() { }

}

