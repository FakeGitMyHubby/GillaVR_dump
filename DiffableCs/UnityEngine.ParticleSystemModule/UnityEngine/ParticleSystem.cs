namespace UnityEngine;

[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemGeometryJob.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystem.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemScriptBindings.h")]
[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemModulesScriptBindings.h")]
[RequireComponent(typeof(Transform))]
[UsedByNativeCode]
public sealed class ParticleSystem : Component
{
	[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	[NativeType(1, "MonoBurst")]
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

		[NativeName("Bounce")]
		private MinMaxCurveBlittable bounceBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public LayerMask collidesWith
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 72
		}

		public MinMaxCurve dampen
		{
			 set { } //Length: 112
		}

		[NativeName("Dampen")]
		private MinMaxCurveBlittable dampenBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool enableDynamicColliders
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve lifetimeLoss
		{
			 set { } //Length: 112
		}

		[NativeName("LifetimeLoss")]
		private MinMaxCurveBlittable lifetimeLossBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public ParticleSystemCollisionMode mode
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public ParticleSystemCollisionQuality quality
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public float radiusScale
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 76
		}

		public ParticleSystemCollisionType type
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal CollisionModule(ParticleSystem particleSystem) { }

		public void set_bounce(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_bounceBlittable(MinMaxCurveBlittable value) { }

		private static void set_bounceBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_collidesWith(LayerMask value) { }

		private static void set_collidesWith_Injected(ref CollisionModule _unity_self, in LayerMask value) { }

		public void set_dampen(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_dampenBlittable(MinMaxCurveBlittable value) { }

		private static void set_dampenBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enableDynamicColliders(bool value) { }

		public void set_lifetimeLoss(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_lifetimeLossBlittable(MinMaxCurveBlittable value) { }

		private static void set_lifetimeLossBlittable_Injected(ref CollisionModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_mode(ParticleSystemCollisionMode value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_quality(ParticleSystemCollisionQuality value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_radiusScale(float value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_type(ParticleSystemCollisionType value) { }

	}

	public struct ColorOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public MinMaxGradient color
		{
			 set { } //Length: 128
		}

		[NativeName("Color")]
		private MinMaxGradientBlittable colorBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal ColorOverLifetimeModule(ParticleSystem particleSystem) { }

		public void set_color(MinMaxGradient value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_colorBlittable(MinMaxGradientBlittable value) { }

		private static void set_colorBlittable_Injected(ref ColorOverLifetimeModule _unity_self, in MinMaxGradientBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

	}

	public struct EmissionModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public int burstCount
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve rateOverTime
		{
			 set { } //Length: 112
		}

		[NativeName("RateOverTime")]
		private MinMaxCurveBlittable rateOverTimeBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal EmissionModule(ParticleSystem particleSystem) { }

		[NativeMethod(ThrowsException = True)]
		public void set_burstCount(int value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

		public void set_rateOverTime(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_rateOverTimeBlittable(MinMaxCurveBlittable value) { }

		private static void set_rateOverTimeBlittable_Injected(ref EmissionModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void SetBurst(int index, Burst burst) { }

		private static void SetBurst_Injected(ref EmissionModule _unity_self, int index, in Burst burst) { }

		public void SetBursts(Burst[] bursts) { }

		public void SetBursts(Burst[] bursts, int size) { }

	}

	public struct EmitParams
	{
		[NativeName("particle")]
		private Particle m_Particle; //Field offset: 0x0
		[NativeName("positionSet")]
		private bool m_PositionSet; //Field offset: 0x84
		[NativeName("velocitySet")]
		private bool m_VelocitySet; //Field offset: 0x85
		[NativeName("axisOfRotationSet")]
		private bool m_AxisOfRotationSet; //Field offset: 0x86
		[NativeName("rotationSet")]
		private bool m_RotationSet; //Field offset: 0x87
		[NativeName("rotationalSpeedSet")]
		private bool m_AngularVelocitySet; //Field offset: 0x88
		[NativeName("startSizeSet")]
		private bool m_StartSizeSet; //Field offset: 0x89
		[NativeName("startColorSet")]
		private bool m_StartColorSet; //Field offset: 0x8A
		[NativeName("randomSeedSet")]
		private bool m_RandomSeedSet; //Field offset: 0x8B
		[NativeName("startLifetimeSet")]
		private bool m_StartLifetimeSet; //Field offset: 0x8C
		[NativeName("meshIndexSet")]
		private bool m_MeshIndexSet; //Field offset: 0x8D
		[NativeName("applyShapeToPosition")]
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
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 76
		}

		public MinMaxCurve drag
		{
			 set { } //Length: 112
		}

		[NativeName("Drag")]
		private MinMaxCurveBlittable dragBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve limit
		{
			 set { } //Length: 112
		}

		[NativeName("Magnitude")]
		private MinMaxCurveBlittable limitBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal LimitVelocityOverLifetimeModule(ParticleSystem particleSystem) { }

		[NativeMethod(ThrowsException = True)]
		public void set_dampen(float value) { }

		public void set_drag(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_dragBlittable(MinMaxCurveBlittable value) { }

		private static void set_dragBlittable_Injected(ref LimitVelocityOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

		public void set_limit(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_limitBlittable(MinMaxCurveBlittable value) { }

		private static void set_limitBlittable_Injected(ref LimitVelocityOverLifetimeModule _unity_self, in MinMaxCurveBlittable value) { }

	}

	public struct MainModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float duration
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 76
		}

		public MinMaxCurve gravityModifier
		{
			 set { } //Length: 112
		}

		[NativeName("GravityModifier")]
		private MinMaxCurveBlittable gravityModifierBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool loop
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public int maxParticles
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public bool playOnAwake
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public ParticleSystemSimulationSpace simulationSpace
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxGradient startColor
		{
			 set { } //Length: 128
		}

		[NativeName("StartColor")]
		private MinMaxGradientBlittable startColorBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startLifetime
		{
			 set { } //Length: 112
		}

		[NativeName("StartLifetime")]
		private MinMaxCurveBlittable startLifetimeBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startRotation
		{
			 set { } //Length: 112
		}

		public bool startRotation3D
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		[NativeName("StartRotationZ")]
		private MinMaxCurveBlittable startRotationBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationX
		{
			 set { } //Length: 112
		}

		[NativeName("StartRotationX")]
		private MinMaxCurveBlittable startRotationXBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationY
		{
			 set { } //Length: 112
		}

		[NativeName("StartRotationY")]
		private MinMaxCurveBlittable startRotationYBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startRotationZ
		{
			 set { } //Length: 112
		}

		[NativeName("StartRotationZ")]
		private MinMaxCurveBlittable startRotationZBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startSize
		{
			 set { } //Length: 112
		}

		public bool startSize3D
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		[NativeName("StartSizeX")]
		private MinMaxCurveBlittable startSizeBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeX
		{
			 set { } //Length: 112
		}

		[NativeName("StartSizeX")]
		private MinMaxCurveBlittable startSizeXBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeY
		{
			 set { } //Length: 112
		}

		[NativeName("StartSizeY")]
		private MinMaxCurveBlittable startSizeYBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startSizeZ
		{
			 set { } //Length: 112
		}

		[NativeName("StartSizeZ")]
		private MinMaxCurveBlittable startSizeZBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve startSpeed
		{
			 set { } //Length: 112
		}

		[NativeName("StartSpeed")]
		private MinMaxCurveBlittable startSpeedBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public ParticleSystemStopAction stopAction
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal MainModule(ParticleSystem particleSystem) { }

		[NativeMethod(ThrowsException = True)]
		public void set_duration(float value) { }

		public void set_gravityModifier(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_gravityModifierBlittable(MinMaxCurveBlittable value) { }

		private static void set_gravityModifierBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_loop(bool value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_maxParticles(int value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_playOnAwake(bool value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_simulationSpace(ParticleSystemSimulationSpace value) { }

		public void set_startColor(MinMaxGradient value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startColorBlittable(MinMaxGradientBlittable value) { }

		private static void set_startColorBlittable_Injected(ref MainModule _unity_self, in MinMaxGradientBlittable value) { }

		public void set_startLifetime(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startLifetimeBlittable(MinMaxCurveBlittable value) { }

		private static void set_startLifetimeBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotation(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_startRotation3D(bool value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startRotationBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotationX(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startRotationXBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationXBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotationY(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startRotationYBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationYBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startRotationZ(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startRotationZBlittable(MinMaxCurveBlittable value) { }

		private static void set_startRotationZBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSize(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_startSize3D(bool value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startSizeBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeX(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startSizeXBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeXBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeY(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startSizeYBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeYBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSizeZ(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startSizeZBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSizeZBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		public void set_startSpeed(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
		private void set_startSpeedBlittable(MinMaxCurveBlittable value) { }

		private static void set_startSpeedBlittable_Injected(ref MainModule _unity_self, in MinMaxCurveBlittable value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_stopAction(ParticleSystemStopAction value) { }

	}

	public struct MinMaxCurve
	{
		[SerializeField]
		internal ParticleSystemCurveMode m_Mode; //Field offset: 0x0
		[SerializeField]
		internal float m_CurveMultiplier; //Field offset: 0x4
		[SerializeField]
		internal AnimationCurve m_CurveMin; //Field offset: 0x8
		[SerializeField]
		internal AnimationCurve m_CurveMax; //Field offset: 0x10
		[SerializeField]
		internal float m_ConstantMin; //Field offset: 0x18
		[SerializeField]
		internal float m_ConstantMax; //Field offset: 0x1C

		public MinMaxCurve(float constant) { }

		public MinMaxCurve(float multiplier, AnimationCurve curve) { }

		public MinMaxCurve(float multiplier, AnimationCurve min, AnimationCurve max) { }

		public MinMaxCurve(float min, float max) { }

		public static MinMaxCurve op_Implicit(float constant) { }

	}

	[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	[NativeType(1, "MonoMinMaxCurve")]
	[RequiredByNativeCode]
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
		[SerializeField]
		internal ParticleSystemGradientMode m_Mode; //Field offset: 0x0
		[SerializeField]
		internal Gradient m_GradientMin; //Field offset: 0x8
		[SerializeField]
		internal Gradient m_GradientMax; //Field offset: 0x10
		[SerializeField]
		internal Color m_ColorMin; //Field offset: 0x18
		[SerializeField]
		internal Color m_ColorMax; //Field offset: 0x28

		public ParticleSystemGradientMode mode
		{
			 set { } //Length: 8
		}

		public MinMaxGradient(Gradient gradient) { }

		public MinMaxGradient(Color min, Color max) { }

		public static MinMaxGradient op_Implicit(Gradient gradient) { }

		public void set_mode(ParticleSystemGradientMode value) { }

	}

	[NativeHeader("Runtime/Scripting/ScriptingCommonStructDefinitions.h")]
	[NativeType(1, "MonoMinMaxGradient")]
	[RequiredByNativeCode]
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

	[RequiredByNativeCode("particleSystemParticle", Optional = True)]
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

		[Obsolete("Please use Particle.remainingLifetime instead. (UnityUpgradable) -> UnityEngine.ParticleSystem/Particle.remainingLifetime", False)]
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

	public struct ShapeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public float angle
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 76
		}

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MeshRenderer meshRenderer
		{
			 get { } //Length: 108
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 140
		}

		public float radius
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 76
		}

		public ParticleSystemShapeType shapeType
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal ShapeModule(ParticleSystem particleSystem) { }

		public MeshRenderer get_meshRenderer() { }

		private static nint get_meshRenderer_Injected(ref ShapeModule _unity_self) { }

		[NativeMethod(ThrowsException = True)]
		public void set_angle(float value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_meshRenderer(MeshRenderer value) { }

		private static void set_meshRenderer_Injected(ref ShapeModule _unity_self, nint value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_radius(float value) { }

		[NativeMethod(ThrowsException = True)]
		public void set_shapeType(ParticleSystemShapeType value) { }

	}

	public struct SizeOverLifetimeModule
	{
		internal ParticleSystem m_ParticleSystem; //Field offset: 0x0

		public bool enabled
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		public MinMaxCurve size
		{
			 set { } //Length: 112
		}

		[NativeName("X")]
		private MinMaxCurveBlittable sizeBlittable
		{
			[NativeMethod(ThrowsException = True)]
			 set { } //Length: 68
		}

		internal SizeOverLifetimeModule(ParticleSystem particleSystem) { }

		[NativeMethod(ThrowsException = True)]
		public void set_enabled(bool value) { }

		public void set_size(MinMaxCurve value) { }

		[NativeMethod(ThrowsException = True)]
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
		[NativeName("SyncJobs(false)->IsPlaying")]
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

	public int particleCount
	{
		[NativeName("SyncJobs(false)->GetParticleCount")]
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

	[Obsolete("Emit with specific parameters is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	public void Emit(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color) { }

	[Obsolete("Emit with a single particle structure is deprecated. Pass a ParticleSystem.EmitParams parameter instead, which allows you to override some/all of the emission properties", False)]
	public void Emit(Particle particle) { }

	[NativeName("SyncJobs()->EmitParticlesExternal")]
	public void Emit(EmitParams emitParams, int count) { }

	[RequiredByNativeCode]
	public void Emit(int count) { }

	private static void Emit_Injected(nint _unity_self, in EmitParams emitParams, int count) { }

	[NativeName("SyncJobs()->Emit")]
	private void Emit_Internal(int count) { }

	private static void Emit_Internal_Injected(nint _unity_self, int count) { }

	[NativeName("SyncJobs()->EmitParticleExternal")]
	private void EmitOld_Internal(ref Particle particle) { }

	private static void EmitOld_Internal_Injected(nint _unity_self, ref Particle particle) { }

	public CollisionModule get_collision() { }

	public ColorOverLifetimeModule get_colorOverLifetime() { }

	public EmissionModule get_emission() { }

	[NativeName("SyncJobs(false)->IsPlaying")]
	public bool get_isPlaying() { }

	private static bool get_isPlaying_Injected(nint _unity_self) { }

	public LimitVelocityOverLifetimeModule get_limitVelocityOverLifetime() { }

	public MainModule get_main() { }

	[NativeName("SyncJobs(false)->GetParticleCount")]
	public int get_particleCount() { }

	private static int get_particleCount_Injected(nint _unity_self) { }

	public RotationOverLifetimeModule get_rotationOverLifetime() { }

	public ShapeModule get_shape() { }

	public SizeOverLifetimeModule get_sizeOverLifetime() { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Play", HasExplicitThis = True)]
	public void Play(bool withChildren) { }

	public void Play() { }

	private static void Play_Injected(nint _unity_self, bool withChildren) { }

	[FreeFunction(Name = "ParticleSystemScriptBindings::Stop", HasExplicitThis = True)]
	public void Stop(bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

	private static void Stop_Injected(nint _unity_self, bool withChildren, ParticleSystemStopBehavior stopBehavior) { }

}

