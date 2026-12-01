//Type is in global namespace

public class StandShow : MonoBehaviour
{
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Converter<Toss, float> <>9__71_0; //Field offset: 0x8
		public static Converter<Toss, float> <>9__73_0; //Field offset: 0x10
		public static Converter<Toss, float> <>9__75_0; //Field offset: 0x18
		public static Comparison<Key> <>9__205_0; //Field offset: 0x20
		public static Predicate<Transform> <>9__235_0; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal int <Build>b__205_0(Key x, Key y) { }

		internal bool <Fresh>b__235_0(Transform x) { }

		internal float <get_TossMisses>b__71_0(Toss x) { }

		internal float <get_TossSpeeds>b__73_0(Toss x) { }

		internal float <get_TossTimes>b__75_0(Toss x) { }

	}

	private sealed class <>c__DisplayClass109_0
	{
		public StandShow <>4__this; //Field offset: 0x10
		public float[] e; //Field offset: 0x18

		public <>c__DisplayClass109_0() { }

		internal float <ApeFingers>b__3(float x, int f) { }

		internal float <ApeFingers>b__4(float x, int f) { }

		internal float <ApeFingers>b__8(float x, int f) { }

	}

	private sealed class <>c__DisplayClass109_1
	{
		public float grip; //Field offset: 0x10
		public float tap; //Field offset: 0x14
		public <>c__DisplayClass109_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass109_1() { }

		internal float <ApeFingers>b__0(float x, int f) { }

		internal float <ApeFingers>b__1(float x, int f) { }

	}

	private sealed class <>c__DisplayClass109_2
	{
		public float[] grip; //Field offset: 0x10
		public float[] spread; //Field offset: 0x18
		public float spin; //Field offset: 0x20
		public float[] open; //Field offset: 0x28
		public float empty; //Field offset: 0x30
		public <>c__DisplayClass109_0 CS$<>8__locals2; //Field offset: 0x38

		public <>c__DisplayClass109_2() { }

		internal float <ApeFingers>b__2(float x, int f) { }

	}

	private sealed class <>c__DisplayClass109_3
	{
		public float thumb; //Field offset: 0x10
		public <>c__DisplayClass109_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass109_3() { }

		internal float <ApeFingers>b__5(float x, int f) { }

	}

	private sealed class <>c__DisplayClass109_4
	{
		public float rub; //Field offset: 0x10
		public <>c__DisplayClass109_0 CS$<>8__locals4; //Field offset: 0x18

		public <>c__DisplayClass109_4() { }

		internal float <ApeFingers>b__6(float x, int f) { }

	}

	private sealed class <>c__DisplayClass137_0
	{
		public Func<float, float> amountAt; //Field offset: 0x10

		public <>c__DisplayClass137_0() { }

		internal float <Curl>b__0(float x, int f) { }

	}

	private struct <>c__DisplayClass147_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public float t; //Field offset: 0x8

	}

	private struct <>c__DisplayClass153_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public float t; //Field offset: 0x8

	}

	private struct <>c__DisplayClass158_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public float t; //Field offset: 0x8

	}

	private sealed class <>c__DisplayClass199_0
	{
		public Transform[] all; //Field offset: 0x10

		public <>c__DisplayClass199_0() { }

		internal Transform <Prepare>g__Find|0(string n) { }

	}

	private struct <>c__DisplayClass205_0
	{
		public float[] f; //Field offset: 0x0
		public int j; //Field offset: 0x8

	}

	private struct <>c__DisplayClass214_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public int n; //Field offset: 0x8

	}

	private struct <>c__DisplayClass227_0
	{
		public StandShow <>4__this; //Field offset: 0x0
		public int j; //Field offset: 0x8

	}

	private struct <>c__DisplayClass249_0
	{
		public Vector3 by; //Field offset: 0x0
		public Quaternion f; //Field offset: 0xC

	}

	private struct <>c__DisplayClass37_0
	{
		public float radius; //Field offset: 0x0

	}

	public enum Act : int
	{
		Nerd = null,
		Boss = null,
		Cowboy = null,
		Vip = null,
		Robot = null,
		Rot = null,
		Crush = null,
		Pickaxe = null,
	}

	protected class Arm
	{
		public bool left; //Field offset: 0x10
		public Transform upper; //Field offset: 0x18
		public Transform lower; //Field offset: 0x20
		public Transform hand; //Field offset: 0x28
		public Transform index; //Field offset: 0x30
		public Transform pinkie; //Field offset: 0x38
		public Quaternion upperRest; //Field offset: 0x40
		public Quaternion lowerRest; //Field offset: 0x50
		public Quaternion handRest; //Field offset: 0x60
		public Vector3 shoulderAt; //Field offset: 0x70
		public float upperLen; //Field offset: 0x7C
		public float lowerLen; //Field offset: 0x80
		public Vector3 fingerOwn; //Field offset: 0x84
		public Vector3 palmOwn; //Field offset: 0x90
		public Quaternion upperBind; //Field offset: 0x9C
		public Quaternion lowerBind; //Field offset: 0xAC
		public Quaternion handBind; //Field offset: 0xBC
		public bool hasBind; //Field offset: 0xCC
		public ArmKey idle; //Field offset: 0xD0
		public float palmLen; //Field offset: 0x10C
		public float twist; //Field offset: 0x110
		public float twistAt; //Field offset: 0x114
		public bool twistKnown; //Field offset: 0x118
		public float twistHalf; //Field offset: 0x11C

		public float Length
		{
			 get { } //Length: 12
		}

		public Arm() { }

		public float get_Length() { }

	}

	protected struct ArmKey
	{
		public float on; //Field offset: 0x0
		public Vector3 at; //Field offset: 0x4
		public Vector3 elbow; //Field offset: 0x10
		public Vector3 finger; //Field offset: 0x1C
		public Vector3 palm; //Field offset: 0x28
		public float chest; //Field offset: 0x34
		public float head; //Field offset: 0x38

	}

	protected class Key
	{
		public float t; //Field offset: 0x10
		public Vector3 spine; //Field offset: 0x14
		public Vector3 head; //Field offset: 0x20
		public ArmKey l; //Field offset: 0x2C
		public ArmKey r; //Field offset: 0x68
		public float[] e; //Field offset: 0xA8
		public bool stop; //Field offset: 0xB0

		public Key() { }

	}

	private struct Knuckle
	{
		public Transform bone; //Field offset: 0x0
		public Vector3 axis; //Field offset: 0x8
		public float most; //Field offset: 0x14
		public int finger; //Field offset: 0x18
		public Quaternion rest; //Field offset: 0x1C

	}

	private struct Toss
	{
		public float from; //Field offset: 0x0
		public float to; //Field offset: 0x4
		public float turns; //Field offset: 0x8
		public float miss; //Field offset: 0xC
		public float boost; //Field offset: 0x10
		public Vector3 a; //Field offset: 0x14
		public Vector3 b; //Field offset: 0x20
		public Vector3 v; //Field offset: 0x2C
		public Quaternion ra; //Field offset: 0x38
		public Quaternion rb; //Field offset: 0x48
		public Key[] after; //Field offset: 0x58

	}

	private static readonly float[] ChestY; //Field offset: 0x0
	private static readonly float[] ChestMid; //Field offset: 0x8
	private static readonly float[] ChestSide; //Field offset: 0x10
	private static readonly float[] SuitMid; //Field offset: 0x18
	private static readonly float[] SuitSide; //Field offset: 0x20
	private static readonly float[] Relaxed; //Field offset: 0x28
	private static readonly int[] QuatAt; //Field offset: 0x30
	private static int staggers; //Field offset: 0x38
	private Transform apple; //Field offset: 0x20
	private Transform revolver; //Field offset: 0x28
	private Transform revolverSpin; //Field offset: 0x30
	private Transform hat; //Field offset: 0x38
	private Transform tie; //Field offset: 0x40
	private Transform chain; //Field offset: 0x48
	private Transform shades; //Field offset: 0x50
	private Transform sawNose; //Field offset: 0x58
	private Renderer appleSkin; //Field offset: 0x60
	private Vector3 appleRestPos; //Field offset: 0x68
	private Vector3 revolverRestPos; //Field offset: 0x74
	private Vector3 hatRestPos; //Field offset: 0x80
	private Vector3 tieRestPos; //Field offset: 0x8C
	private Vector3 chainRestPos; //Field offset: 0x98
	private Vector3 shadesRestPos; //Field offset: 0xA4
	private Quaternion appleRestRot; //Field offset: 0xB0
	private Quaternion revolverRestRot; //Field offset: 0xC0
	private Quaternion hatRestRot; //Field offset: 0xD0
	private Quaternion tieRestRot; //Field offset: 0xE0
	private Quaternion chainRestRot; //Field offset: 0xF0
	private Quaternion shadesRestRot; //Field offset: 0x100
	private Vector3 hatPivot; //Field offset: 0x110
	private Vector3 hatFront; //Field offset: 0x11C
	private Vector3 tieKnot; //Field offset: 0x128
	private Vector3 chainFront; //Field offset: 0x134
	private Vector3 chainTop; //Field offset: 0x140
	private Vector3 shadesBridge; //Field offset: 0x14C
	private RobotSaw saw; //Field offset: 0x158
	private readonly List<Toss> tosses; //Field offset: 0x160
	private Transform coin; //Field offset: 0x168
	private Renderer coinSkin; //Field offset: 0x170
	private Renderer revolverSkin; //Field offset: 0x178
	private Vector3 coinOnThumb; //Field offset: 0x180
	private Vector3 coinInPalm; //Field offset: 0x18C
	private Quaternion coinOnThumbTurn; //Field offset: 0x198
	private Quaternion coinInPalmTurn; //Field offset: 0x1A8
	private Transform jawBone; //Field offset: 0x1B8
	private Vector3[] lookPath; //Field offset: 0x1C0
	private Vector3 thrownMiddle; //Field offset: 0x1C8
	private bool flying; //Field offset: 0x1D4
	private List<Knuckle> knucklesL; //Field offset: 0x1D8
	private List<Knuckle> knucklesR; //Field offset: 0x1E0
	private Transform shoulderL; //Field offset: 0x1E8
	private Transform shoulderR; //Field offset: 0x1F0
	private Quaternion shoulderRestL; //Field offset: 0x1F8
	private Quaternion shoulderRestR; //Field offset: 0x208
	private float liftL; //Field offset: 0x218
	private float liftR; //Field offset: 0x21C
	public Act act; //Field offset: 0x220
	public float speed; //Field offset: 0x224
	public Transform stand; //Field offset: 0x228
	protected Transform spine; //Field offset: 0x230
	protected Transform chest; //Field offset: 0x238
	protected Transform neck; //Field offset: 0x240
	protected Transform head; //Field offset: 0x248
	protected Quaternion spineRest; //Field offset: 0x250
	protected Quaternion chestRest; //Field offset: 0x260
	protected Quaternion neckRest; //Field offset: 0x270
	protected Quaternion headRest; //Field offset: 0x280
	protected Arm armL; //Field offset: 0x290
	protected Arm armR; //Field offset: 0x298
	protected Animator animator; //Field offset: 0x2A0
	protected bool ready; //Field offset: 0x2A8
	private Vector3 restOrigin; //Field offset: 0x2AC
	private Quaternion restTurn; //Field offset: 0x2B8
	private Matrix4x4 chestRestToStand; //Field offset: 0x2C8
	private Matrix4x4 headRestToStand; //Field offset: 0x308
	private float loop; //Field offset: 0x348
	private float breath; //Field offset: 0x34C
	private float breathDepth; //Field offset: 0x350
	private float soften; //Field offset: 0x354
	private Vector3 sunk; //Field offset: 0x358
	private List<Key> keys; //Field offset: 0x368
	private float[][] table; //Field offset: 0x370
	private float[] times; //Field offset: 0x378
	private float[][] baked; //Field offset: 0x380
	private readonly float[] now; //Field offset: 0x388
	private float clock; //Field offset: 0x390
	private float poseTime; //Field offset: 0x394
	private Renderer[] seenBy; //Field offset: 0x398
	private int stagger; //Field offset: 0x3A0
	private readonly float[] trailing; //Field offset: 0x3A8
	private readonly float[] extraNow; //Field offset: 0x3B0
	private Transform[] driven; //Field offset: 0x3B8
	private Quaternion[] animated; //Field offset: 0x3C0
	private Quaternion[] written; //Field offset: 0x3C8
	private Quaternion[] smoothed; //Field offset: 0x3D0
	private Quaternion[] halfway; //Field offset: 0x3D8
	private float smoothAt; //Field offset: 0x3E0
	private Vector3 faceOwn; //Field offset: 0x3E4

	protected Quaternion Frame
	{
		 get { } //Length: 172
	}

	private bool IsMonster
	{
		 get { } //Length: 20
	}

	public float LoopLength
	{
		 get { } //Length: 8
	}

	protected Transform Stand
	{
		 get { } //Length: 320
	}

	protected Matrix4x4 StandMatrix
	{
		 get { } //Length: 264
	}

	private Transform thrown
	{
		 get { } //Length: 40
	}

	private Renderer thrownSkin
	{
		 get { } //Length: 40
	}

	public float[] TossMisses
	{
		 get { } //Length: 292
	}

	public float[] TossSpeeds
	{
		 get { } //Length: 292
	}

	public float[] TossTimes
	{
		 get { } //Length: 292
	}

	private static StandShow() { }

	public StandShow() { }

	internal static float <ApeFingers>g__beat|109_7(float x) { }

	private ArmKey <Boss>g__Dust|100_0(float flick) { }

	internal static void <Build>g__A|205_2(ArmKey a, ref <>c__DisplayClass205_0 unnamed_param_1) { }

	internal static void <Build>g__V|205_1(Vector3 v, ref <>c__DisplayClass205_0 unnamed_param_1) { }

	private ArmKey <Cowboy>g__Gun|94_0(Vector3 m, Vector3 muzzle, Vector3 top, Vector3 elbow) { }

	private ArmKey <Cowboy>g__Toss|94_1(float y, float tip) { }

	private float <CrushMoves>g__after|153_2(float lag, ref <>c__DisplayClass153_0 unnamed_param_1) { }

	private float <CrushMoves>g__calm|153_3(float lag, ref <>c__DisplayClass153_0 unnamed_param_1) { }

	private float <CrushMoves>g__heft|153_0(float lag, ref <>c__DisplayClass153_0 unnamed_param_1) { }

	private float <CrushMoves>g__swing|153_1(float lag, ref <>c__DisplayClass153_0 unnamed_param_1) { }

	private Transform <Fingers>g__B|132_0(string n) { }

	private float <MonsterFingers>b__143_0(float x) { }

	private float <MonsterFingers>b__143_1(float x) { }

	private float <MonsterFingers>b__143_2(float x) { }

	private float <MonsterFingers>b__143_3(float x) { }

	private float <MonsterFingers>b__143_4(float x) { }

	private ArmKey <Nerd>g__Apple|62_0(float up, float back = null, float flick = null, ref <>c__DisplayClass62_0 unnamed_param_3) { }

	private float <PickaxeMoves>g__look|158_0(float lag, ref <>c__DisplayClass158_0 unnamed_param_1) { }

	private ArmKey <PoseAt>g__A|227_1(ref <>c__DisplayClass227_0 unnamed_param_0) { }

	private Vector3 <PoseAt>g__V|227_0(ref <>c__DisplayClass227_0 unnamed_param_0) { }

	private Vector3 <PrepareTosses>g__Held|63_0(float time) { }

	private float <RobotMoves>g__r|147_0(float lag, ref <>c__DisplayClass147_0 unnamed_param_1) { }

	private float <RobotMoves>g__slow|147_2(float lag, ref <>c__DisplayClass147_0 unnamed_param_1) { }

	private float <RobotMoves>g__sway|147_1(float lag, ref <>c__DisplayClass147_0 unnamed_param_1) { }

	private float[] <SampleKeys>g__P|214_1(int k, ref <>c__DisplayClass214_0 unnamed_param_1) { }

	private bool <SampleKeys>g__Stops|214_2(int k, ref <>c__DisplayClass214_0 unnamed_param_1) { }

	private float <SampleKeys>g__T|214_0(int k, ref <>c__DisplayClass214_0 unnamed_param_1) { }

	internal static float <SpinOf>g__I|96_0(float x) { }

	internal static Quaternion <Turn>g__Q|249_0(float k, ref <>c__DisplayClass249_0 unnamed_param_1) { }

	private ArmKey <Vip>g__Cup|98_1(float up) { }

	private ArmKey <Vip>g__Fist|98_0(float up, float fwd = null) { }

	internal static float <Window>g__S|8_0(float x) { }

	private Vector3 Aim(Arm a, Vector3 keyed) { }

	private void AimOfAct(Arm a, ref Vector3 point) { }

	private void ApeFingers(float t, float[] e) { }

	private void ArmTurns(Arm a, float forward, float outward, float bend, float roll, float wrist) { }

	private Vector3 At(Arm a, Vector3 m) { }

	private void Awake() { }

	private void Bake() { }

	private Vector3 Body(Vector3 m) { }

	private Vector3 BodyOf(Vector3 world) { }

	private void Boss() { }

	private void BossBeat(float t) { }

	private static Bounds Bounds(Transform t) { }

	private void Build() { }

	private float Bump(float t, float a, float b, float c, float d) { }

	private static float ChestFront(float x, float y, bool suit) { }

	private void CoinInHand(float palmward) { }

	private void Cowboy() { }

	private void Crush() { }

	private void CrushMoves(float t) { }

	private void Curl(List<Knuckle> hand, Func<float, int, float> amountAt, float t, float wave) { }

	private void Curl(List<Knuckle> hand, Func<float, float> amountAt, float t, float wave) { }

	private static float Dot4(float[] a, float[] b, int c) { }

	private Transform FindBone(string n) { }

	private List<Knuckle> Fingers(Arm a, float scale) { }

	private void FlyThrown(float t) { }

	private void Fresh() { }

	protected Vector3 FromStand(Vector3 local) { }

	private static Vector3 FrontOf(Bounds b, Vector3 ahead) { }

	protected Quaternion get_Frame() { }

	private bool get_IsMonster() { }

	public float get_LoopLength() { }

	protected Transform get_Stand() { }

	protected Matrix4x4 get_StandMatrix() { }

	private Transform get_thrown() { }

	private Renderer get_thrownSkin() { }

	public float[] get_TossMisses() { }

	public float[] get_TossSpeeds() { }

	public float[] get_TossTimes() { }

	private ArmKey GunHand(Arm a, Vector3 m, Vector3 muzzle, Vector3 top, Vector3 elbow) { }

	private ArmKey Hand(Arm a, Vector3 m, Vector3 elbow, Vector3 finger, Vector3 palm, float on = null, float chest = null, float head = null) { }

	private static void HandFrame(Arm a, out Vector3 finger, out Vector3 palm) { }

	private float Heft(float t) { }

	private void Hold(float t, float[] extra) { }

	private void HoldOfAct(float t, float[] extra) { }

	private static ArmKey Idle(Arm a) { }

	private float Inspect(float t) { }

	private void Jaw(float deg) { }

	protected Key K(float t) { }

	protected Vector3 KeyPoint(Arm a, Vector3 at) { }

	private void LateUpdate() { }

	private void Lift(float deg) { }

	private void LiftShoulder(Arm a, Vector3 target, float on) { }

	private float LiftWay(Transform shoulder, Arm a) { }

	private void Look(float t, float[] extra) { }

	protected void LookAt(Vector3 point, float on) { }

	private void LookOfAct(float t, float[] extra) { }

	protected void Loop(float seconds, int breaths) { }

	private Arm MakeArm(Func<string, Transform> find, bool left) { }

	private void MonsterDriven(List<Transform> list) { }

	private void MonsterFingers(float t) { }

	private void MonsterLook(float t) { }

	private void MonsterMotion(float t) { }

	private void MonsterProps(Func<string, Transform> find) { }

	private void Nerd() { }

	private static float Of(float[] by, int finger) { }

	private static Vector3 OnChest(float x, float y, bool suit, float out_) { }

	private void OnEnable() { }

	private void Pickaxe() { }

	private void PickaxeMoves(float t) { }

	protected Vector3 PointNow(Vector3 standPoint, float onChest, float onHead) { }

	public void PoseAt(float t) { }

	public void Prepare() { }

	private void PrepareTosses() { }

	private void Props(Func<string, Transform> find) { }

	private void PropsOfAct(Func<string, Transform> find) { }

	private void Push(float k) { }

	protected static ArmKey Reach(Vector3 at, Vector3 elbow, Vector3 finger, Vector3 palm, float on = null, float chest = null, float head = null) { }

	private void Reach(Arm a, ArmKey k) { }

	private ArmKey Relax(Arm a, float wide = null, float ahead = null) { }

	private void Rest() { }

	private static void RestArm(Arm a) { }

	private void RestFingers() { }

	private static void RestKnuckles(List<Knuckle> hand) { }

	private void RestProps() { }

	private void RestPropsOfAct() { }

	private float Rev(float t) { }

	private void Robot() { }

	private void RobotMoves(float t) { }

	private static void Roll(Transform bone, Transform child, float deg) { }

	private void Rot() { }

	private void RotMoves(float t) { }

	private void Routine() { }

	private void RoutineOf(Act which) { }

	private void Sample(float t, float[] into) { }

	private void SampleKeys(float t, float[] into) { }

	private int Seen() { }

	private float Settle(float t, float from, float size, float period, float fade) { }

	private float Shape(float[] shape, float w, float x, int finger, float flex = null, float phase = null) { }

	private static float Side(float[] sample, float[] reference, int c) { }

	private static float SinkOf(Act a) { }

	private static float Slope(float a, float b, float c, float ha, float hc) { }

	private static float Smooth(float x) { }

	private static float Spin(float t, float loopLen, float from, float to, float turns) { }

	private static float SpinOf(float t, float loopLen, float from, float span, float rampUp, float rampDown, float turns) { }

	private void SpinRevolver(float t) { }

	private void Spread(Arm a, Quaternion handTo) { }

	private Vector3 Target(Arm a, ArmKey k) { }

	private Vector3 ThrownLook(float t) { }

	private void Tip(float deg) { }

	protected Vector3 ToStand(Vector3 world) { }

	private ArmKey Touch(Arm a, Vector3 tip, Vector3 elbow, Vector3 finger, Vector3 palm, float chest = null, float head = null, float pads = null) { }

	private void Tug(float deg) { }

	private void Turn(Transform bone, Vector3 bodyAxis, float deg) { }

	private void Turn(Transform lower, Transform upper, Vector3 by, float first) { }

	private static float Twist(Quaternion parentBind, Quaternion childBind, Quaternion parentNow, Quaternion childNow, Vector3 along) { }

	private void Vip() { }

	private float Wave(float t, int times, float phase = null) { }

	private static float Window(float t, float a, float b, float c, float d) { }

	private void Wrote() { }

}

