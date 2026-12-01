namespace UnityEngine;

public sealed class ParticleSystem : Component
{
	public struct Burst
	{
		private float m_Time; //Field offset: 0x0
		private MinMaxCurveBlittable m_Count; //Field offset: 0x8
		private int m_RepeatCount; //Field offset: 0x28
		private float m_RepeatInterval; //Field offset: 0x2C
		private float m_InvProbability; //Field offset: 0x30

		public Burst(float _time, short _count) { }

	}

	public struct CollisionModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public MinMaxCurve bounce
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable bounceBlittable
		{
			 set { } //Length: 68
		}

		public LayerMask collidesWith
		{
			 set { } //Length: 72
		}

		public MinMaxCurve dampen
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable dampenBlittable
		{
			 set { } //Length: 68
		}

		public bool enabled
		{
			 set { } //Length: 68
		}

		public bool enableDynamicColliders
		{
			 set { } //Length: 68
		}

		public MinMaxCurve lifetimeLoss
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable lifetimeLossBlittable
		{
			 set { } //Length: 68
		}

		public ParticleSystemCollisionMode mode
		{
			 set { } //Length: 68
		}

		public ParticleSystemCollisionQuality quality
		{
			 set { } //Length: 68
		}

		public float radiusScale
		{
			 set { } //Length: 76
		}

		public ParticleSystemCollisionType type
		{
			 set { } //Length: 68
		}

		internal CollisionModule(ParticleSystem particleSystem) { }

		public void set_bounce(MinMaxCurve value) { }

		private void set_bounceBlittable(MinMaxCurveBlittable value) { }

		private static void set_bounceBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_collidesWith(LayerMask value) { }

		private static void set_collidesWith_Injected(ref CollisionModule _unity_self, in LayerMask value) { }

		public void set_dampen(MinMaxCurve value) { }

		private void set_dampenBlittable(MinMaxCurveBlittable value) { }

		private static void set_dampenBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_enabled(bool value) { }

		public void set_enableDynamicColliders(bool value) { }

		public void set_lifetimeLoss(MinMaxCurve value) { }

		private void set_lifetimeLossBlittable(MinMaxCurveBlittable value) { }

		private static void set_lifetimeLossBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_mode(ParticleSystemCollisionMode value) { }

		public void set_quality(ParticleSystemCollisionQuality value) { }

		public void set_radiusScale(float value) { }

		public void set_type(ParticleSystemCollisionType value) { }

	}

	public struct ColorOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public MinMaxGradient color
		{
			 set { } //Length: 128
		}

		private MinMaxGradientBlittable colorBlittable
		{
			 set { } //Length: 68
		}

		public bool enabled
		{
			 set { } //Length: 68
		}

		internal ColorOverLifetimeModule(ParticleSystem particleSystem) { }

		public void set_color(MinMaxGradient value) { }

		private void set_colorBlittable(MinMaxGradientBlittable value) { }

		private static void set_colorBlittable_Injected(ref ColorOverLifetimeModule _unity_self, in MinMaxGradientBlittable value) { }

		public void set_enabled(bool value) { }

	}

	public struct EmissionModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public int burstCount
		{
			 set { } //Length: 68
		}

		public bool enabled
		{
			 get { } //Length: 60
			 set { } //Length: 68
		}

		public MinMaxCurve rateOverTime
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable rateOverTimeBlittable
		{
			 set { } //Length: 68
		}

		internal EmissionModule(ParticleSystem particleSystem) { }

		public bool get_enabled() { }

		public void set_burstCount(int value) { }

		public void set_enabled(bool value) { }

		public void set_rateOverTime(MinMaxCurve value) { }

		private void set_rateOverTimeBlittable(MinMaxCurveBlittable value) { }

		private static void set_rateOverTimeBlittable_Injected(ref EmissionModule _unity_self, in MinMaxCurveBlittable value) { }

		public void SetBurst(int index, Burst burst) { }

		private static void SetBurst_Injected(ref EmissionModule _unity_self, int index, in Burst burst) { }

		public void SetBursts(Burst[] bursts) { }

		public void SetBursts(Burst[] bursts, int size) { }

	}

	public struct EmitParams
	{
		private Particle m_Particle; //Field offset: 0x0
		private bool m_PositionSet; //Field offset: 0x84
		private bool m_VelocitySet; //Field offset: 0x85
		private bool m_AxisOfRotationSet; //Field offset: 0x86
		private bool m_RotationSet; //Field offset: 0x87
		private bool m_AngularVelocitySet; //Field offset: 0x88
		private bool m_StartSizeSet; //Field offset: 0x89
		private bool m_StartColorSet; //Field offset: 0x8A
		private bool m_RandomSeedSet; //Field offset: 0x8B
		private bool m_StartLifetimeSet; //Field offset: 0x8C
		private bool m_MeshIndexSet; //Field offset: 0x8D
		private bool m_ApplyShapeToPosition; //Field offset: 0x8E

		public Vector3 angularVelocity3D
		{
			 set { } //Length: 64
		}

		public bool applyShapeToPosition
		{
			 set { } //Length: 8
		}

		public Vector3 position
		{
			 set { } //Length: 20
		}

		public Vector3 rotation3D
		{
			 set { } //Length: 64
		}

		public Color32 startColor
		{
			 set { } //Length: 16
		}

		public float startLifetime
		{
			 set { } //Length: 16
		}

		public float startSize
		{
			 set { } //Length: 20
		}

		public Vector3 startSize3D
		{
			 set { } //Length: 32
		}

		public Vector3 velocity
		{
			 get { } //Length: 12
			 set { } //Length: 20
		}

		public Vector3 get_velocity() { }

		public void set_angularVelocity3D(Vector3 value) { }

		public void set_applyShapeToPosition(bool value) { }

		public void set_position(Vector3 value) { }

		public void set_rotation3D(Vector3 value) { }

		public void set_startColor(Color32 value) { }

		public void set_startLifetime(float value) { }

		public void set_startSize(float value) { }

		public void set_startSize3D(Vector3 value) { }

		public void set_velocity(Vector3 value) { }

	}

	public struct LimitVelocityOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float dampen
		{
			 set { } //Length: 76
		}

		public MinMaxCurve drag
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable dragBlittable
		{
			 set { } //Length: 68
		}

		public bool enabled
		{
			 set { } //Length: 68
		}

		public MinMaxCurve limit
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable limitBlittable
		{
			 set { } //Length: 68
		}

		internal LimitVelocityOverLifetimeModule(ParticleSystem particleSystem) { }

		public void set_dampen(float value) { }

		public void set_drag(MinMaxCurve value) { }

		private void set_dragBlittable(MinMaxCurveBlittable value) { }

		private static void set_dragBlittable_Injected(ref LimitVelocityOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_enabled(bool value) { }

		public void set_limit(MinMaxCurve value) { }

		private void set_limitBlittable(MinMaxCurveBlittable value) { }

		private static void set_limitBlittable_Injected(ref LimitVelocityOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	}

	public struct MainModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float duration
		{
			 set { } //Length: 76
		}

		public MinMaxCurve gravityModifier
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable gravityModifierBlittable
		{
			 set { } //Length: 68
		}

		public bool loop
		{
			 set { } //Length: 68
		}

		public int maxParticles
		{
			 set { } //Length: 68
		}

		public bool playOnAwake
		{
			 set { } //Length: 68
		}

		public ParticleSystemSimulationSpace simulationSpace
		{
			 set { } //Length: 68
		}

		public MinMaxGradient startColor
		{
			 set { } //Length: 128
		}

		private MinMaxGradientBlittable startColorBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startLifetime
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startLifetimeBlittable
		{
			 set { } //Length: 68
		}

		public bool startRotation3D
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationX
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startRotationXBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationY
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startRotationYBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationZ
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startRotationZBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startSize
		{
			 set { } //Length: 112
		}

		public bool startSize3D
		{
			 set { } //Length: 68
		}

		private MinMaxCurveBlittable startSizeBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeX
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startSizeXBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeY
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startSizeYBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeZ
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startSizeZBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve startSpeed
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable startSpeedBlittable
		{
			 set { } //Length: 68
		}

		internal MainModule(ParticleSystem particleSystem) { }

		public void set_duration(float value) { }

		public void set_gravityModifier(MinMaxCurve value) { }

		private void set_gravityModifierBlittable(MinMaxCurveBlittable value) { }

		private static void set_gravityModifierBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_loop(bool value) { }

		public void set_maxParticles(int value) { }

		public void set_playOnAwake(bool value) { }

		public void set_simulationSpace(ParticleSystemSimulationSpace value) { }

		public void set_startColor(MinMaxGradient value) { }

		private void set_startColorBlittable(MinMaxGradientBlittable value) { }

		private static void set_startColorBlittable_Injected(ref MainModule _unity_self, in MinMaxGradientBlittable value) { }

		public void set_startLifetime(MinMaxCurve value) { }

		private void set_startLifetimeBlittable(MinMaxCurveBlittable value) { }

		private static void set_startLifetimeBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotation3D(bool value) { }

		public void set_startRotationX(MinMaxCurve value) { }

		private void set_startRotationXBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationXBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotationY(MinMaxCurve value) { }

		private void set_startRotationYBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationYBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotationZ(MinMaxCurve value) { }

		private void set_startRotationZBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationZBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSize(MinMaxCurve value) { }

		public void set_startSize3D(bool value) { }

		private void set_startSizeBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeX(MinMaxCurve value) { }

		private void set_startSizeXBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeXBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeY(MinMaxCurve value) { }

		private void set_startSizeYBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeYBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeZ(MinMaxCurve value) { }

		private void set_startSizeZBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeZBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSpeed(MinMaxCurve value) { }

		private void set_startSpeedBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSpeedBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

	}

	public struct MinMaxCurve
	{
		internal ParticleSystemCurveMode m_Mode; //Field offset: 0x0
		internal float m_CurveMultiplier; //Field offset: 0x4
		internal AnimationCurve m_CurveMin; //Field offset: 0x8
		internal AnimationCurve m_CurveMax; //Field offset: 0x10
		internal float m_ConstantMin; //Field offset: 0x18
		internal float m_ConstantMax; //Field offset: 0x1C

		public MinMaxCurve(float constant) { }

		public MinMaxCurve(float multiplier, AnimationCurve curve) { }

		public MinMaxCurve(float multiplier, AnimationCurve min, AnimationCurve max) { }

		public MinMaxCurve(float min, float max) { }

		public static MinMaxCurve op_Implicit(float constant) { }

	}

	internal struct MinMaxCurveBlittable
	{
		private ParticleSystemCurveMode m_Mode; //Field offset: 0x0
		private float m_CurveMultiplier; //Field offset: 0x4
		private nint m_CurveMin; //Field offset: 0x8
		private nint m_CurveMax; //Field offset: 0x10
		internal float m_ConstantMin; //Field offset: 0x18
		internal float m_ConstantMax; //Field offset: 0x1C

		internal static MinMaxCurveBlittable FromMixMaxCurve(in MinMaxCurve minMaxCurve) { }

		public static MinMaxCurveBlittable op_Implicit(MinMaxCurve minMaxCurve) { }

	}

	public struct MinMaxGradient
	{
		internal ParticleSystemGradientMode m_Mode; //Field offset: 0x0
		internal Gradient m_GradientMin; //Field offset: 0x8
		internal Gradient m_GradientMax; //Field offset: 0x10
		internal Color m_ColorMin; //Field offset: 0x18
		internal Color m_ColorMax; //Field offset: 0x28

		public MinMaxGradient(Color color) { }

		public MinMaxGradient(Gradient gradient) { }

		public MinMaxGradient(Color min, Color max) { }

		public static MinMaxGradient op_Implicit(Color color) { }

		public static MinMaxGradient op_Implicit(Gradient gradient) { }

	}

	internal struct MinMaxGradientBlittable
	{
		private ParticleSystemGradientMode m_Mode; //Field offset: 0x0
		private nint m_GradientMin; //Field offset: 0x8
		private nint m_GradientMax; //Field offset: 0x10
		private Color m_ColorMin; //Field offset: 0x18
		private Color m_ColorMax; //Field offset: 0x28

		internal static MinMaxGradientBlittable FromMixMaxGradient(in MinMaxGradient minMaxGradient) { }

		public static MinMaxGradientBlittable op_Implicit(MinMaxGradient minMaxGradient) { }

	}

	public struct Particle
	{
		private Vector3 m_Position; //Field offset: 0x0
		private Vector3 m_Velocity; //Field offset: 0xC
		private Vector3 m_AnimatedVelocity; //Field offset: 0x18
		private Vector3 m_InitialVelocity; //Field offset: 0x24
		private Vector3 m_AxisOfRotation; //Field offset: 0x30
		private Vector3 m_Rotation; //Field offset: 0x3C
		private Vector3 m_AngularVelocity; //Field offset: 0x48
		private Vector3 m_StartSize; //Field offset: 0x54
		private Color32 m_StartColor; //Field offset: 0x60
		private uint m_RandomSeed; //Field offset: 0x64
		private uint m_ParentRandomSeed; //Field offset: 0x68
		private float m_Lifetime; //Field offset: 0x6C
		private float m_StartLifetime; //Field offset: 0x70
		private int m_MeshIndex; //Field offset: 0x74
		private float m_EmitAccumulator0; //Field offset: 0x78
		private float m_EmitAccumulator1; //Field offset: 0x7C
		private uint m_Flags; //Field offset: 0x80

		public Vector3 angularVelocity3D
		{
			 set { } //Length: 56
		}

		public float lifetime
		{
			 set { } //Length: 8
		}

		public Vector3 position
		{
			 set { } //Length: 12
		}

		public uint randomSeed
		{
			 set { } //Length: 8
		}

		public float remainingLifetime
		{
			 set { } //Length: 8
		}

		public Vector3 rotation3D
		{
			 set { } //Length: 56
		}

		public Color32 startColor
		{
			 set { } //Length: 8
		}

		public float startLifetime
		{
			 set { } //Length: 8
		}

		public float startSize
		{
			 set { } //Length: 12
		}

		public Vector3 startSize3D
		{
			 set { } //Length: 24
		}

		public Vector3 velocity
		{
			 get { } //Length: 12
			 set { } //Length: 12
		}

		public Vector3 get_velocity() { }

		public void set_angularVelocity3D(Vector3 value) { }

		public void set_lifetime(float value) { }

		public void set_position(Vector3 value) { }

		public void set_randomSeed(uint value) { }

		public void set_remainingLifetime(float value) { }

		public void set_rotation3D(Vector3 value) { }

		public void set_startColor(Color32 value) { }

		public void set_startLifetime(float value) { }

		public void set_startSize(float value) { }

		public void set_startSize3D(Vector3 value) { }

		public void set_velocity(Vector3 value) { }

	}

	public struct RotationOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public bool enabled
		{
			 set { } //Length: 68
		}

		public bool separateAxes
		{
			 set { } //Length: 68
		}

		public MinMaxCurve x
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable xBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve y
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable yBlittable
		{
			 set { } //Length: 68
		}

		public MinMaxCurve z
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable zBlittable
		{
			 set { } //Length: 68
		}

		internal RotationOverLifetimeModule(ParticleSystem particleSystem) { }

		public void set_enabled(bool value) { }

		public void set_separateAxes(bool value) { }

		public void set_x(MinMaxCurve value) { }

		private void set_xBlittable(MinMaxCurveBlittable value) { }

		private static void set_xBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_y(MinMaxCurve value) { }

		private void set_yBlittable(MinMaxCurveBlittable value) { }

		private static void set_yBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_z(MinMaxCurve value) { }

		private void set_zBlittable(MinMaxCurveBlittable value) { }

		private static void set_zBlittable_Injected(ref RotationOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	}

	public struct ShapeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float angle
		{
			 set { } //Length: 76
		}

		public bool enabled
		{
			 set { } //Length: 68
		}

		public MeshRenderer meshRenderer
		{
			 get { } //Length: 108
			 set { } //Length: 140
		}

		public float radius
		{
			 set { } //Length: 76
		}

		public Vector3 rotation
		{
			 set { } //Length: 84
		}

		public ParticleSystemShapeType shapeType
		{
			 set { } //Length: 68
		}

		internal ShapeModule(ParticleSystem particleSystem) { }

		public MeshRenderer get_meshRenderer() { }

		private static nint get_meshRenderer_Injected(ref ShapeModule _unity_self) { }

		public void set_angle(float value) { }

		public void set_enabled(bool value) { }

		public void set_meshRenderer(MeshRenderer value) { }

		private static void set_meshRenderer_Injected(ref ShapeModule _unity_self, nint value) { }

		public void set_radius(float value) { }

		public void set_rotation(Vector3 value) { }

		private static void set_rotation_Injected(ref ShapeModule _unity_self, in Vector3 value) { }

		public void set_shapeType(ParticleSystemShapeType value) { }

	}

	public struct SizeOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public bool enabled
		{
			 set { } //Length: 68
		}

		public MinMaxCurve size
		{
			 set { } //Length: 112
		}

		private MinMaxCurveBlittable sizeBlittable
		{
			 set { } //Length: 68
		}

		internal SizeOverLifetimeModule(ParticleSystem particleSystem) { }

		public void set_enabled(bool value) { }

		public void set_size(MinMaxCurve value) { }

		private void set_sizeBlittable(MinMaxCurveBlittable value) { }

		private static void set_sizeBlittable_Injected(ref SizeOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	}


	public CollisionModule collision
	{
		 get { } //Length: 28
	}

	public ColorOverLifetimeModule colorOverLifetime
	{
		 get { } //Length: 28
	}

	public EmissionModule emission
	{
		 get { } //Length: 28
	}

	public bool isPlaying
	{
		 get { } //Length: 120
	}

	public LimitVelocityOverLifetimeModule limitVelocityOverLifetime
	{
		 get { } //Length: 28
	}

	public MainModule main
	{
		 get { } //Length: 28
	}

	public NoiseModule noise
	{
		 get { } //Length: 28
	}

	public int particleCount
	{
		 get { } //Length: 120
	}

	public RotationOverLifetimeModule rotationOverLifetime
	{
		 get { } //Length: 28
	}

	public ShapeModule shape
	{
		 get { } //Length: 28
	}

	public SizeOverLifetimeModule sizeOverLifetime
	{
		 get { } //Length: 28
	}

	public ParticleSystem() { }

	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	public void Emit(Particle particle) { }

	public void Emit(EmitParams emitParams, int count) { }

	public void Emit(int count) { }

	private static void Emit_Injected(nint _unity_self, in EmitParams emitParams, int count) { }

	private void Emit_Internal(int count) { }

	private static void Emit_Internal_Injected(nint _unity_self, int count) { }

	private void EmitOld_Internal(ref Particle particle) { }

	private static void EmitOld_Internal_Injected(nint _unity_self, ref Particle particle) { }

	public CollisionModule get_collision() { }

	public ColorOverLifetimeModule get_colorOverLifetime() { }

	public EmissionModule get_emission() { }

	public bool get_isPlaying() { }

	private static bool get_isPlaying_Injected(nint _unity_self) { }

	public LimitVelocityOverLifetimeModule get_limitVelocityOverLifetime() { }

	public MainModule get_main() { }

	public NoiseModule get_noise() { }

	public int get_particleCount() { }

	private static int get_particleCount_Injected(nint _unity_self) { }

	public RotationOverLifetimeModule get_rotationOverLifetime() { }

	public ShapeModule get_shape() { }

	public SizeOverLifetimeModule get_sizeOverLifetime() { }

	public void Play(bool withChildren) { }

	public void Play() { }

	private static void Play_Injected(nint _unity_self, bool withChildren) { }

	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	private static void Stop_Injected(nint _unity_self, bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

}

