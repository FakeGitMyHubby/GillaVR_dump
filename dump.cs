using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Fusion;
using Fusion.Photon.Realtime;
using Fusion.Sockets;
using GorillaLocomotion;
using Liv.Lck;
using Liv.Lck.Recorder;
using Oculus.Platform;
using Oculus.Platform.Models;
using Photon.Client;
using Photon.Realtime;
using Photon.Voice.Fusion;
using Photon.Voice.Unity;
using PlayFab;
using PlayFab.ClientModels;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Experimental.Rendering;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using UnityEngine.Networking;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR;

[assembly: AssemblyVersion("0.0.0.0")]
public class ApeAvatarDriver : MonoBehaviour
{
	public Transform headTarget;

	public Transform leftHandTarget;

	public Transform rightHandTarget;

	public Transform headBone;

	public Transform eyeL;

	public Transform eyeR;

	public Transform upperArmL;

	public Transform forearmL;

	public Transform handL;

	public Transform upperArmR;

	public Transform forearmR;

	public Transform handR;

	public Transform indexL;

	public Transform pinkieL;

	public Transform indexR;

	public Transform pinkieR;

	public float eyeBack;

	public float turnSmoothing;

	public float bodyTiltFollow;

	[NonSerialized]
	public bool turnHeld;

	public const float HeldNeckTwist = default(float);

	public float maxStretch;

	public float elbowFollowsHand;

	public float forearmTwist;

	public float handScale;

	public float handPitch;

	public float gripDepth;

	public float handDepth;

	public Vector3 handRotTrimL;

	public Vector3 handRotTrimR;

	public Vector3 palmSurfaceL;

	public Vector3 palmSurfaceR;

	private Vector3 headOffset;

	private Quaternion headRotOffset;

	private Quaternion handOffsetL;

	private Quaternion handOffsetR;

	private Vector3 palmLocalL;

	private Vector3 palmLocalR;

	private Vector3 palmDirL;

	private Vector3 palmDirR;

	private Quaternion restUpperL;

	private Quaternion restLowerL;

	private Quaternion restHandL;

	private Quaternion restUpperR;

	private Quaternion restLowerR;

	private Quaternion restHandR;

	private Vector3 restLowerPosL;

	private Vector3 restLowerPosR;

	private Vector3 restHandPosL;

	private Vector3 restHandPosR;

	private Vector3 restUpperScaleL;

	private Vector3 restUpperScaleR;

	private Vector3 restLowerScaleL;

	private Vector3 restLowerScaleR;

	private int axisL;

	private int axisR;

	private Vector3 poleL;

	private Vector3 poleR;

	private float twistL;

	private float twistR;

	private float yaw;

	private float headYaw;

	private Quaternion tilt;

	private bool ready;

	public float BodyYaw => 0f;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void CalibrateHand(Transform hand, Transform index1, Transform pinkie1, float palmSide, Vector3 surface, out Quaternion offset, out Vector3 palmLocal, out Vector3 palmDir)
	{
		offset = default;
		palmLocal = default;
		palmDir = default;
	}

	public static void HandFrame(Transform hand, Transform index1, Transform pinkie1, bool left, out Vector3 finger, out Vector3 palm, out Vector3 knuckles)
	{
		finger = default;
		palm = default;
		knuckles = default;
	}

	private void LateUpdate()
	{
	}

	private void DriveArm(Transform upper, Transform lower, Transform end, Transform target, Quaternion restUpper, Quaternion restLower, Quaternion restHand, Vector3 restLowerPos, Vector3 restHandPos, Vector3 restUpperScale, Vector3 restLowerScale, Quaternion handOffset, Vector3 trim, Vector3 palmLocal, Vector3 palmDir, float side, int axis, Quaternion body, ref Vector3 pole, ref float twist)
	{
	}

	public static float TwistAngle(Quaternion q, Vector3 axis)
	{
		return 0f;
	}

	private static float Unwrap(float angle, float last)
	{
		return 0f;
	}

	private static int DominantAxis(Vector3 v)
	{
		return 0;
	}

	private static Vector3 ScaleAlong(Vector3 scale, int axis, float s)
	{
		return default;
	}

	public static void SolveTwoBone(Transform upper, Transform lower, Transform end, Vector3 target, Vector3 pole)
	{
	}
}
public class ApeColor : MonoBehaviour
{
	public Renderer body;

	public Renderer[] parts;

	public int materialIndex;

	public Texture2D tintTexture;

	public Color furColor;

	private static Color32[] source;

	private static Texture2D sourceTex;

	private Texture2D tex;

	private Material mat;

	private Renderer[] kept;

	private Material[][] madeWith;

	private static readonly List<Material> now;

	private static readonly HashSet<(int, int)> told;

	private static void Forget()
	{
	}

	private void Start()
	{
	}

	private void MakeMaterial()
	{
	}

	private void LateUpdate()
	{
	}

	public void SetColorCode(int r, int g, int b)
	{
	}

	public bool SetColorHex(string hex)
	{
		return false;
	}

	public void SetColor(Color c)
	{
	}

	private void OnDestroy()
	{
	}
}
public class ApeFace : MonoBehaviour
{
	public SkinnedMeshRenderer face;

	public Transform head;

	public Transform eyeL;

	public Transform eyeR;

	public MicLevel mic;

	public float externalLevel;

	public float screamFrom;

	public float wobble;

	public float openSpeed;

	public float closeSpeed;

	public float screamEyes;

	public float shake;

	public float shakeSpeed;

	public float pupilReach;

	public int playerId;

	public float lookRange;

	public float maxEyeAngle;

	public float eyeSpeed;

	private static readonly List<ApeFace> all;

	private static readonly int BaseMapST;

	private readonly List<(SkinnedMeshRenderer, int, int)> alongWith;

	private int mouthIdx;

	private int screamIdx;

	private int eyeSlot;

	private float mouth;

	private float scream;

	private float swellShown;

	private float shapeGrowth;

	private Quaternion restL;

	private Quaternion restR;

	private Vector3 gazeL;

	private Vector3 gazeR;

	private Vector3 sideL;

	private Vector3 sideR;

	private Vector3 baseL;

	private Vector3 baseR;

	private Vector3 setL;

	private Vector3 setR;

	private Vector3 placeL;

	private Vector3 placeR;

	private Vector3 growL;

	private Vector3 growR;

	private bool held;

	private MaterialPropertyBlock eyeBlock;

	private bool ready;

	private bool <MouthShut>k__BackingField;

	private bool <EyesCovered>k__BackingField;

	private float <EyesOut>k__BackingField;

	public float Scream => 0f;

	public float Talk => 0f;

	public bool MouthShut
	{
		get
		{
			return <MouthShut>k__BackingField;
		}
		set
		{
			<MouthShut>k__BackingField = value;
		}
	}

	public bool EyesCovered
	{
		get
		{
			return <EyesCovered>k__BackingField;
		}
		set
		{
			<EyesCovered>k__BackingField = value;
		}
	}

	public float EyesOut
	{
		get
		{
			return <EyesOut>k__BackingField;
		}
		set
		{
			<EyesOut>k__BackingField = value;
		}
	}

	public static bool Held(Transform bone, out Vector3 place, out Vector3 scale)
	{
		place = default;
		scale = default;
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private static float EyeGrowth(SkinnedMeshRenderer smr, int shape, Transform eyeBone, out Vector3 from)
	{
		from = default;
		return 0f;
	}

	public Vector3 Unswelled(Transform eye)
	{
		return default;
	}

	private void Swell(float k, float total)
	{
	}

	private void Hold(float open)
	{
	}

	private static void HoldOne(Transform eye, ref Vector3 size, ref Vector3 set, Vector3 place, Vector3 from, float k)
	{
	}

	private void Pupils(float total)
	{
	}

	private Transform ClosestOtherHead()
	{
		return null;
	}

	private void Aim(Transform eye, Quaternion rest, Vector3 gaze, Vector3 side, Transform target, float dt)
	{
	}

	private static Quaternion TurnedOut(Vector3 gaze, Vector3 side, float degrees)
	{
		return default;
	}
}
public class AmbientLoop : MonoBehaviour
{
	private void OnEnable()
	{
	}
}
public static class GillaEars
{
	private static AudioListener last;

	public static AudioListener Listening => null;
}
public class GillaSounds : ScriptableObject
{
	public ReverbProbe.SurfaceSet[] surfaces;

	public AudioClip[] keyPresses;

	public float keyPressVolume;

	private static GillaSounds loaded;

	public static GillaSounds Get()
	{
		return null;
	}

	public ReverbProbe.SurfaceSet For(SurfaceKind kind)
	{
		return null;
	}
}
public class GillaSurface : MonoBehaviour
{
	public SurfaceKind kind;
}
public class RemoteHandHits : MonoBehaviour
{
	public Transform left;

	public Transform right;

	public float reach;

	public float minSpeed;

	public float hardHitSpeed;

	public float volume;

	public float minInterval;

	public float minAirTime;

	private const int Solid = default(int);

	private AudioSource[] sources;

	private int next;

	private bool wasL;

	private bool wasR;

	private bool started;

	private Vector3 lastL;

	private Vector3 lastR;

	private float coolL;

	private float coolR;

	private float offL;

	private float offR;

	private float speedL;

	private float speedR;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private void Hand(Vector3 pos, ref bool was, ref Vector3 last, ref float cool, ref float off, ref float lastSpeed, float dt)
	{
	}
}
public class ReverbProbe : MonoBehaviour
{
	[Serializable]
	public class SurfaceSet
	{
		public SurfaceKind kind;

		public AudioClip[] clips;

		public float volume;
	}

	public float range;

	public float blend;

	private AudioReverbZone zone;

	private float enclosed;

	private float size;

	private float nextProbe;

	private static readonly Vector3[] Dirs;

	private const int Solid = default(int);

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private static void AddToListener()
	{
	}

	private static Vector3[] MakeDirs()
	{
		return null;
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	internal static float <Update>g__Mix|13_0(float h, float c, float g, ref CosmeticCatalog.<>c__DisplayClass13_0 P_3)
	{
		return 0f;
	}
}
public enum SurfaceKind
{
	// error: enumerator has no value
	Concrete,
	// error: enumerator has no value
	Metal,
	// error: enumerator has no value
	MetalGrate,
	// error: enumerator has no value
	Glass,
	// error: enumerator has no value
	Wood,
	// error: enumerator has no value
	Dirt,
	// error: enumerator has no value
	Plastic,
	// error: enumerator has no value
	Soft
}
public static class Surfaces
{
	private static readonly Dictionary<Collider, SurfaceKind> known;

	private static readonly List<string> names;

	private static readonly int BaseMap;

	private static readonly Collider[] near;

	private static readonly (SurfaceKind, string[])[] Words;

	public static SurfaceKind KindOf(Collider c)
	{
		return (SurfaceKind)0;
	}

	public static Collider Under(Vector3 at, float radius, int layers)
	{
		return null;
	}

	public static bool Play(AudioSource src, Collider surface, float loud, float pitchMin = default(float), float pitchMax = default(float))
	{
		return false;
	}

	private static SurfaceKind Find(Collider c)
	{
		return (SurfaceKind)0;
	}
}
public enum CosmeticSlot
{
	// error: enumerator has no value
	Head,
	// error: enumerator has no value
	Face,
	// error: enumerator has no value
	Eyes,
	// error: enumerator has no value
	Body,
	// error: enumerator has no value
	Hands,
	// error: enumerator has no value
	Back,
	// error: enumerator has no value
	Skin,
	// error: enumerator has no value
	Toy
}
public class CosmeticCatalog : ScriptableObject
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass13_0
	{
		public float hall;

		public float cave;

		public float generic;
	}

	[Serializable]
	public class Entry
	{
		public string name;

		public string label;

		public CosmeticSlot slot;

		public int price;

		public GameObject prefab;

		public Texture2D eyeTexture;

		public float eyeScale;

		public float eyeTurn;

		public Material eyeMaterial;

		public string comesWith;

		public string wornWith;

		public bool retired;

		public bool shutsMouth;

		public bool tucksEars;
	}

	public Entry[] cosmetics;

	public Coins.Bundle[] bundles;

	private static CosmeticCatalog loaded;

	public static int Count => 0;

	public static int BundleCount => 0;

	public static CosmeticCatalog Get()
	{
		return null;
	}

	public static Entry Of(int id)
	{
		return null;
	}

	public static byte IdOf(string name)
	{
		return 0;
	}

	public static Coins.Bundle BundleAt(int i)
	{
		return null;
	}

	public static Coins.Bundle BundleNamed(string name)
	{
		return null;
	}

	public static Coins.Bundle BundleWithSku(string sku)
	{
		return null;
	}

	public static List<byte> IdsOf(Coins.Bundle b)
	{
		return null;
	}

	public static List<Entry> WornWith(string skin)
	{
		return null;
	}

	public static GameObject Display(Entry e)
	{
		return null;
	}
}
public static class Cosmetics
{
	public const int Slots = default(int);

	private static readonly byte[] worn;

	private static bool loaded;

	public static byte[] Disguise;

	public static byte Head => 0;

	public static byte Face => 0;

	public static string WornNames => null;

	public static byte In(CosmeticSlot slot)
	{
		return 0;
	}

	public static void Wear(string name)
	{
	}

	public static void Wear(byte id)
	{
	}

	public static void TakeOff(CosmeticSlot slot)
	{
	}

	public static bool IsWearing(byte id)
	{
		return false;
	}

	private static void Set(CosmeticSlot slot, byte id)
	{
	}

	public static void Adopt(string[] names)
	{
	}

	private static string Key(CosmeticSlot slot)
	{
		return null;
	}

	private static void Load()
	{
	}
}
public static class Coins
{
	[Serializable]
	public class Bundle
	{
		public string name;

		public string label;

		public string[] items;

		public int price;

		public int coins;

		public bool realMoney;

		public string sku;

		public string usd;

		public string tag;

		public bool xpBoost;

		public int dailyCoins;
	}

	private const string BalanceKey = null;

	private const string OwnedKey = null;

	private const string BoltsKey = null;

	public const int Starting = default(int);

	public static bool Infinite;

	private static bool loaded;

	private static int balance;

	private static int bolts;

	private static readonly HashSet<string> owned;

	private static Action m_Changed;

	public static int Balance => 0;

	public static string Text => null;

	public static int Bolts => 0;

	public static string BoltsText => null;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void AddBolts(int amount)
	{
	}

	public static void AddBoltsHere(int amount)
	{
	}

	public static void SpendBolts(int amount, string item)
	{
	}

	public static bool Owns(byte id)
	{
		return false;
	}

	private static bool OwnerHas(CosmeticCatalog.Entry e)
	{
		return false;
	}

	public static bool OwnsName(string name)
	{
		return false;
	}

	public static int PriceOf(Bundle b)
	{
		return 0;
	}

	public static bool OwnsAll(Bundle b)
	{
		return false;
	}

	public static bool Buy(Bundle b)
	{
		return false;
	}

	public static void EditorGiven(Bundle b)
	{
	}

	public static bool Buy(IEnumerable<byte> ids, int price = default(int))
	{
		return false;
	}

	public static void Add(int amount)
	{
	}

	public static void Adopt(int coins, string[] names, int boltCount = default(int))
	{
	}

	private static void Load()
	{
	}

	private static void Save()
	{
	}
}
public class CosmeticFloppy : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Converter<CosmeticCatalog.Entry, string> <>9__30_0;

		internal string <Buy>b__30_0(CosmeticCatalog.Entry x)
		{
			return null;
		}
	}

	public CosmeticMotion.Limb[] limbs;

	private const int Steps = default(int);

	private const float LongestFrame = default(float);

	private const float Teleported = default(float);

	private bool started;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void LateUpdate()
	{
	}

	public void Step(float dt)
	{
	}
}
public class CosmeticMotion : MonoBehaviour
{
	[Serializable]
	public class Limb
	{
		public Transform bone;

		public Transform tip;

		public float stiffness;

		public float damping;

		public float sag;

		public float maxAngle;

		[NonSerialized]
		public Quaternion rest;

		[NonSerialized]
		public Vector3 at;

		[NonSerialized]
		public Vector3 vel;

		[NonSerialized]
		public Vector3 lastTip;
	}

	public float spinPerMetre;

	public float maxSpin;

	public float idleSpin;

	public float spinDown;

	public float swayStiffness;

	public float swayDamping;

	public float swayPerAccel;

	public float maxSway;

	private readonly List<CosmeticWearer.Part> spins;

	private readonly List<CosmeticWearer.Part> sways;

	private Vector3 lastPos;

	private float spinAngle;

	private float spinSpeed;

	private bool started;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void LateUpdate()
	{
	}

	private static Vector3 Tip(CosmeticWearer.Part p)
	{
		return default;
	}
}
public class CosmeticSkin : MonoBehaviour
{
	public Material body;

	public bool furTint;

	public Material eyes;

	public Material blood;

	public string[] pieces;

	public Mesh[] suitMeshes;

	public string[] suitPieces;

	public Material suitMaterial;

	public Mesh suitTrim;

	public Material suitCloth;

	public static readonly int FurColor;

	public bool Covers(Renderer r)
	{
		return false;
	}
}
public enum ToyKind
{
	// error: enumerator has no value
	Scythe,
	// error: enumerator has no value
	BlackHole,
	// error: enumerator has no value
	Monkey
}
public class CosmeticToy : MonoBehaviour
{
	public ToyKind kind;

	public Transform grip;

	public Transform grab;

	public float reach;

	private const float PalmSkin = default(float);

	public static readonly Vector3 FingersInHand;

	public static readonly Vector3 HeadInHand;

	private const float IntoPalm = default(float);

	public Vector3 GrabPoint => default;

	public void PoseIn(Transform hand, float palmSide = default(float))
	{
	}

	public void Sit(Vector3 at, Vector3 behind)
	{
	}

	public void PoseAt(Vector3 at, Quaternion turn)
	{
	}

	public static float Elastic(float t)
	{
		return 0f;
	}
}
public class CosmeticWearer : MonoBehaviour
{
	private class Part
	{
		public Transform t;

		public Quaternion rest;

		public Vector3 tip;

		public Vector3 lastTip;

		public Vector3 vel;

		public Vector3 lastVel;

		public Vector3 acc;

		public Vector3 angle;

		public Vector3 speed;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<SkinnedMeshRenderer> <>9__74_0;

		internal bool <WearSuit>b__74_0(SkinnedMeshRenderer p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass62_0
	{
		public CosmeticCatalog.Entry e;

		internal bool <OverTheEyes>b__0(string w)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass74_0
	{
		public CosmeticSkin info;

		public int i;

		public Predicate<SkinnedMeshRenderer> <>9__1;

		internal bool <WearSuit>b__1(SkinnedMeshRenderer p)
		{
			return false;
		}
	}

	public bool local;

	public bool skinOnly;

	private Dismemberment body;

	private SkinnedMeshRenderer skin;

	private SkinnedMeshRenderer eyes;

	private readonly List<(SkinnedMeshRenderer, Renderer)> suits;

	private int eyeSlot;

	private Transform headBone;

	private Transform spineBone;

	private Transform handL;

	private Transform handR;

	private Transform knucklesL;

	private readonly byte[] ids;

	private readonly List<GameObject>[] worn;

	private readonly List<Renderer> onHead;

	private bool headChanged;

	private MaterialPropertyBlock eyeBlock;

	private MaterialPropertyBlock furBlock;

	private readonly List<(Transform, Vector3)> eyeBones;

	private static readonly int BaseMap;

	private readonly List<(Renderer, int)> furSlots;

	private readonly Dictionary<Renderer, Material[]> beforeSkin;

	private CosmeticSkin look;

	private Material eyeBefore;

	private Material bloodBefore;

	private Material eyeMat;

	private Texture2D eyeTex;

	private float eyeSize;

	private float eyeOut;

	private ApeColor colour;

	private Color shownFur;

	private bool earsTucked;

	private CosmeticToy toy;

	private int toyState;

	private Transform toyLeft;

	private Transform toyRight;

	private Vector3 toyFromPos;

	private Quaternion toyFromRot;

	private Quaternion toyRest;

	private float toyHome;

	private float toyPop;

	private bool toyOnBody;

	private bool toyWasAway;

	private ApeFace <Face>k__BackingField;

	public Func<bool> backHidden;

	private readonly List<GameObject> hiddenBack;

	private static readonly string[] OverEyes;

	private static readonly CosmeticSlot[] Stains;

	private static readonly Vector4 EarZone;

	private static readonly Vector3 EarRoot;

	private static readonly Vector3 EarKeep;

	private const float EarEase = default(float);

	private const float EarsOut = default(float);

	private static readonly Dictionary<Mesh, Mesh> tuckedOf;

	private static readonly Dictionary<Mesh, Mesh> untuckedOf;

	public ApeFace Face
	{
		get
		{
			return <Face>k__BackingField;
		}
		private set
		{
			<Face>k__BackingField = value;
		}
	}

	public bool CoversEyes => false;

	private bool ShutsMouth => false;

	public bool BackFrame(out Vector3 at, out Quaternion turn)
	{
		at = default;
		turn = default;
		return false;
	}

	public bool BackFrame(out Vector3 at, out Quaternion turn, out float scale)
	{
		at = default;
		turn = default;
		scale = default;
		return false;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public void Show(byte head, byte face)
	{
	}

	public void Show(byte[] bySlot)
	{
	}

	public byte In(CosmeticSlot slot)
	{
		return 0;
	}

	public IEnumerable<GameObject> Worn()
	{
		return null;
	}

	public bool TopOfHead(out float top)
	{
		top = default;
		return false;
	}

	public static bool OverTheEyes(CosmeticCatalog.Entry e)
	{
		return false;
	}

	public void HoldToy(int state, Transform left, Transform right)
	{
	}

	public void Put(CosmeticSlot slot, byte id, bool again = default(bool))
	{
	}

	private void HideBack(bool hide)
	{
	}

	public void Stainable(List<(string, Renderer, Mesh)> into)
	{
	}

	private static void Gone(GameObject go)
	{
	}

	private void Attach(GameObject go, Transform bone)
	{
	}

	private void Skin(CosmeticCatalog.Entry e)
	{
	}

	private void WearSuit(CosmeticSkin info)
	{
	}

	private void Over(SkinnedMeshRenderer under, string name, Mesh mesh, Material[] materials)
	{
	}

	private Material Unwounded(Material m)
	{
		return null;
	}

	private void KeepSkin()
	{
	}

	private void Tint()
	{
	}

	private ApeColor FindColour()
	{
		return null;
	}

	private void Eyes()
	{
	}

	private bool TornFor(string fx)
	{
		return false;
	}

	private void PoseToy(float dt)
	{
	}

	public static Mesh EarsTucked(Mesh head)
	{
		return null;
	}

	public static void TuckEars(Vector3[] v, float scale)
	{
	}

	private static bool Tucked(Mesh head)
	{
		return false;
	}

	private void KeepEars()
	{
	}

	private void OnTorn(ApePart part, GameObject piece)
	{
	}

	private void PutBack()
	{
	}

	private static void Layer(GameObject go, int layer)
	{
	}

	public static Quaternion OnBone(SkinnedMeshRenderer skin, Transform bone)
	{
		return default;
	}

	public static Quaternion OnHead(SkinnedMeshRenderer skin, Transform head)
	{
		return default;
	}
}
public class Debris : MonoBehaviour
{
	private ParticleSystem chips;

	private ParticleSystem dust;

	private static Material material;

	private static Mesh cube;

	private const int Solid = default(int);

	private static readonly Color ChipLight;

	private static readonly Color ChipDark;

	private static readonly Color DustLight;

	private static readonly Color DustDark;

	public static Debris On(Component owner)
	{
		return null;
	}

	public void Chips(Vector3 at, Vector3 outward, int count, float force = default(float), float spread = default(float))
	{
	}

	public void Puff(Vector3 at, Vector3 outward, Vector3 side, float width, int count, float force = default(float))
	{
	}

	private static Vector3 Side(Vector3 outward)
	{
		return default;
	}

	private bool Ensure()
	{
		return false;
	}

	private ParticleSystem Make(string name, float gravity, int max, bool collide, AnimationCurve size)
	{
		return null;
	}
}
public class DesktopTestRig : MonoBehaviour
{
	public Transform head;

	public Transform leftHand;

	public Transform rightHand;

	public float moveSpeed;

	public float lookSpeed;

	private float yaw;

	private float pitch;

	private bool active;

	private static readonly Quaternion GripFromAim;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
public class DismemberGroup : MonoBehaviour
{
	public Dismemberment[] copies;

	public float flingSpeed;

	public float tearHaptic;

	public float tearHapticSeconds;

	public bool IsTorn(ApePart part)
	{
		return false;
	}

	public void Tear(ApePart part)
	{
	}

	public void Saw(ApePart part, GillaRip.Along along)
	{
	}

	public bool SawReady(ApePart part, GillaRip.Along along)
	{
		return false;
	}

	private void Buzz(XRNode node)
	{
	}

	public void ResetAll()
	{
	}
}
public enum ApePart
{
	// error: enumerator has no value
	Head,
	// error: enumerator has no value
	ArmL,
	// error: enumerator has no value
	ArmR
}
public class Dismemberment : MonoBehaviour
{
	private sealed class <Worn>d__58 : !!0, !0, !!0, !0, !!0
	{
		private int <>1__state;

		private GameObject <>2__current;

		private int <>l__initialThreadId;

		public CosmeticWearer <>4__this;

		private List<GameObject>[] <>7__wrap1;

		private int <>7__wrap2;

		private Enumerator<, > <>7__wrap3;

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Worn>d__58(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	public class Part
	{
		public ApePart id;

		public SkinnedMeshRenderer renderer;

		public Transform joint;

		public Transform jointOut;

		public GameObject stump;

		public bool torn;

		public bool sawn;

		public Vector4 sawPlane;
	}

	private sealed class <>c__DisplayClass32_0
	{
		public SkinnedMeshRenderer skin;

		internal bool <SetCaps>b__0(Part p)
		{
			return false;
		}
	}

	public Part[] parts;

	public bool spawnPieces;

	public Material bloodMaterial;

	public Material fleshMaterial;

	public float pieceLifetime;

	public AudioClip[] tearSounds;

	public float tearVolume;

	public AudioClip[] dropSounds;

	public float bleedSeconds;

	public int bleedPulses;

	public int gushDroplets;

	public int pieceOwner;

	[NonSerialized]
	private readonly int[] sawnAgain;

	private readonly List<GameObject> pieces;

	private static readonly ProfilerMarker TearMark;

	private static readonly ProfilerMarker TearPieceMark;

	private static readonly ProfilerMarker TearCapsMark;

	private static readonly ProfilerMarker TearSoundMark;

	private static readonly ProfilerMarker TearBloodMark;

	private static readonly ProfilerMarker TearStainsMark;

	private static readonly ProfilerMarker TearStrandsMark;

	private List<SkinnedMeshRenderer> capped;

	private Material capFlesh;

	private static Material anyFlesh;

	private Action<ApePart, GameObject> m_PartTorn;

	private Action m_PartsReset;

	public event Action<ApePart, GameObject> PartTorn
	{
		add
		{
		}
		remove
		{
		}
	}

	public event Action PartsReset
	{
		add
		{
		}
		remove
		{
		}
	}

	private void Awake()
	{
	}

	public void SetCaps()
	{
	}

	public static Material[] WithCaps(SkinnedMeshRenderer skin)
	{
		return null;
	}

	public bool IsTorn(ApePart id)
	{
		return false;
	}

	public void Tear(ApePart id, Vector3 impulse)
	{
	}

	public void Sawn(ApePart id, GameObject piece, Vector3 at, Vector3 outWay, GillaRip.Along along)
	{
	}

	private static Transform NearestBone(Part p, Vector3 at)
	{
		return null;
	}

	private Vector3 SprayDir(Part p)
	{
		return default;
	}

	public void ResetAll()
	{
	}

	public void Take(GameObject piece)
	{
	}

	public List<GameObject> TakePieces()
	{
		return null;
	}

	public Part Find(ApePart id)
	{
		return null;
	}

	private GameObject SpawnPiece(Part p, Vector3 impulse)
	{
		return null;
	}

	internal static void <SpawnPiece>g__Clear|43_0(Collider c, ref GillaAtmosphere.<>c__DisplayClass43_0 P_1)
	{
	}
}
public static class Blood
{
	private static Mesh s_drop;

	private static GillaGoreAssets s_gore;

	private static readonly ProfilerMarker BloodMark;

	private static readonly Color Dark;

	private static readonly Color Bright;

	private const int IgnoreLayers = default(int);

	private const float Budget = default(float);

	private const float Lately = default(float);

	private const float Least = default(float);

	private const float Thin = default(float);

	private const float Most = default(float);

	private static float let;

	private static float letAt;

	private const int ChainMostDrops = default(int);

	private const int ChainMostBits = default(int);

	private static ParticleSystem chainDrops;

	private static ParticleSystem chainBits;

	private static GillaGoreAssets Gore => null;

	private static Material RoomLit(Material given)
	{
		return null;
	}

	private static void Fresh()
	{
	}

	public static float Share(float want)
	{
		return 0f;
	}

	private static short Some(float n)
	{
		return 0;
	}

	public static void Spray(Transform at, Vector3 dir, Material mat, float seconds, int burst, int pulses, float fine = default(float))
	{
	}

	public static void Burst(Vector3 at, Vector3 dir, Material mat, float size = default(float))
	{
	}

	public static void Chain(Vector3 at, Vector3 dir, int drops, int bits = default(int))
	{
	}

	public static void WarmChain(Vector3 at)
	{
	}

	private static ParticleSystem ChainSystem(ref ParticleSystem kept, bool bits)
	{
		return null;
	}

	public static void Yolk(Vector3 at, Vector3 dir)
	{
	}

	public static void Punch(Transform at, Vector3 dir, Material mat)
	{
	}

	private static ParticleSystem Particles(string name, Transform at, Vector3 dir, Material mat, float seconds, int most)
	{
		return null;
	}

	private static AnimationCurve Pulses(int count)
	{
		return null;
	}

	private static Mesh Drop()
	{
		return null;
	}
}
public class DragonBreath : MonoBehaviour
{
	public ParticleSystem flames;

	public ParticleSystem embers;

	public ParticleSystem smoke;

	public Light glow;

	public AudioSource roar;

	public float from;

	public float flameRate;

	public float emberRate;

	public float smokeRate;

	public float glowIntensity;

	public float roarVolume;

	public float talkFire;

	private ApeFace face;

	private float fire;

	private bool mirror;

	private bool firstPerson;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private static float Yours(out float talk)
	{
		talk = default;
		return 0f;
	}

	private void Set(float k)
	{
	}

	private static void Rate(ParticleSystem ps, float rate)
	{
	}
}
public class DragonTail : MonoBehaviour
{
	public Transform[] segments;

	public float swish;

	public float swishRate;

	public float fastBoost;

	public float drag;

	public float maxDrag;

	private Quaternion[] rest;

	private Vector3 lastPos;

	private Vector3 vel;

	private float phase;

	private bool started;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void LateUpdate()
	{
	}
}
public class DragonWings : MonoBehaviour
{
	public Transform wingL;

	public Transform wingR;

	public Transform tipL;

	public Transform tipR;

	public Vector3 fold;

	public Vector3 tipFold;

	public float airUp;

	public float airAlong;

	public float stiffness;

	public float damping;

	public float beat;

	public float beatRate;

	private Quaternion restL;

	private Quaternion restR;

	private Quaternion restTipL;

	private Quaternion restTipR;

	private Vector3 lastPos;

	private Vector3 vel;

	private float open;

	private float openSpeed;

	private float airFor;

	private float groundFor;

	private float phase;

	private float flap;

	private bool started;

	private bool ready;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void LateUpdate()
	{
	}

	public void Show(float openness)
	{
	}

	private void Pose(Transform wing, Transform tip, Quaternion rest, Quaternion tipRest, float side, float swing)
	{
	}
}
public class FallRespawn : MonoBehaviour
{
	public float fallBelow;

	private const int NotFloors = default(int);

	private GorillaLocomotion.Player gt;

	private Transform head;

	private float killY;

	private float tall;

	private Vector3 spawnFeet;

	private Vector3 spawnFacing;

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private static void Attach()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Put(Vector3 eyes)
	{
	}
}
public class FollowRotation : MonoBehaviour
{
	public Transform source;

	private void LateUpdate()
	{
	}
}
public static class GillaAnonymous
{
	private static readonly string[] Hats;

	private static readonly string[] Others;

	private static bool <On>k__BackingField;

	private static int <Level>k__BackingField;

	public static bool On
	{
		get
		{
			return <On>k__BackingField;
		}
		private set
		{
			<On>k__BackingField = value;
		}
	}

	public static int Level
	{
		get
		{
			return <Level>k__BackingField;
		}
		private set
		{
			<Level>k__BackingField = value;
		}
	}

	public static void Set(bool on)
	{
	}

	private static void Put(byte[] look, string name)
	{
	}

	private static void Forget()
	{
	}
}
public class GillaAreas : MonoBehaviour
{
	public const float Near = default(float);

	public const float Far = default(float);

	private const int Looked = default(int);

	private const int LookedAfterJump = default(int);

	private const float Jump = default(float);

	public float near;

	public float far;

	private Renderer[] renderers;

	private Bounds[] boxes;

	private bool[] on;

	private int next;

	private int jumpLeft;

	private Vector3 last;

	public int Count => 0;

	public IReadOnlyList<Renderer> Renderers => null;

	public static GillaAreas Make(Transform baseRoot)
	{
		return null;
	}

	private void OnDestroy()
	{
	}

	private void Gather(Transform baseRoot)
	{
	}

	public static bool Moves(Transform part)
	{
		return false;
	}

	private static Vector3 Eyes()
	{
		return default;
	}

	private void Update()
	{
	}

	public void Step()
	{
	}

	private void Look(Vector3 eyes, int count)
	{
	}

	public void Settle()
	{
	}

	public void ShowAll()
	{
	}
}
public class GillaAtmosphere : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass43_0
	{
		public TornArm arm;

		public BoxCollider box;
	}

	public GillaBackpack.Air indoors;

	public GillaBackpack.Air[] zones;

	public float ease;

	private const float DarkDensity = default(float);

	public GillaBackpack.Air At(Vector3 p)
	{
		return default;
	}

	public void ApplyAt(Vector3 p)
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private static void Apply(GillaBackpack.Air a, float k)
	{
	}
}
public class GillaBackpack : NetworkBehaviour, !0, !!0
{
	[Serializable]
	public struct Air
	{
		public string name;

		public Bounds box;

		public Color fog;

		public float density;

		public Color sky;

		public Color equator;

		public Color ground;
	}

	public GillaItem item;

	public Transform mouth;

	public float depth;

	public float mouthRadius;

	public float overMouth;

	public int holds;

	public GameObject[] shown;

	public float[] slotRoom;

	public float[] slotFit;

	public Vector3 onBack;

	public Vector3 onBackTurn;

	public float shoulderReach;

	public float shoulderDown;

	public float shoulderAhead;

	public int crystalBolts;

	public AudioClip[] wearSounds;

	public AudioClip[] putInSounds;

	public AudioClip[] pourSounds;

	public const int Most = default(int);

	private PlayerRef _Wearer;

	private byte _Held;

	private byte[] _Inside;

	private static readonly (string, string, int)[] Things;

	private static readonly List<GillaBackpack> all;

	private static readonly Dictionary<GillaItem, float> poured;

	private static readonly Dictionary<string, GameObject> prefabs;

	private static readonly Dictionary<int, (Mesh, Material[], float)> looks;

	private const float PourEvery = default(float);

	private const float PourBelow = default(float);

	private const float OpenAbove = default(float);

	private const float LetGoReach = default(float);

	private const float PouredFor = default(float);

	private const float ShownBigger = default(float);

	private bool worn;

	private readonly List<byte> inside;

	private int sellsFor;

	private int[] slotShows;

	private Vector3[] slotHome;

	private Mesh crystalMesh;

	private Material[] crystalMaterials;

	private Vector3 crystalScale;

	private float nextPour;

	private readonly bool[] hinted;

	private readonly HashSet<GillaItem> handedIn;

	private const float PutInBudget = default(float);

	private const float HandInReach = default(float);

	private PlayerRef Wearer
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private byte Held
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkArray<byte> Inside => default;

	public static int ThingCount => 0;

	private bool Live => false;

	private bool Yours => false;

	public static IReadOnlyList<GillaBackpack> All => null;

	public static bool WornByYou => false;

	public bool OnABack => false;

	public int Count => 0;

	private bool Open => false;

	private static (string, string, int)[] MakeThings()
	{
		return null;
	}

	public static string ThingPrefab(int thing)
	{
		return null;
	}

	public static int ThingOf(GillaItem thing)
	{
		return 0;
	}

	public static bool Takes(GillaItem thing)
	{
		return false;
	}

	public static bool WornBy(PlayerRef player)
	{
		return false;
	}

	public int ThingAt(int i)
	{
		return 0;
	}

	public string LabelAt(int i)
	{
		return null;
	}

	private static void Hook()
	{
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void Spawned()
	{
	}

	public void StateAuthorityChanged()
	{
	}

	private void FromNetwork()
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	private static bool LetGo(GillaItem thing, Vector3 hand, Vector3 velocity)
	{
		return false;
	}

	private static GillaItem Reaching(int hand, Vector3 at)
	{
		return null;
	}

	public bool OverYourShoulder(Vector3 hand)
	{
		return false;
	}

	public static bool IsCrystal(GillaItem thing)
	{
		return false;
	}

	public static Vector3? BackPoint(float down = default(float), float behind = default(float))
	{
		return null;
	}

	private static float Size()
	{
		return 0f;
	}

	private static float Sq(float x)
	{
		return 0f;
	}

	public void Wear()
	{
	}

	private void TakenOff()
	{
	}

	private void Solid(bool on)
	{
	}

	private void Ride()
	{
	}

	private bool YourBack(out Vector3 at, out Quaternion turn, out float scale)
	{
		at = default;
		turn = default;
		scale = default;
		return false;
	}

	private void Glue()
	{
	}

	private void LateUpdate()
	{
	}

	private int ContentsBolts()
	{
		return 0;
	}

	private void Hint()
	{
	}

	private bool Over(Vector3 p, float more)
	{
		return false;
	}

	private void TakeThings()
	{
	}

	private bool InMouth(Vector3 p, float reach)
	{
		return false;
	}

	private static Vector3 Middle(GillaItem thing, out float reach)
	{
		reach = default;
		return default;
	}

	private void PutIn(GillaItem thing)
	{
	}

	public void RPC_PutIn(byte thing, RpcInfo info = default(RpcInfo))
	{
	}

	private bool HandedIn(PlayerRef from, int thing)
	{
		return false;
	}

	private void Added(int thing)
	{
	}

	private void Pour()
	{
	}

	private static GillaItem Spawn(int thing, Vector3 at, Vector3 going)
	{
		return null;
	}

	private static GameObject PrefabOf(string name)
	{
		return null;
	}

	private void Show()
	{
	}

	private void Look(GameObject slot, int thing, int i)
	{
	}

	private static bool LookOf(int thing, out Mesh mesh, out Material[] materials, out float size)
	{
		mesh = null;
		materials = null;
		size = default;
		return false;
	}

	private static void Buzz(XRNode node, float strength, float seconds)
	{
	}

	public void FillForTest(string[] labels)
	{
	}

	public void FillForTest(int n)
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_PutIn@Invoker3846818451([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaBackroomsSwitch : MonoBehaviour
{
	public GameObject[] parts;

	public Bounds below;

	public Bounds[] notBelow;

	public Bounds room;

	public Bounds store;

	public GillaDoor door;

	public int perFrame;

	public float offAfter;

	private static GillaBackroomsSwitch <Instance>k__BackingField;

	public static bool Held;

	public static bool ForMonster;

	private int on;

	private float wantedAt;

	public static GillaBackroomsSwitch Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public bool AllOn => false;

	public bool AllOff => false;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	public static bool SameSide(Vector3 a, Vector3 b)
	{
		return false;
	}

	public static bool OnYourSide(Vector3 at)
	{
		return false;
	}

	public bool Wanted(Vector3 at)
	{
		return false;
	}

	private bool Elsewhere(Vector3 at)
	{
		return false;
	}

	public static void Prepare(Vector3 at)
	{
	}

	private void LateUpdate()
	{
	}

	private void All(bool state)
	{
	}

	private static Vector3 Eyes()
	{
		return default;
	}
}
public class GillaBearTrap : NetworkBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly GillaBearTrap.<>c <>9;

		public static Predicate<GillaItem> <>9__103_0;

		internal bool <HandedIn>b__103_0(GillaItem c)
		{
			return false;
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly GillaBearTrap.<>c <>9;

		public static Func<GillaBearTrap, bool> <>9__69_0;

		internal bool <Spawned>b__69_0(GillaBearTrap t)
		{
			return false;
		}
	}

	public GillaItem item;

	public Transform jawL;

	public Transform jawR;

	public Transform springL;

	public Transform springR;

	public Transform pan;

	public Transform dog;

	public Vector3 jawAxisL;

	public Vector3 jawAxisR;

	public float jawAngleL;

	public float jawAngleR;

	public Vector3 springAxisL;

	public Vector3 springAxisR;

	public float springAngleL;

	public float springAngleR;

	public float panDip;

	public Vector3 dogAxis;

	public float dogThrown;

	public float dogRests;

	public float jawReach;

	public float panReach;

	public float holds;

	public float setAfter;

	public float lasts;

	public AudioClip[] setSounds;

	public AudioClip[] snapSounds;

	public AudioClip[] biteSounds;

	public AudioClip[] rattleSounds;

	private const byte Lying = default(byte);

	private const byte IsSet = default(byte);

	private const byte IsSprung = default(byte);

	private const float ShutIn = default(float);

	private const float EyesUpTo = default(float);

	private byte _State;

	private byte stateHere;

	private byte shown;

	private bool sprung;

	private bool youAreOn;

	private bool handWasOn;

	private float stillFor;

	private float shutT;

	private float sprungAtHere;

	private float heldTill;

	private float nextRattle;

	private Vector3 restAt;

	private float restFor;

	private const float SettleReach = default(float);

	private const int MostEach = default(int);

	private const float SprungFrom = default(float);

	private Quaternion openL;

	private Quaternion openR;

	private Quaternion openSL;

	private Quaternion openSR;

	private Quaternion openDog;

	private Vector3 panAt;

	private Vector3 holdsAt;

	public static readonly List<GillaBearTrap> All;

	private byte State
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private bool Live => false;

	private byte Now => 0;

	public bool Spent => false;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Awake()
	{
	}

	public override void Spawned()
	{
	}

	private void Update()
	{
	}

	private void Sets()
	{
	}

	private void Shows()
	{
	}

	private void Settles()
	{
	}

	private bool YouAreOn(Vector3 mouth)
	{
		return false;
	}

	private void Looks()
	{
	}

	private static bool Over(Vector3 p, Vector3 mouth, float reach, float upTo)
	{
		return false;
	}

	private bool HandOn(Vector3 mouth)
	{
		return false;
	}

	public void RPC_Sprung(Vector3 at, NetworkBool flesh, RpcInfo info = default(RpcInfo))
	{
	}

	private void Sprung(Vector3 at, bool flesh)
	{
	}

	private void Rattles()
	{
	}

	private void Shuts()
	{
	}

	private void Pose(float k)
	{
	}

	private void PoseDog(float t)
	{
	}

	private void Goes()
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Sprung@Invoker3122533263([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaBlast : MonoBehaviour
{
	public float killRadius;

	public float hurtRadius;

	public float throwRadius;

	public Vector2 throwSpeed;

	public float thingSpeed;

	public float monsterDamage;

	public float monsterRadius;

	public float monsterShove;

	public float feltRadius;

	public MeshRenderer voxels;

	public float voxelSeconds;

	public Light flash;

	public AnimationCurve flashCurve;

	public float flashDelay;

	public float flashSeconds;

	public float flashRange;

	public AudioSource boom;

	public AudioClip[] booms;

	public float lasts;

	public const int Solid = default(int);

	private const int Thrown = default(int);

	private float t;

	private float flashMax;

	private MaterialPropertyBlock block;

	private static readonly int AgeId;

	private static readonly int TurnId;

	private static readonly ProfilerMarker BlastMark;

	private const int ShownAtOnce = default(int);

	private const float ShownOver = default(float);

	private static int shownLately;

	private static float shownFrom;

	private const int HeadCrushWounds = default(int);

	private const int TrapWounds = default(int);

	public static void Go(GillaBlast prefab, Vector3 at, Vector3 seen)
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void HitYou(Vector3 at)
	{
	}

	public static void CrushYou(Vector3 from, Vector3 velocity)
	{
	}

	public static void CrushDummy(GillaDummy d, Vector3 from, Vector3 velocity)
	{
	}

	public static void HeadCrushYou(Vector3 head, Vector3 from)
	{
	}

	public static void HeadCrushDummy(GillaDummy d, Vector3 head, Vector3 from)
	{
	}

	public static void TrapYou(Vector3 from)
	{
	}

	public static void TrapDummy(GillaDummy d, Vector3 from)
	{
	}

	private static void Wound(Vector3 middle, Vector3 at, int many, bool dies)
	{
	}

	private static void PlaceWounds(GillaWounds wounds, Vector3 middle, Vector3 at, int many, float size, Action<GoreSection, Vector3> put)
	{
	}

	private void HitDummies(Vector3 at)
	{
	}

	private void HitMonsters(Vector3 at)
	{
	}

	private void HitThings(Vector3 at)
	{
	}

	private void Rumble(Vector3 at)
	{
	}
}
public static class GillaBoardLook
{
	public static readonly Color32[] White;

	public static readonly Color32[] Soft;

	public static readonly Color32[] Dim;

	public static readonly Color32 Band;

	public static readonly Color32 OtherBand;

	public static readonly Color32 PickedBand;

	public static readonly Color32 Dots;

	public static readonly Color32 Edge;

	public static readonly Color32 Solid;

	public static readonly Color32[] Gold;

	public static readonly Color32[] Red;

	private static readonly Color32 CoinLight;

	private static readonly Color32 CoinBody;

	private static readonly Color32 CoinDark;

	private static readonly Color32 CoinMark;

	public static readonly Color32 GoldTag;

	public static readonly Color32 GoldTagPicked;

	private static Color32[] back;

	private static int backW;

	private static Color32 G(byte v)
	{
		return default;
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	public static void Coin(Color32[] px, int w, int h, int x, int y, int scale = default(int))
	{
	}

	public static void Clear(Color32[] px, int w, int h)
	{
	}

	public static void Frame(Color32[] px, int w, int h, int inset = default(int))
	{
	}

	public static void Rule(Color32[] px, int w, int h, int x0, int x1, int y)
	{
	}

	public static void Box(Color32[] px, int w, int h, int x, int y, int bw, int bh, Color32 colour)
	{
	}
}
public class GillaBoltShop : MonoBehaviour
{
	private sealed class <>c__DisplayClass79_0
	{
		public Vector3 mouth;

		internal void <Sprung>b__0()
		{
		}
	}

	public class Item
	{
		public string name;

		public string label;

		public string line1;

		public string line2;

		public int price;

		public float tileSize;
	}

	private class Tile
	{
		public GameObject root;

		public GameObject model;

		public float pop;

		public float k;

		public float kV;

		public Vector2 lean;

		public Vector2 leanV;
	}

	public static readonly Item[] Catalog;

	public const float SellsBack = default(float);

	public Renderer screen;

	public Transform tray;

	public Transform[] fingertips;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip buySound;

	public AudioClip denySound;

	public AudioClip clickSound;

	public AudioClip hoverSound;

	public AudioClip fillSound;

	public float wakeRange;

	public float buyEvery;

	public PressKey buyKey;

	public Renderer buyCap;

	public PressKey nextKey;

	public Renderer nextCap;

	public AudioClip nextSound;

	private const int W = default(int);

	private const int H = default(int);

	private const int GridX = default(int);

	private const int GridY = default(int);

	private const int TileW = default(int);

	private const int TileH = default(int);

	private const int TileGap = default(int);

	private const int Cols = default(int);

	private const int Rows = default(int);

	private static readonly RectInt InfoRect;

	private static readonly RectInt WalletRect;

	private static readonly RectInt ButtonRect;

	private static readonly int BaseMap;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Line;

	private static readonly Color32 Dim;

	private static readonly Color32 Dark;

	private static readonly Color32 Bright;

	private static readonly Color32 Warn;

	private static readonly Color32 Grey;

	private static readonly Color32[] Plain;

	private static readonly Color32[] Picked;

	private static readonly Color32[] DimText;

	private static readonly Color32[] Warning;

	private static readonly Color32[] DarkText;

	private static readonly Color32[] BoltText;

	private static readonly Color32 BoltTag;

	private static readonly Color32 BoltTagPicked;

	private const float PopSeconds = default(float);

	private const float PopStagger = default(float);

	private const float GlideRate = default(float);

	private const float ModelSize = default(float);

	private const float ModelOut = default(float);

	private const float ModelDown = default(float);

	private const float ModelTilt = default(float);

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private Transform tileRoot;

	private readonly List<Tile> tiles;

	private int selected;

	private float awake;

	private float holdFill;

	private float nextBuy;

	private float pressFlash;

	private float bannerUntil;

	private bool wanted;

	private bool mouseDown;

	private bool dirty;

	private string banner;

	private string hovered;

	private string pressedThing;

	private bool bannerBad;

	private Vector3 overAt;

	private readonly bool[] down;

	private readonly string[] downOn;

	private int shownBolts;

	public int Selected => 0;

	public string Banner => null;

	public bool IsOn => false;

	private Vector2 Size => default;

	public Vector3 ButtonAt => default;

	public static int SellBack(string name)
	{
		return 0;
	}

	public static bool Sells(string label)
	{
		return false;
	}

	public static GameObject PrefabOf(string name)
	{
		return null;
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnCoins()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Wake(float dt)
	{
	}

	private void Touch(float dt)
	{
	}

	private string Hit(Vector2Int at)
	{
		return null;
	}

	private void Press(string thing, int finger)
	{
	}

	public void Pick(int i)
	{
	}

	private void Hold(float dt, int finger)
	{
	}

	public bool Buy()
	{
		return false;
	}

	private void Say(string s, bool bad)
	{
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private bool Spawn(Item item, out string why)
	{
		why = null;
		return false;
	}

	private static int PaysBack(Item item)
	{
		return 0;
	}

	private Tile MakeTile(int i)
	{
		return null;
	}

	private static GameObject Looks(GameObject prefab)
	{
		return null;
	}

	private static Vector3 Scale(Transform t, Transform top)
	{
		return default;
	}

	private void ShowTiles(float dt)
	{
	}

	private Vector3 ModelAt(int i)
	{
		return default;
	}

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt)
	{
	}

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt)
	{
	}

	private static float Elastic(float k)
	{
		return 0f;
	}

	private void Draw()
	{
	}

	private void DrawUi()
	{
	}

	private void DrawTile(int i)
	{
	}

	private void TileOutline(RectInt r, float k, bool sel, bool hover)
	{
	}

	private string[] Wrap(string s, int width)
	{
		return null;
	}

	private string Fit(string s, int width, int scale)
	{
		return null;
	}

	private void BoltIcon(int x, int y, int scale, bool onTag = default(bool))
	{
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void FillRect(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}

	private static RectInt TileRect(int i)
	{
		return default;
	}

	private static bool Inside(RectInt r, Vector2Int p)
	{
		return false;
	}

	private Vector2Int ToPixel(Vector3 local)
	{
		return default;
	}

	private Vector3 ToLocal(Vector2 p)
	{
		return default;
	}

	public Vector3 TileAt(int i)
	{
		return default;
	}

	public GameObject ModelOf(int i)
	{
		return null;
	}
}
public class GillaBotReport : MonoBehaviour
{
	private sealed class <>c__DisplayClass4_0
	{
		public string label;

		internal bool <Sells>b__0(GillaBoltShop.Item i)
		{
			return false;
		}
	}

	private class Waiting
	{
		public string kind;

		public string what;

		public string how;

		public string caller;

		public string by;

		public int count;

		public int tries;

		public float notBefore;
	}

	[Serializable]
	private class Answer
	{
		public bool ok;

		public string refused;

		public long wait;
	}

	public const string Monster = null;

	public const string Anonymous = null;

	public const string GameCode = null;

	public const string LobbyCode = null;

	public const string LoadScene = null;

	private const int MostCodes = default(int);

	public const float Gap = default(float);

	private const int MostWaiting = default(int);

	private const int MostTries = default(int);

	private const float RetryAfter = default(float);

	private const float KeepEvery = default(float);

	private static readonly List<Waiting> waiting;

	private static readonly Dictionary<string, float> sentAt;

	private static GillaBotReport pump;

	private static bool sending;

	private static bool toldNoScript;

	private float nextKeep;

	private static string <LastSent>k__BackingField;

	private static int <Sent>k__BackingField;

	private static int <Dropped>k__BackingField;

	private static string <LastAnswer>k__BackingField;

	public static string LastSent
	{
		get
		{
			return <LastSent>k__BackingField;
		}
		private set
		{
			<LastSent>k__BackingField = value;
		}
	}

	public static int Sent
	{
		get
		{
			return <Sent>k__BackingField;
		}
		private set
		{
			<Sent>k__BackingField = value;
		}
	}

	public static int Dropped
	{
		get
		{
			return <Dropped>k__BackingField;
		}
		private set
		{
			<Dropped>k__BackingField = value;
		}
	}

	public static int WaitingCount => 0;

	public static string LastAnswer
	{
		get
		{
			return <LastAnswer>k__BackingField;
		}
		private set
		{
			<LastAnswer>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	public static void LobbyCodeTyped(string code)
	{
	}

	public static void Tell(string kind, string what, string how = null, string caller = null, string by = null)
	{
	}

	private void Update()
	{
	}

	private void Send(Waiting w)
	{
	}

	private static void Handed(Dictionary<string, object> args)
	{
	}

	private void Answered(Waiting w, string json)
	{
	}

	private void Failed(Waiting w, string why)
	{
	}

	private static void Requeue(Waiting w)
	{
	}

	private static Dictionary<string, object> ArgsOf(Waiting w)
	{
		return null;
	}

	public static string Clean(string s, int most)
	{
		return null;
	}
}
public static class GillaCaveFuses
{
	private sealed class <>c__DisplayClass41_0
	{
		public GillaBotReport <>4__this;

		public GillaBotReport.Waiting w;

		internal void <Send>b__0(string json)
		{
		}

		internal void <Send>b__1(string why)
		{
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<GetUserDataResult> <>9__25_0;

		public static Action<PlayFabError> <>9__25_1;

		public static Action<PlayFabError> <>9__26_1;

		internal void <Read>b__25_0(GetUserDataResult result)
		{
		}

		internal void <Read>b__25_1(PlayFabError error)
		{
		}

		internal void <Save>b__26_1(PlayFabError error)
		{
		}
	}

	public const int Count = default(int);

	private const string Key = null;

	private const string UnsavedKey = null;

	private const string DataKey = null;

	private const float SaveRetry = default(float);

	private static int bits;

	private static bool reading;

	private static bool read;

	private static bool testing;

	private static float nextTry;

	private static Action m_Changed;

	private const int All = default(int);

	public static int Bits => 0;

	public static bool AllIn => false;

	public static int Done => 0;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	private static void Fresh()
	{
	}

	public static bool In(int socket)
	{
		return false;
	}

	public static void Put(int socket)
	{
	}

	public static void Tick()
	{
	}

	private static void Set(int to, bool unsaved)
	{
	}

	private static void Read()
	{
	}

	private static void Save()
	{
	}
}
public class GillaCaveSwitch : MonoBehaviour
{
	public GameObject[] parts;

	public Bounds below;

	public Bounds[] belowToo;

	public Bounds room;

	public Bounds front;

	public GillaDoor door;

	public int perFrame;

	public float offAfter;

	public NetworkObject oreField;

	private static GillaCaveSwitch <Instance>k__BackingField;

	public static bool Held;

	private int on;

	private float wantedAt;

	public static GillaCaveSwitch Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public bool AllOn => false;

	public bool AllOff => false;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	public bool Wanted(Vector3 at)
	{
		return false;
	}

	public static void Prepare(Vector3 at)
	{
	}

	private void LateUpdate()
	{
	}

	private void All(bool state)
	{
	}

	private static Vector3 Eyes()
	{
		return default;
	}
}
public class GillaCloud : MonoBehaviour
{
	private sealed class <>c__DisplayClass26_0
	{
		public int sending;

		internal void <Save>b__0(UpdateUserDataResult _)
		{
		}
	}

	[Serializable]
	public class Reply
	{
		public string ticket;

		public string player;

		public string refused;

		public string banReason;

		public long banUntil;

		public bool banForever;

		public int coins;

		public int bolts;

		public int xp;

		public int day;

		public int dailyGiven;

		public long nextDaily;

		public string[] owned;

		public int[] claimed;
	}

	[Serializable]
	private class SignInBody
	{
		public string metaId;

		public string nonce;

		public string failed;

		public int build;
	}

	[Serializable]
	private class ModReply
	{
		public string refused;

		public string did;

		public string name;

		public long until;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<ShiftAuth.Outcome> <>9__54_0;

		public static Action<string> <>9__55_1;

		public static Action<UpdateUserTitleDisplayNameResult> <>9__98_0;

		public static Action<PlayFabError> <>9__98_1;

		public static Action<PlayFabError> <>9__109_1;

		internal void <BeginShiftAuth>b__54_0(ShiftAuth.Outcome outcome)
		{
		}

		internal void <BindPhoton>b__55_1(string why)
		{
		}

		internal void <Arrive>b__98_0(UpdateUserTitleDisplayNameResult _)
		{
		}

		internal void <Arrive>b__98_1(PlayFabError error)
		{
		}

		internal void <LoadProfile>b__109_1(PlayFabError error)
		{
		}
	}

	private sealed class <>c__DisplayClass107_0
	{
		public GillaCloud <>4__this;

		public int count;

		public string function;

		internal void <SendNext>b__0(Reply reply)
		{
		}

		internal void <SendNext>b__1(string why)
		{
		}
	}

	private sealed class <>c__DisplayClass111_0
	{
		public Action<string> failed;

		public string function;

		public Action<string> done;

		internal void <Run>b__0(ExecuteCloudScriptResult result)
		{
		}

		internal void <Run>b__1(PlayFabError error)
		{
		}
	}

	private sealed class <>c__DisplayClass112_0
	{
		public Action<bool, string> done;

		internal void <ModAct>b__0(string json)
		{
		}

		internal void <ModAct>b__1(string why)
		{
		}
	}

	private sealed class <>c__DisplayClass115_0
	{
		public string function;

		public Action<Reply> done;

		public Action<string> failed;

		public GillaCloud <>4__this;

		internal void <Call>b__0(ExecuteCloudScriptResult result)
		{
		}

		internal void <Call>b__1(PlayFabError error)
		{
		}
	}

	private sealed class <>c__DisplayClass55_0
	{
		public string uid;

		internal void <BindPhoton>b__0(string json)
		{
		}
	}

	private sealed class <>c__DisplayClass85_0
	{
		public GillaCloud <>4__this;

		public int route;

		public int tried;

		public Action<Reply> <>9__1;

		public Action<string> <>9__2;

		internal void <TryRoute>b__0(string nonce)
		{
		}

		internal void <TryRoute>b__1(Reply reply)
		{
		}

		internal void <TryRoute>b__2(string why)
		{
		}
	}

	private sealed class <AskSignIn>d__89 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public string metaId;

		public string nonce;

		public string url;

		public Action<Reply> got;

		public Action<string> failed;

		private UnityWebRequest <request>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <AskSignIn>d__89(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <FreshTicketForShiftAuth>d__102 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public bool turnedDown;

		private float <until>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <FreshTicketForShiftAuth>d__102(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public const string TitleId = null;

	private static readonly string[] SignInUrls;

	private const string SignInRouteKey = null;

	private const int SignInTimeout = default(int);

	private const string QueueKey = null;

	private const string ProfileKey = null;

	private const float SendEvery = default(float);

	private const float SendRetry = default(float);

	private const float ProfileEvery = default(float);

	private const float SignInFirstRetry = default(float);

	private const float SignInMostRetry = default(float);

	private const float SignInGiveUpAfter = default(float);

	private static GillaCloud instance;

	private static bool <SignedIn>k__BackingField;

	private static bool <Banned>k__BackingField;

	private static long <BanUntil>k__BackingField;

	private static bool <BanForever>k__BackingField;

	private static string <BanWhy>k__BackingField;

	private static string <Problem>k__BackingField;

	private string metaId;

	private Action<Action<string>> askProof;

	private readonly List<string> queue;

	private int sendingCount;

	private bool signingIn;

	private bool attempting;

	private bool profileUnsaved;

	private bool applying;

	private float nextSend;

	private float nextProfile;

	private float nextState;

	private const float StateEvery = default(float);

	private static string photonBound;

	private static string photonBinding;

	private bool shiftAuthAfterTerms;

	private float nextTermsLook;

	private static int <ReportsSent>k__BackingField;

	private static string reachKind;

	private static int reachFails;

	private bool rejoin;

	private static DateTime ticketAt;

	private const double TicketHours = default(double);

	private bool stateAsking;

	public static bool SignedIn
	{
		get
		{
			return <SignedIn>k__BackingField;
		}
		private set
		{
			<SignedIn>k__BackingField = value;
		}
	}

	public static bool Banned
	{
		get
		{
			return <Banned>k__BackingField;
		}
		private set
		{
			<Banned>k__BackingField = value;
		}
	}

	public static long BanUntil
	{
		get
		{
			return <BanUntil>k__BackingField;
		}
		private set
		{
			<BanUntil>k__BackingField = value;
		}
	}

	public static bool BanForever
	{
		get
		{
			return <BanForever>k__BackingField;
		}
		private set
		{
			<BanForever>k__BackingField = value;
		}
	}

	public static string BanWhy
	{
		get
		{
			return <BanWhy>k__BackingField;
		}
		private set
		{
			<BanWhy>k__BackingField = value;
		}
	}

	public static string Problem
	{
		get
		{
			return <Problem>k__BackingField;
		}
		private set
		{
			<Problem>k__BackingField = value;
		}
	}

	public static bool TermsHoldShiftAuth => false;

	public static int ReportsSent
	{
		get
		{
			return <ReportsSent>k__BackingField;
		}
		private set
		{
			<ReportsSent>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	private static void Make()
	{
	}

	public static void MetaUser(string id, Action<Action<string>> proof)
	{
	}

	private void BeginShiftAuth()
	{
	}

	public static void BindPhoton(string uid)
	{
	}

	public static void RetryShiftAuth()
	{
	}

	public static void Earned(int bolts)
	{
	}

	public static void SpentBolts(string item)
	{
	}

	public static void BoughtXp(int xp)
	{
	}

	public static void RedeemPurchases(string sku)
	{
	}

	public static void OwnerGave(int coins, int bolts, int xp)
	{
	}

	public static void BoughtBundle(string name)
	{
	}

	public static void Bought(List<string> names)
	{
	}

	public static void Reported(string player, string comment)
	{
	}

	public static void QuestClaimed(int day, int quest)
	{
	}

	public static void PlayedRound()
	{
	}

	public static void ProfileChanged()
	{
	}

	private static void Enqueue(string op)
	{
	}

	private void SaveQueue()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void BeginSignIn()
	{
	}

	private IEnumerator SignIn()
	{
		return null;
	}

	private void Attempt()
	{
	}

	private void TryRoute(int route, int tried)
	{
	}

	private static IEnumerator AskSignIn(string url, string metaId, string nonce, Action<Reply> got, Action<string> failed)
	{
		return null;
	}

	public static string ReachKind(string error)
	{
		return null;
	}

	private static bool ClockBehind()
	{
		return false;
	}

	private void Failed(string why)
	{
	}

	public static void Ban(long until, bool forever, string why)
	{
	}

	public static void Unban()
	{
	}

	private static void LeaveRoom()
	{
	}

	private void BeBanned()
	{
	}

	private void Arrive(string player)
	{
	}

	public static bool TicketStale(DateTime began, DateTime now, bool turnedDown)
	{
		return false;
	}

	private static IEnumerator FreshTicketForShiftAuth(bool turnedDown)
	{
		return null;
	}

	private void SessionLost()
	{
	}

	private void AskForState()
	{
	}

	private void SendReport(string op)
	{
	}

	private void SendNext()
	{
	}

	private void Adopt(Reply reply)
	{
	}

	private void LoadProfile()
	{
	}

	private void SaveProfile()
	{
	}

	public static void Run(string function, Dictionary<string, object> args, Action<string> done, Action<string> failed)
	{
	}

	public static void ModAct(string player, string action, int minutes, string reason, string room, Action<bool, string> done)
	{
	}

	private static string ModRefusal(string why)
	{
		return null;
	}

	private void Call(string function, Dictionary<string, object> args, Action<Reply> done, Action<string> failed)
	{
	}

	private void <AskForState>b__104_0(Reply reply)
	{
	}

	private void <AskForState>b__104_1(string why)
	{
	}

	private void <SendReport>b__106_0(ReportPlayerClientResult result)
	{
	}

	private void <SendReport>b__106_1(PlayFabError error)
	{
	}

	private void <LoadProfile>b__109_0(GetUserDataResult result)
	{
	}

	private void <SaveProfile>b__110_0(UpdateUserDataResult _)
	{
	}

	private void <SaveProfile>b__110_1(PlayFabError error)
	{
	}
}
public class GillaComputer : MonoBehaviour
{
	public Renderer screen;

	public ApeColor[] targets;

	public PressKey[] keys;

	public TextAsset titleFont;

	public TextAsset textFont;

	public const int CodePage = default(int);

	public const int ColorPage = default(int);

	public const int SettingsPage = default(int);

	public const int TurnRow = default(int);

	public const int AmountRow = default(int);

	public const int PunchRow = default(int);

	public const int VoiceRow = default(int);

	private const int SettingRows = default(int);

	private static readonly string[] PageNames;

	private const int W = default(int);

	private const int H = default(int);

	private const int MaxCode = default(int);

	private const string SaveKey = null;

	private static readonly int BaseMap;

	private static int page;

	private static readonly int[] rgb;

	private static int channel;

	private static int setting;

	private static string typed;

	private static bool loaded;

	private static Action m_Changed;

	private string shown;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private float nextRefresh;

	private ScreenFont title;

	private ScreenFont text;

	private static readonly Color32[] Silver;

	private static readonly Color32[] Heading;

	private static readonly Color32[] Milk;

	private static readonly Color32[] Orange;

	private static readonly Color32[] Lime;

	private static readonly Color32[] Grey;

	private static readonly Color32[] Dim;

	private static readonly Color32 Shadow;

	private static readonly Color32 Divider;

	private static readonly Color32 Cursor;

	private static readonly Color32 Bar;

	private static readonly Color32[][] Channels;

	public static readonly Bounds Corner;

	private static float nextCornerLook;

	private static int disguise;

	private bool InCorner => false;

	private static bool InRoom => false;

	public static int SavedCode => 0;

	public int Code => 0;

	public int Channel => 0;

	public int Setting => 0;

	public int Page => 0;

	public string Typed => null;

	public static int CodeNow => 0;

	private static string Build => null;

	private static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private static Color32 G(byte v)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnChanged()
	{
	}

	private static void Forget()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void LookAtCorner()
	{
	}

	private void OnKey(PressKey key)
	{
	}

	private static void CodeKey(string id, bool cornered)
	{
	}

	private static void ColourKey(string id, bool digit)
	{
	}

	private static void SettingsKey(string id, bool digit)
	{
	}

	private static int NextSetting(int from)
	{
		return 0;
	}

	public static void Adopt(int code)
	{
	}

	public void Refresh()
	{
	}

	private void Paint()
	{
	}

	public static void Disguise(int code)
	{
	}

	private static void ForgetDisguise()
	{
	}

	private void Redraw(bool force)
	{
	}

	private void DrawCode(string room, string why)
	{
	}

	private string Fit(string line, int most)
	{
		return null;
	}

	private void DrawColour(ShiftAuth.Style hint)
	{
	}

	private void DrawSettings(ShiftAuth.Style hint)
	{
	}

	private void Row(int row, string name, string value, bool live)
	{
	}

	private void ArrowsLine(int cx, int y, string words, ShiftAuth.Style style)
	{
	}

	private static ScreenFont Load(TextAsset baked)
	{
		return null;
	}

	private int Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
		return 0;
	}

	private void Fill(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaCorpse : MonoBehaviour
{
	private sealed class <SignIn>d__83 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaCloud <>4__this;

		private float <wait>5__2;

		private float <giveUp>5__3;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <SignIn>d__83(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private struct Hold
	{
		public GillaCorpse corpse;

		public int part;

		public Vector3 pos;

		public Quaternion rot;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass141_0
	{
		public Dismemberment from;

		public HashSet<Transform> wanted;

		public bool inside;

		public GillaCorpse <>4__this;

		public List<(GillaWoundBend, Transform, Matrix4x4)> bends;
	}

	private sealed class <>c__DisplayClass176_0
	{
		public float now;

		internal bool <PileUpRip>b__0(float t)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass177_0
	{
		public GillaCorpse c;

		public GillaCorpse plus;

		public Stopwatch clock;

		public int seed;

		public Vector3 going;

		public Vector3 plusX;

		public List<(Rigidbody, Vector3, Vector3)> kept;

		public float first;

		internal void <RipSoon>b__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass185_0
	{
		public int sign;

		public int seed;

		public GillaRip.Along along;

		public GillaCorpse <>4__this;

		public List<(GillaWoundBend, Transform, Matrix4x4)> bends;
	}

	private sealed class <>c__DisplayClass20_0
	{
		public GillaRip.Along along;

		public int id;

		public ApePart part;

		internal void <SawThrough>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass20_1
	{
		public SkinnedMeshRenderer skin;

		public <>c__DisplayClass20_0 CS$<>8__locals1;

		internal bool <SawThrough>b__0()
		{
			return false;
		}
	}

	public static bool StayPut;

	private const float MiddleWithin = default(float);

	private const int CutsAtOnce = default(int);

	private int sawnParts;

	private readonly int[] sawnAgain;

	public const int Body = default(int);

	public const int Parts = default(int);

	public const int LinkShift = default(int);

	private const int PartOnly = default(int);

	public static readonly List<GillaCorpse> All;

	public static float OutOfHunt;

	public static float AfterHunt;

	private int <Id>k__BackingField;

	private int <Owner>k__BackingField;

	private bool <Ripped>k__BackingField;

	private float <MadeAt>k__BackingField;

	private float goneAt;

	private readonly Transform[] parts;

	private readonly bool[] off;

	private readonly bool[] told;

	private readonly Vector3[] stillAt;

	private readonly Vector3[] stillEnd;

	private readonly Quaternion[] stillTurned;

	private readonly float[] stillSince;

	private const float StillFor = default(float);

	private const float StillWithin = default(float);

	private const float StillTurn = default(float);

	private readonly Transform[] wounds;

	private readonly GameObject[] stumps;

	private BoxCollider box;

	private Rigidbody[] weights;

	private Vector3 flatWay;

	private float flatTill;

	private const float FlatFor = default(float);

	private const float FlatRate = default(float);

	private const float FlatFastest = default(float);

	private readonly Dictionary<Transform, Transform> skeleton;

	private readonly Dictionary<string, Transform> bones;

	private readonly Dictionary<string, Matrix4x4> binds;

	private readonly List<Collider>[] limbs;

	private readonly Dictionary<Material, Material> copies;

	private readonly Dictionary<Texture, Texture> furs;

	private Material blood;

	private AudioClip[] tearSounds;

	private AudioClip[] dropSounds;

	private Vector4[] holes;

	private Vector4[] holeWays;

	private Vector4[] holeSides;

	private int holeCount;

	private GillaWounds hurtHere;

	private Vector3 holdSeam;

	private Vector3 outOfDoor;

	private readonly List<(Task<object>, Transform, Matrix4x4, string, Material)> coming;

	private static float <LastRipMs>k__BackingField;

	private bool ripping;

	private bool keptBack;

	private static readonly ProfilerMarker MakeMark;

	private static readonly ProfilerMarker CopyMark;

	private static readonly ProfilerMarker RipMark;

	private static readonly ProfilerMarker HalfMark;

	private static readonly ProfilerMarker InsideMark;

	private static readonly ProfilerMarker CopyBonesMark;

	private static readonly ProfilerMarker BoneMark;

	private static readonly ProfilerMarker NewMark;

	private static readonly ProfilerMarker SkinsMark;

	private static readonly ProfilerMarker WearMark;

	private static readonly ProfilerMarker PartsMark;

	private static readonly ProfilerMarker WeighMark;

	private static readonly ProfilerMarker DoorsMark;

	private static readonly ProfilerMarker NoiseMark;

	private static readonly ProfilerMarker SkeletonMark;

	private static readonly Dictionary<(int, bool), Hold> holds;

	public const float RipBias = default(float);

	private const int RipsAtOnce = default(int);

	private const float RipWindow = default(float);

	private static readonly List<float> blastRips;

	internal Bounds BoxNow => default;

	internal float TopNow => 0f;

	internal Material BloodMaterial => null;

	public GillaWounds Punchable => null;

	public GillaWounds Sawable => null;

	internal bool SliceReady => false;

	internal AudioClip[] TearSounds => null;

	public int Id
	{
		get
		{
			return <Id>k__BackingField;
		}
		private set
		{
			<Id>k__BackingField = value;
		}
	}

	public int Owner
	{
		get
		{
			return <Owner>k__BackingField;
		}
		private set
		{
			<Owner>k__BackingField = value;
		}
	}

	public bool IsHalf => false;

	public bool Ripped
	{
		get
		{
			return <Ripped>k__BackingField;
		}
		private set
		{
			<Ripped>k__BackingField = value;
		}
	}

	public float MadeAt
	{
		get
		{
			return <MadeAt>k__BackingField;
		}
		private set
		{
			<MadeAt>k__BackingField = value;
		}
	}

	public bool OnATimer => false;

	public bool BonesComing => false;

	public static float LastRipMs
	{
		get
		{
			return <LastRipMs>k__BackingField;
		}
		private set
		{
			<LastRipMs>k__BackingField = value;
		}
	}

	public Dictionary<Transform, Transform> Skeleton => null;

	public Vector3 HeadNow => default;

	public Vector3 MiddleNow => default;

	public Vector3 FrontNow => default;

	public Vector3 GoingNow => default;

	public bool Woundable => false;

	private GillaWounds Hurt => null;

	public Transform HeadBone => null;

	public bool InAHand => false;

	public static void DoorCut(int id, int seed, GillaRip.Along along, byte door)
	{
	}

	internal void Pin(bool held)
	{
	}

	internal List<Mesh> CutMeshes()
	{
		return null;
	}

	internal GillaCorpse FirstHalf(int seed, GillaRip.Along along, out List<(Rigidbody, Vector3, Vector3)> kept)
	{
		kept = null;
		return null;
	}

	internal GillaCorpse SecondHalf(GillaCorpse plus, List<(Rigidbody, Vector3, Vector3)> kept, int seed, GillaRip.Along along, Vector3 way)
	{
		return null;
	}

	public static void PunchBite(int id, GoreSection section, Vector3 point)
	{
	}

	public static void SawBite(int id, GoreSection section, int slot, GillaRip.Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed)
	{
	}

	public static void SawThrough(int id, GoreSection section, GillaRip.Along along)
	{
	}

	private static void SawPartNow(int id, ApePart part, GillaRip.Along along)
	{
	}

	public bool IsSawn(int i)
	{
		return false;
	}

	internal void Sliced(int part)
	{
	}

	public static int HalfId(int id, int sign)
	{
		return 0;
	}

	public void GoIn(float seconds)
	{
	}

	public static int Part(ApePart p)
	{
		return 0;
	}

	public static GillaCorpse Make(Dismemberment from, int id, byte torn, Vector3 velocity = default(Vector3), bool quiet = default(bool))
	{
		return null;
	}

	public static GillaCorpse Limp(Dismemberment from, int id, Vector3 velocity, Vector3 way)
	{
		return null;
	}

	public void FallsFlat(Vector3 way)
	{
	}

	private void FixedUpdate()
	{
	}

	public Vector3 HandNow(bool right)
	{
		return default;
	}

	public void Shove(Vector3 by)
	{
	}

	private void Measure(SkinnedMeshRenderer smr, ref Bounds bounds, ref bool any)
	{
	}

	private void Weigh(Bounds bounds, Vector3 velocity, Vector3 spin)
	{
	}

	private Bounds WorldBox()
	{
		return default;
	}

	private void CopySkeleton(Dismemberment from, bool inside = default(bool))
	{
	}

	private void Wear(Dismemberment from, HashSet<SkinnedMeshRenderer> skinned)
	{
	}

	private bool InWorn(Transform t)
	{
		return false;
	}

	private void TakeWorn(GillaCorpse c, int sign, GillaRip.Along along)
	{
	}

	public bool Surface(Vector3 at, float reach, out GoreSection section, out Vector3 world, out Vector3 body, out Vector3 normal, out float inside)
	{
		section = default;
		world = default;
		body = default;
		normal = default;
		inside = default;
		return false;
	}

	public Vector3 WorldOn(GoreSection section, Vector3 point)
	{
		return default;
	}

	public Vector3 OnBody(GoreSection section, Vector3 world)
	{
		return default;
	}

	public void Stab(GoreSection section, Vector3 point, float radius)
	{
	}

	public void Stain(Vector3 at, float radius)
	{
	}

	public void Scratch(Vector3 at, Vector3 to, float width)
	{
	}

	private SkinnedMeshRenderer CopyLoose(SkinnedMeshRenderer smr)
	{
		return null;
	}

	private void OwnMesh(SkinnedMeshRenderer r)
	{
	}

	private SkinnedMeshRenderer CopySkin(SkinnedMeshRenderer smr)
	{
		return null;
	}

	private void Ragdoll(Rigidbody torso, Vector3 velocity)
	{
	}

	public static CapsuleCollider Capsule(Transform bone, float length, float radius)
	{
		return null;
	}

	private static Rigidbody Limb(Transform bone, float mass, Vector3 velocity)
	{
		return null;
	}

	public static void Swing(CharacterJoint j, Rigidbody to, float twist, float swing1, float swing2)
	{
	}

	private float LimbDistance(int part, Vector3 at)
	{
		return 0f;
	}

	private Transform Cut(int part, SkinnedMeshRenderer skin)
	{
		return null;
	}

	private static bool GoesWith(Transform t)
	{
		return false;
	}

	private static GillaCorpse New(int id)
	{
		return null;
	}

	public bool RipsHere(Vector3 at, float reach)
	{
		return false;
	}

	public Vector3 PlusX()
	{
		return default;
	}

	public Vector3 WorldWay(Vector3 body)
	{
		return default;
	}

	public Vector3 WorldPoint(Vector3 body)
	{
		return default;
	}

	public static bool RipIt(PlayerRef by, int id, int seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft, bool inHands = default(bool))
	{
		return false;
	}

	private static void FreshRips()
	{
	}

	private static bool PileUpRip()
	{
		return false;
	}

	public static void RipSoon(int id, int seed)
	{
	}

	private void Apart(GillaCorpse plus, GillaCorpse minus, Vector3 plusX)
	{
	}

	private List<(Rigidbody, Vector3, Vector3)> KeepBack()
	{
		return null;
	}

	private void LetGoOn(List<(Rigidbody, Vector3, Vector3)> kept)
	{
	}

	private static void Take(PlayerRef by, bool right, GillaCorpse half, Quaternion rot)
	{
	}

	private GillaCorpse MakeHalf(int sign, int seed, Vector3 velocity)
	{
		return null;
	}

	private GillaCorpse MakeHalf(int sign, int seed, Vector3 velocity, GillaRip.Along along)
	{
		return null;
	}

	private void AddBone(object made, Transform on, Matrix4x4 bind, string name, Material material)
	{
	}

	private void CopyBones(GillaCorpse c, int sign, int seed, GillaRip.Along along)
	{
	}

	private Material[] Torn(Material[] mats)
	{
		return null;
	}

	private Material WoundedOwn(Material from)
	{
		return null;
	}

	private void AddInside(GillaRip.Half cut, SkinnedMeshRenderer skin, string on, GillaGoreAssets gore)
	{
	}

	private void ArmStump(GillaCorpse c, int part)
	{
	}

	private void Hollow(GillaCorpse plus, GillaCorpse minus)
	{
	}

	public static void Torn(Dismemberment from, int id, ApePart part, GameObject piece)
	{
	}

	public static bool HasPart(int id, ApePart part)
	{
		return false;
	}

	private static void Drop(GameObject piece)
	{
	}

	private void Keep(int i, GameObject piece)
	{
	}

	private GameObject Baked(SkinnedMeshRenderer smr, string name)
	{
		return null;
	}

	private Texture Own(Texture2D fur)
	{
		return null;
	}

	private Material[] Copies(Material[] mats)
	{
		return null;
	}

	private static IEnumerable<Vector3> Corners(Bounds b)
	{
		return null;
	}

	private static void IgnorePart(Collider with, Transform part)
	{
	}

	private void IgnoreYou(Collider col)
	{
	}

	public static void Clear(int id)
	{
	}

	public static void ClearAll()
	{
	}

	public static void ClearHunts()
	{
	}

	private static void Gone(int i)
	{
	}

	private void OnDestroy()
	{
	}

	public static GillaCorpse Find(int id)
	{
		return null;
	}

	public bool IsOff(int part)
	{
		return false;
	}

	public Transform PartTransform(int part)
	{
		return null;
	}

	public bool Has(int part)
	{
		return false;
	}

	public Transform Thing(int part)
	{
		return null;
	}

	public TornArm ArmOf(int part)
	{
		return null;
	}

	public bool ArmBones(int part, out Transform up, out Transform lo, out Transform hand)
	{
		up = null;
		lo = null;
		hand = null;
		return false;
	}

	public Transform Bone(string name)
	{
		return null;
	}

	public int LinkOn(int part, Vector3 at, out Transform on)
	{
		on = null;
		return 0;
	}

	private static float ToLine(Vector3 at, Vector3 a, Vector3 b)
	{
		return 0f;
	}

	public void LimbStill(int part, bool still)
	{
	}

	public static GillaCorpse BodyIn(int by, bool right)
	{
		return null;
	}

	public static bool Nearest(Vector3 at, float reach, out GillaCorpse corpse, out int part)
	{
		corpse = null;
		part = default;
		return false;
	}

	public int NearestOn(Vector3 at, float reach)
	{
		return 0;
	}

	private static float Distance(Collider col, Vector3 at)
	{
		return 0f;
	}

	internal float HowFar(int part, Vector3 at)
	{
		return 0f;
	}

	private static float Distance(Transform t, Vector3 at)
	{
		return 0f;
	}

	public static void HoldIt(PlayerRef by, bool right, int id, int part, Vector3 pos, Quaternion rot)
	{
	}

	public static void LetGo(PlayerRef by, bool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin)
	{
	}

	public bool NewlyAtRest(int i, out Vector3 at, out Quaternion rot)
	{
		at = default;
		rot = default;
		return false;
	}

	public void Loosen()
	{
	}

	public static void Place(int id, int part, Vector3 at, Quaternion rot)
	{
	}

	public static void TearOff(PlayerRef by, bool right, int id, int part, Quaternion rot)
	{
	}

	private void Detach(int part)
	{
	}

	public static Transform Hand(int by, bool right)
	{
		return null;
	}

	private void LateUpdate()
	{
	}

	private void <CopySkeleton>g__Want|141_0(Transform t, ref <>c__DisplayClass141_0 P_1)
	{
	}

	private void <CopySkeleton>g__Copy|141_1(Transform src, Transform dst, ref <>c__DisplayClass141_0 P_2)
	{
	}

	private void <CopyBones>g__Copy|185_0(Transform src, Transform dst, ref <>c__DisplayClass185_0 P_2)
	{
	}
}
public class GillaDoorCut : MonoBehaviour
{
	private const float MostLean = default(float);

	private const float GiveUp = default(float);

	private const float GiveUpForGood = default(float);

	private const float BleedEvery = default(float);

	private const float Clear = default(float);

	private const float MostPush = default(float);

	private const float NoDoorSpeed = default(float);

	private GillaCorpse body;

	private GillaCorpse plus;

	private GillaCorpse minus;

	private GillaDoor door;

	private bool sawn;

	private GillaRip.Along along;

	private int seed;

	private int stage;

	private List<Mesh> meshes;

	private List<(Rigidbody, Vector3, Vector3)> kept;

	private float since;

	private float nextBleed;

	private float top;

	private float hips;

	private float bottom;

	private bool bleedPlus;

	private Vector3 way;

	private Vector3 pivot;

	private Vector3 axis;

	private readonly Vector3[] baseAt;

	private readonly Quaternion[] baseTurn;

	private readonly float[] push;

	private static int <Cutting>k__BackingField;

	public static float LastReadyAfter;

	public static float LastFirstHalfMs;

	public static float LastSecondHalfMs;

	public static string LastMeshes;

	private float beganAt;

	private CancellationTokenSource dropping;

	private static int halfFrame;

	private static int halvesOpen;

	private const float Catch = default(float);

	private float madeAt;

	private const int SawnDrops = default(int);

	public static int Cutting
	{
		get
		{
			return <Cutting>k__BackingField;
		}
		private set
		{
			<Cutting>k__BackingField = value;
		}
	}

	public static bool MayGoMiddle => false;

	private Vector3 Through => default;

	private static void FreshCounts()
	{
	}

	public void Begin(GillaCorpse c, int seed, GillaRip.Along along, GillaDoor door, bool sawn = default(bool))
	{
	}

	private void Frame(GillaCorpse c)
	{
	}

	private void Counted()
	{
	}

	private void GoMiddle()
	{
	}

	private float Edge()
	{
		return 0f;
	}

	private bool Ready()
	{
		return false;
	}

	private static void FreshTurns()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void Bleed(float edge)
	{
	}

	private void SawnBleed()
	{
	}

	private void Hold(GillaCorpse half, int i)
	{
	}

	private void Place(GillaCorpse half, int i, float k, float side)
	{
	}

	private void LetGo()
	{
	}

	private void Own()
	{
	}
}
public class GillaOwnMeshes : MonoBehaviour
{
	public readonly List<Mesh> meshes;

	private void OnDestroy()
	{
	}
}
public class GillaDarkness : MonoBehaviour
{
	private static float <Amount>k__BackingField;

	public float Level;

	public bool Lamp;

	public Shader shader;

	public AudioClip sound;

	private const float FlickerSeconds = default(float);

	private const float LightComesOnAt = default(float);

	private const float BackSeconds = default(float);

	private const float Dim = default(float);

	private static readonly int DarkId;

	private static readonly int BeamId;

	private Renderer shell;

	private Material mat;

	private bool on;

	private bool wasLit;

	private bool lampDone;

	private float since;

	private float beam;

	private float target;

	private float from;

	public static float Amount
	{
		get
		{
			return <Amount>k__BackingField;
		}
		private set
		{
			<Amount>k__BackingField = value;
		}
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void Show()
	{
	}

	private bool Build()
	{
		return false;
	}

	private static void Forget()
	{
	}
}
public class GillaDoor : MonoBehaviour
{
	private sealed class <Corners>d__198 : !!0, !0, !!0, !0, !!0
	{
		private int <>1__state;

		private Vector3 <>2__current;

		private int <>l__initialThreadId;

		private Bounds b;

		public Bounds <>3__b;

		private int <k>5__2;

		private Vector3 System.Collections.Generic.IEnumerator<UnityEngine.Vector3>.Current => default;

		private object System.Collections.IEnumerator.Current => null;

		public <Corners>d__198(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<Vector3> System.Collections.Generic.IEnumerable<UnityEngine.Vector3>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private struct Cut
	{
		public Vector3 normal;

		public float off;

		public bool torso;

		public bool head;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Renderer> <>9__218_0;

		public static Predicate<Collider> <>9__218_1;

		internal bool <ShowSlab>b__218_0(Renderer r)
		{
			return false;
		}

		internal bool <ShowSlab>b__218_1(Collider c)
		{
			return false;
		}
	}

	public const int PunchesToBreak = default(int);

	private const int BasePunch = default(int);

	private static int <ModeShut>k__BackingField;

	private static int <ModeBroken>k__BackingField;

	private static int <ModeVersion>k__BackingField;

	private static int <ModeBy>k__BackingField;

	private const int RoundStep = default(int);

	private static int modeRound;

	private static int roundSeenAt;

	private static bool modeHeard;

	private static readonly float[] KnockIn;

	private static readonly float[] KnockOver;

	private const float ShakeFor = default(float);

	private Quaternion shutTurn;

	private int punches;

	private Vector3 knockWay;

	private float shakeFrom;

	private Collider slabBox;

	private int heldBy;

	private bool heldRight;

	private Vector3 heldPos;

	private Quaternion heldRot;

	private bool toldAtRest;

	private float stillSince;

	private Vector3 stillAt;

	private Quaternion stillTurned;

	private static float modeOffSince;

	public int index;

	public Transform panel;

	public bool keycardOnly;

	public float rise;

	public float seconds;

	public AudioClip[] moveSounds;

	public AudioClip[] stopSounds;

	public AudioClip[] prySounds;

	public AudioClip[] blowSounds;

	public float blownResetSeconds;

	public float prySparksPerSecond;

	public float prySparksPerSpeed;

	public bool modeMap;

	public AudioClip[] punchSounds;

	public bool madeOpen;

	private static int <Mask>k__BackingField;

	private static int <Version>k__BackingField;

	private static int <By>k__BackingField;

	private const int DoorJump = default(int);

	private const int FirstDoorWordMost = default(int);

	private static readonly List<GillaDoor> doors;

	private const int PriedShift = default(int);

	private const int BlownShift = default(int);

	private static readonly float[] PryT;

	private static readonly float[] PryH;

	private Vector3 shut;

	private float open;

	private bool moving;

	private bool prying;

	private float tall;

	private float seam;

	private float top;

	private ParticleSystem prySparks;

	private bool blownShown;

	private float blownAt;

	private Vector3 blowAway;

	private GameObject flying;

	private float pryDue;

	private static Material sparkMaterial;

	private Vector3 <Through>k__BackingField;

	private float <Width>k__BackingField;

	private float <Thickness>k__BackingField;

	private const float ResyncAfter = default(float);

	private const float DoorChanges = default(float);

	private const float StillMoving = default(float);

	private const float WorkReach = default(float);

	private static float masterOffSince;

	private Transform[] workers;

	private float workersAt;

	private const float CrushReach = default(float);

	private const float CrushHead = default(float);

	private const float Near = default(float);

	private const float GrazeEvery = default(float);

	private float grazedAt;

	private static readonly List<(GoreSection, Vector3, Vector3, float)> shapes;

	private static readonly List<(GoreSection, Vector3)> touching;

	private static readonly Dictionary<Mesh, Vector3[]> meshPoints;

	private Renderer[] slabRenderers;

	private Collider[] slabColliders;

	public bool Punchable => false;

	public byte PunchCode => 0;

	public static int ModeShut
	{
		get
		{
			return <ModeShut>k__BackingField;
		}
		private set
		{
			<ModeShut>k__BackingField = value;
		}
	}

	public static int ModeBroken
	{
		get
		{
			return <ModeBroken>k__BackingField;
		}
		private set
		{
			<ModeBroken>k__BackingField = value;
		}
	}

	public static int ModeVersion
	{
		get
		{
			return <ModeVersion>k__BackingField;
		}
		private set
		{
			<ModeVersion>k__BackingField = value;
		}
	}

	public static int ModeBy
	{
		get
		{
			return <ModeBy>k__BackingField;
		}
		private set
		{
			<ModeBy>k__BackingField = value;
		}
	}

	public Collider SlabBox => null;

	public Transform Loose => null;

	public Collider LooseBox => null;

	public bool HeldNow => false;

	public static int Mask
	{
		get
		{
			return <Mask>k__BackingField;
		}
		private set
		{
			<Mask>k__BackingField = value;
		}
	}

	public static int Version
	{
		get
		{
			return <Version>k__BackingField;
		}
		private set
		{
			<Version>k__BackingField = value;
		}
	}

	public static int By
	{
		get
		{
			return <By>k__BackingField;
		}
		private set
		{
			<By>k__BackingField = value;
		}
	}

	public static IReadOnlyList<GillaDoor> All => null;

	public static float PrySeconds => 0f;

	public bool IsOpen => false;

	private bool Pried => false;

	public bool Blown => false;

	public bool IsMoving => false;

	public bool Busy => false;

	public float Gap => 0f;

	public Vector3 Foot => default;

	public Vector3 Through
	{
		get
		{
			return <Through>k__BackingField;
		}
		private set
		{
			<Through>k__BackingField = value;
		}
	}

	public float Width
	{
		get
		{
			return <Width>k__BackingField;
		}
		private set
		{
			<Width>k__BackingField = value;
		}
	}

	public float Thickness
	{
		get
		{
			return <Thickness>k__BackingField;
		}
		private set
		{
			<Thickness>k__BackingField = value;
		}
	}

	private float LeftToGo => 0f;

	public byte Code => 0;

	public static GillaDoor PunchedDoor(byte code)
	{
		return null;
	}

	public static GillaDoor ModeDoor(int index)
	{
		return null;
	}

	private static void ModeChanged()
	{
	}

	public static void OfferMode(int shut, int broken, int version, int by)
	{
	}

	public static void OfferMode(NetworkApe from, int shut, int broken, int version, int by)
	{
	}

	private static bool ModeFromThem(NetworkApe from, int shut, int broken)
	{
		return false;
	}

	private static bool NewerMode(int version, int by)
	{
		return false;
	}

	private static void TakeMode(int shut, int broken, int version, int by)
	{
	}

	private static void NewModeRoom()
	{
	}

	private static void FollowRound()
	{
	}

	private void NewRound()
	{
	}

	public void Punch(Vector3 at, Vector3 way)
	{
	}

	public void Punched(int hit, Vector3 at, Vector3 way)
	{
	}

	private Vector3 Knock()
	{
		return default;
	}

	private Quaternion KnockTurn()
	{
		return default;
	}

	private void Shudder()
	{
	}

	private void HitSparks(Vector3 at, Vector3 way)
	{
	}

	private void LooseAtRest(bool told)
	{
	}

	public void Hold(int by, bool right, Vector3 pos, Quaternion rot)
	{
	}

	public void LetGo(Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin)
	{
	}

	public void Rest(Vector3 at, Quaternion rot)
	{
	}

	public bool NewlyAtRest(out Vector3 at, out Quaternion rot)
	{
		at = default;
		rot = default;
		return false;
	}

	private void LateUpdate()
	{
	}

	private static Transform Hand(int by, bool right)
	{
		return null;
	}

	private static bool SaneDoorVersion(int version, int have)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Press()
	{
	}

	public bool Pry()
	{
		return false;
	}

	public bool Blow(Vector3 away)
	{
		return false;
	}

	private void Changed()
	{
	}

	private bool MonsterInDoorway()
	{
		return false;
	}

	public static float PryCurve(float t)
	{
		return 0f;
	}

	public static void Offer(int mask, int version, int by)
	{
	}

	private static void Take(int mask, int version, int by)
	{
	}

	public static void Offer(NetworkApe from, int mask, int version, int by)
	{
	}

	private static bool FromThem(NetworkApe from, int have, int want)
	{
		return false;
	}

	private static bool Spent(NetworkApe from)
	{
		return false;
	}

	private static int OneDoor(int bits)
	{
		return 0;
	}

	private static GillaDoor BaseDoor(int index)
	{
		return null;
	}

	private static bool Owner(NetworkApe a)
	{
		return false;
	}

	private bool WorkedFrom(NetworkApe a)
	{
		return false;
	}

	private Transform[] Workers()
	{
		return null;
	}

	public static void NewRoom()
	{
	}

	private void Snap()
	{
	}

	private void Update()
	{
	}

	private void CrushUnder()
	{
	}

	private static Dismemberment YourBody()
	{
		return null;
	}

	private bool Meets(GillaWounds w)
	{
		return false;
	}

	private Cut CutOf(GillaWounds w, Dismemberment body)
	{
		return default;
	}

	private static bool Crosses(Dismemberment body, string part, Vector3 n, float off, float margin)
	{
		return false;
	}

	private static void Extent(Mesh mesh, Vector3 n, out float lo, out float hi)
	{
		lo = default;
		hi = default;
	}

	private void MeetYou(GillaWounds w, Dismemberment you, KillCam kc)
	{
	}

	private void MeetDummy(GillaWounds w, GillaDummy d)
	{
	}

	private bool InHeadOrTorso(out bool head, out bool torso, out Vector3 at)
	{
		head = default;
		torso = default;
		at = default;
		return false;
	}

	private static Vector3 HeadOf()
	{
		return default;
	}

	public static GillaDoor Number(byte code)
	{
		return null;
	}

	public static bool OutOfSlabs(Transform thing, Bounds bounds, Rigidbody rb = null)
	{
		return false;
	}

	public static bool OutOfSlabs(Transform thing, Bounds bounds, Rigidbody rb, out Vector3 away)
	{
		away = default;
		return false;
	}

	public bool Under(Vector3 head, float size, out Vector3 away)
	{
		away = default;
		return false;
	}

	private float Height()
	{
		return 0f;
	}

	private void Place()
	{
	}

	private void Seam(float c, float up, float kick, float lift, ref ParticleSystem.EmitParams ep)
	{
	}

	private void PrySparks(float moved, float dt, bool atTop)
	{
	}

	private void BlowOff()
	{
	}

	private void BackIn()
	{
	}

	private void ShowSlab(bool on)
	{
	}

	private Vector3 AwayFromMonster()
	{
		return default;
	}

	private void Fling(Vector3 away)
	{
	}

	private Rigidbody MakeLoose()
	{
		return null;
	}

	private static Vector3 Abs(Vector3 v)
	{
		return default;
	}

	private IEnumerator Unignore(Collider box, Collider[] frame, float after)
	{
		return null;
	}

	private void PlayBlow()
	{
	}

	private void BlastSparks(Vector3 away)
	{
	}

	private ParticleSystem MakeSparks(string name, int max, Color hot, Color warm, Color cool)
	{
		return null;
	}

	private void PlayPry()
	{
	}
}
public class GillaDoorButton : MonoBehaviour
{
	public GillaDoor door;

	public Transform cap;

	public float reach;

	public float travel;

	public Color readyColour;

	public Color busyColour;

	public AudioClip[] clickSounds;

	private const float Again = default(float);

	private static readonly int BaseColorId;

	private BoxCollider box;

	private Renderer capRenderer;

	private MaterialPropertyBlock block;

	private Vector3 capRest;

	private bool touching;

	private int shown;

	private float nextPush;

	private float depth;

	public bool ShowsBusy => false;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private void Show(bool moving)
	{
	}

	private int TouchingHand(GorillaLocomotion.Player gt)
	{
		return 0;
	}

	public void Click()
	{
	}

	private void Push(int hand)
	{
	}
}
public class GillaDummy : NetworkBehaviour
{
	private sealed class <Unignore>d__223 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public float after;

		public Collider box;

		public Collider[] frame;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Unignore>d__223(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private enum Mode
	{
		// error: enumerator has no value
		Standing,
		// error: enumerator has no value
		Held,
		// error: enumerator has no value
		Eaten,
		// error: enumerator has no value
		Gone
	}

	private sealed class <>c__DisplayClass77_0
	{
		public ApePart part;

		public GillaRip.Along along;

		public GillaDummy <>4__this;

		internal void <SawnThrough>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass77_1
	{
		public Dismemberment copy;

		public <>c__DisplayClass77_0 CS$<>8__locals1;

		internal bool <SawnThrough>b__0()
		{
			return false;
		}
	}

	public Transform head;

	public Transform leftHand;

	public Transform rightHand;

	public Dismemberment tearing;

	public ApeColor colour;

	public float eyeHeight;

	private int _Rgb;

	public static readonly List<GillaDummy> All;

	private const int FirstBody = default(int);

	private const float EyesOverHand = default(float);

	private const float ThrownDies = default(float);

	private const float GoneAfter = default(float);

	private static int offline;

	private static readonly Color[] Furs;

	private Mode mode;

	private PlayerRef holder;

	private Vector3 heldEyes;

	private bool holderRight;

	private MonsterBrain eater;

	private float eatenAt;

	private float biteAt;

	private float goneAt;

	private int hits;

	private int offlineBody;

	private Vector3 standAt;

	private Quaternion standFacing;

	private float phase;

	private bool paintPending;

	private bool blown;

	private const int Solid = default(int);

	private int Rgb
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private bool Live => false;

	public bool Mine => false;

	public bool Standing => false;

	public bool Alive => false;

	public int Hits => 0;

	public int BodyId => 0;

	public Vector3 Middle => default;

	public bool IsTorn(ApePart part)
	{
		return false;
	}

	public bool HeldBy(PlayerRef who, bool right)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	public override void Spawned()
	{
	}

	private void Paint(Color c)
	{
	}

	public void Grab(PlayerRef by, bool right, Vector3 eyesFromHand)
	{
	}

	public void Release(Vector3 at, Vector3 velocity)
	{
	}

	public void Punch(GoreSection section, Vector3 point)
	{
	}

	public void Wound(GoreSection section, Vector3 point)
	{
	}

	public void Stab(GoreSection section, Vector3 point, float radius, byte does)
	{
	}

	public void Tear(ApePart part)
	{
	}

	public void Rip(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft)
	{
	}

	public void Blasted(Vector3 velocity, byte torn, bool apart = default(bool))
	{
	}

	public void SawBite(GoreSection section, int slot, GillaRip.Along along, Vector3 middle, Vector3 way, Vector3 half)
	{
	}

	public void SawThrough(GoreSection section, GillaRip.Along along)
	{
	}

	public void Eaten(MonsterBrain brain)
	{
	}

	public void RPC_Grab(PlayerRef by, NetworkBool right, Vector3 eyesFromHand, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Tear(byte part, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Blasted(Vector3 velocity, byte torn, NetworkBool apart, byte seed, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Eaten(NetworkId monster, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = default(RpcInfo))
	{
	}

	private void SawBitten(GoreSection section, int slot, GillaRip.Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed)
	{
	}

	private void SawnThrough(GoreSection section, GillaRip.Along along)
	{
	}

	public void RPC_DoorCut(byte seed, Vector3 normal, float off, byte door, RpcInfo info = default(RpcInfo))
	{
	}

	public void CutByDoor(Vector3 normal, float off, byte door)
	{
	}

	private void DoorCutHere(byte seed, Vector3 normal, float off, byte door)
	{
	}

	private void Grabbed(PlayerRef by, bool right, Vector3 eyesFromHand)
	{
	}

	private void Released(Vector3 at, Vector3 velocity)
	{
	}

	private void Punched(GoreSection section, Vector3 point, bool counts)
	{
	}

	private void Stabbed(GoreSection section, Vector3 point, float radius, byte does)
	{
	}

	private void Torn(ApePart part)
	{
	}

	private void Ripped(PlayerRef by, byte seed, bool plusInRight, Quaternion rotRight, Quaternion rotLeft)
	{
	}

	private void Blown(Vector3 velocity, byte torn, bool apart, byte seed)
	{
	}

	private void EatenBy(MonsterBrain brain)
	{
	}

	public static void BittenBy(MonsterBrain brain, bool arm)
	{
	}

	private void Die(Vector3 velocity, bool quiet = default(bool))
	{
	}

	private void LateUpdate()
	{
	}

	private void Stand()
	{
	}

	private bool Hold()
	{
		return false;
	}

	private bool InJaws()
	{
		return false;
	}

	private void Hang(Vector3 eyes, Quaternion facing)
	{
	}

	private static Vector3 FloorUnder(Vector3 from)
	{
		return default;
	}

	public static GillaDummy Nearest(Vector3 at, float reach, out float away)
	{
		away = default;
		return null;
	}

	public bool PartNear(Vector3 hand, float reach, out ApePart part, out float away)
	{
		part = default;
		away = default;
		return false;
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Grab@Invoker847740543([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Release@Invoker4260040627([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Punch@Invoker3835533800([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Wound@Invoker2797674477([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Stab@Invoker1715877582([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Tear@Invoker485164785([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Rip@Invoker3089612098([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Blasted@Invoker2153976918([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Eaten@Invoker524838844([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawBite@Invoker4161124152([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawThrough@Invoker3153123177([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_DoorCut@Invoker726025702([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaDynamite : NetworkBehaviour
{
	private sealed class <>c__DisplayClass87_0
	{
		public GillaDummy <>4__this;

		public byte torn;

		public Vector3 velocity;

		public int id;

		public byte seed;

		internal void <Blown>b__0()
		{
		}

		internal void <Blown>b__1()
		{
		}

		internal void <Blown>b__2()
		{
		}
	}

	public GillaItem item;

	public float fuseSeconds;

	public Transform fuse;

	public Transform spark;

	public ParticleSystem[] burning;

	public MeshRenderer[] buds;

	public AudioSource hiss;

	public AudioClip lightSound;

	public GillaBlast blast;

	public float chainRadius;

	private NetworkBool _Lit;

	private float _Burn;

	private NetworkBool _Blown;

	public static readonly List<GillaDynamite> All;

	private const float BudEvery = default(float);

	private static readonly int BudAge;

	private static readonly int BudTurn;

	private MaterialPropertyBlock budBlock;

	private float[] budWas;

	private bool litHere;

	private bool blownHere;

	private bool wentOff;

	private bool shownLit;

	private bool shownBlown;

	private float burnHere;

	private float lightWaits;

	private float buzzAt;

	private float chainAt;

	private readonly GillaNetGuard.Holder holder;

	private float litSince;

	private float blastNearAt;

	private const int MostEach = default(int);

	private const float OffBy = default(float);

	private const float BurntShare = default(float);

	private const float ChainSlack = default(float);

	private const float ChainFor = default(float);

	private readonly bool[] was;

	private Vector3 fuseAt;

	private Vector3 tipAt;

	private Vector3 rootAt;

	private float hissVolume;

	public static readonly Bounds NoBlast;

	private NetworkBool Lit
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float Burn
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private NetworkBool Blown
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private bool Live => false;

	private Vector3 Where => default;

	public bool IsLit => false;

	public float Burnt => 0f;

	public bool IsBlown => false;

	public static bool InSpawn(Vector3 at)
	{
		return false;
	}

	private void SayNotHere(string line)
	{
	}

	public static bool InHand(int hand)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void Spawned()
	{
	}

	public static void ChainFrom(Vector3 at)
	{
	}

	private void Update()
	{
	}

	private void Light()
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	public void RPC_GoOff(Vector3 at, RpcInfo info = default(RpcInfo))
	{
	}

	private bool WentOffThere(Vector3 at, PlayerRef from)
	{
		return false;
	}

	private void GoOff(Vector3 at)
	{
	}

	private void Show()
	{
	}

	private void ShowBuds(bool on)
	{
	}

	public void LightForTest()
	{
	}

	private static bool Button(int hand)
	{
		return false;
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_GoOff@Invoker1421761683([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaEgg : NetworkBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<GillaDynamite, bool> <>9__67_0;

		internal bool <Spawned>b__67_0(GillaDynamite d)
		{
			return false;
		}
	}

	public GillaItem item;

	public float breakSpeed;

	public float hitsAt;

	public GillaEggMess shards;

	public GillaEggMess puddle;

	public GillaEggMess splat;

	public AudioClip[] crackSounds;

	public AudioClip[] splatSounds;

	public float stain;

	private const float BodyDown = default(float);

	private const float BodyRound = default(float);

	private const float MonsterRound = default(float);

	private const float NotYouFor = default(float);

	private NetworkBool _Broken;

	private bool broke;

	private Vector3 lastAt;

	private float letGoAt;

	private int wasHand;

	private readonly GillaNetGuard.Holder holder;

	private const float BrokeSlack = default(float);

	private const float BrokeBudget = default(float);

	private NetworkBool Broken
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private bool Live => false;

	private void Awake()
	{
	}

	public override void Spawned()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision hit)
	{
	}

	public void Smash()
	{
	}

	private void LooksForSomeone(Vector3 a, Vector3 b)
	{
	}

	private static bool Near(Vector3 a, Vector3 b, Vector3 top, float down, float round, out Vector3 at)
	{
		at = default;
		return false;
	}

	private void Break(Vector3 at, Vector3 normal, int player, GillaDummy dummy)
	{
	}

	public void RPC_Broke(Vector3 at, Vector3 normal, int player, NetworkId dummy, RpcInfo info = default(RpcInfo))
	{
	}

	private void Broke(Vector3 at, Vector3 normal, int player, GillaDummy dummy)
	{
	}

	private void Lay(Vector3 at, Vector3 normal, bool onSomeone)
	{
	}

	private void Hide()
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Broke@Invoker4118133620([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaEggMess : MonoBehaviour
{
	public float stays;

	public float shrinks;

	private float t;

	private Vector3 size;

	private void Start()
	{
	}

	public void Fling(Vector3 way, float speed)
	{
	}

	private void Update()
	{
	}
}
public class GillaFanArtBoard : MonoBehaviour
{
	private sealed class <>c__DisplayClass31_0
	{
		public int player;

		internal bool <RPC_Broke>b__0(NetworkApe a)
		{
			return false;
		}
	}

	public Texture2D[] pieces;

	public Renderer[] arts;

	public Renderer label;

	public TextAsset font;

	public const string Join = null;

	private const float Border = default(float);

	private const float Gap = default(float);

	private const float RowGap = default(float);

	private const float InsetX = default(float);

	private const float InsetY = default(float);

	private const float LabelPx = default(float);

	private const int LabelScale = default(int);

	public static readonly Color32 Paper;

	private static readonly int BaseMap;

	private readonly List<Texture2D> made;

	private MaterialPropertyBlock block;

	private ScreenFont words;

	private void OnEnable()
	{
	}

	public static float LabelWidth(TextAsset font)
	{
		return 0f;
	}

	public static GillaFreecam.Print[] Layout(Vector2[] sizes, Vector2 area)
	{
		return null;
	}

	public void Refresh()
	{
	}

	private void Show(Renderer r, Texture tex)
	{
	}

	private Texture2D Words(Vector3 size, string line, Color32 ground, Color32[] colours)
	{
		return null;
	}

	private static void Gone(UnityEngine.Object o)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaFireGlow : MonoBehaviour
{
	public Light lamp;

	public Renderer embers;

	public Color glow;

	public float seed;

	private MaterialPropertyBlock block;

	private float baseIntensity;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
public class GillaFlicker : MonoBehaviour
{
	public Light lamp;

	public Renderer tube;

	public int tubeSlot;

	public Color glow;

	public float steadiness;

	public int seed;

	private System.Random rng;

	private MaterialPropertyBlock block;

	private float level;

	private float baseIntensity;

	private float nextChange;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Hold(float to, float min, float max)
	{
	}
}
public class GillaFreecam : MonoBehaviour
{
	public struct Print
	{
		public Rect paper;

		public Rect art;
	}

	private struct Pressable
	{
		public Component thing;

		public float radius;

		public Action press;

		public string label;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Comparison<RaycastHit> <>9__37_0;

		internal int <Pick>b__37_0(RaycastHit a, RaycastHit b)
		{
			return 0;
		}
	}

	private sealed class <>c__DisplayClass36_0
	{
		public GillaGlass glass;

		public Rigidbody body;
	}

	private sealed class <>c__DisplayClass36_1
	{
		public Vector3 at;

		public Vector3 push;

		public <>c__DisplayClass36_0 CS$<>8__locals1;

		internal void <Resolve>b__0()
		{
		}
	}

	private static bool <On>k__BackingField;

	public static bool GIsTaken;

	private const int PlayerRig = default(int);

	private const int FirstPerson = default(int);

	private const int Sees = default(int);

	private const float LookSpeed = default(float);

	private const float Shove = default(float);

	private Camera cam;

	private Camera player;

	private AudioListener ear;

	private AudioListener playerEar;

	private float yaw;

	private float pitch;

	private float speed;

	private float hintUntil;

	private float nextLook;

	private float nextNet;

	private float pressablesAt;

	private string under;

	private string net;

	private readonly List<Pressable> pressables;

	private GUIStyle style;

	public static bool On
	{
		get
		{
			return <On>k__BackingField;
		}
		private set
		{
			<On>k__BackingField = value;
		}
	}

	public Camera View => null;

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void Switch()
	{
	}

	public void LookFrom(Vector3 from, Vector3 at)
	{
	}

	public string ClickAt(Vector2 at)
	{
		return null;
	}

	private void Enter()
	{
	}

	private void Leave()
	{
	}

	private Action Resolve(Ray ray, out string label)
	{
		label = null;
		return null;
	}

	private static bool Pick(Ray ray, out RaycastHit hit)
	{
		hit = default;
		return false;
	}

	private List<Pressable> Pressables()
	{
		return null;
	}

	public void BringPlayer()
	{
	}

	private static string Network()
	{
		return null;
	}

	private void OnGUI()
	{
	}
}
public class GillaFriends : MonoBehaviour
{
	private sealed class <>c__DisplayClass36_2
	{
		public Vector3 push;

		public Vector3 at;

		public GillaFreecam.<>c__DisplayClass36_0 CS$<>8__locals2;

		internal void <Resolve>b__1()
		{
		}
	}

	[Serializable]
	public class Person
	{
		public string id;

		public string name;
	}

	[Serializable]
	public class Friend
	{
		public string id;

		public string name;

		public string code;

		public bool on;

		public bool known;

		public int kind;

		public int players;

		public int most;
	}

	[Serializable]
	public class News
	{
		public long t;

		public string k;

		public string id;

		public string n;
	}

	[Serializable]
	public class State
	{
		public Friend[] friends;

		public Person[] asking;

		public Person[] asked;

		public Person[] blocked;

		public News[] inbox;

		public int page;

		public int pages;

		public long now;

		public string refused;
	}

	[Serializable]
	private class Reply
	{
		public string did;

		public string name;

		public string refused;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<UpdateUserDataResult> <>9__84_0;

		public static Action<UpdateUserTitleDisplayNameResult> <>9__84_2;

		public static Action<PlayFabError> <>9__84_3;

		public static Action<UpdateUserDataResult> <>9__85_0;

		internal void <SaveName>b__84_0(UpdateUserDataResult _)
		{
		}

		internal void <SaveName>b__84_2(UpdateUserTitleDisplayNameResult _)
		{
		}

		internal void <SaveName>b__84_3(PlayFabError error)
		{
		}

		internal void <Presence>b__85_0(UpdateUserDataResult _)
		{
		}
	}

	private sealed class <>c__DisplayClass64_0
	{
		public string id;

		internal bool <IsBlocked>b__0(Person p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass65_0
	{
		public string id;

		internal bool <IsFriend>b__0(Friend f)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass66_0
	{
		public string id;

		internal bool <AsksYou>b__0(Person p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass67_0
	{
		public string id;

		internal bool <YouAsked>b__0(Person p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass82_0
	{
		public GillaFriends <>4__this;

		public bool quick;

		internal void <Look>b__0(string json)
		{
		}

		internal void <Look>b__1(string why)
		{
		}
	}

	private sealed class <>c__DisplayClass83_0
	{
		public Person p;

		internal bool <Take>b__0(Person q)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass83_1
	{
		public Friend f;

		internal bool <Take>b__1(Friend q)
		{
			return false;
		}

		internal bool <Take>b__2(Person q)
		{
			return false;
		}
	}

	private const float PresenceEvery = default(float);

	private const float LookEvery = default(float);

	private const float QuickEvery = default(float);

	private const float WatchedFor = default(float);

	private const float JoinGivesUp = default(float);

	private const string OfflineKey = null;

	private const string BlockedKey = null;

	private const string SeenKey = null;

	private static GillaFriends instance;

	private static HashSet<string> blocked;

	private static State now;

	public static State Preview;

	private static bool <Heard>k__BackingField;

	private static string <Problem>k__BackingField;

	private static string <Said>k__BackingField;

	private static float <SaidAt>k__BackingField;

	private bool busy;

	private bool wasWatched;

	private float nextLook;

	private float nextPresence;

	private float watchedAt;

	private float lastLookAt;

	private const float JustAsked = default(float);

	private static int <Looks>k__BackingField;

	private static string <LastNotice>k__BackingField;

	private readonly Queue<(string, string, string, bool?)> waiting;

	private string nameSaid;

	private int page;

	private string presenceSaid;

	private Friend joining;

	private NetworkBootstrap.Lobby fromKind;

	private string fromCode;

	private float joinAsked;

	public static State Now => null;

	public static bool Heard
	{
		get
		{
			return <Heard>k__BackingField;
		}
		private set
		{
			<Heard>k__BackingField = value;
		}
	}

	public static string Problem
	{
		get
		{
			return <Problem>k__BackingField;
		}
		private set
		{
			<Problem>k__BackingField = value;
		}
	}

	public static string Said
	{
		get
		{
			return <Said>k__BackingField;
		}
		private set
		{
			<Said>k__BackingField = value;
		}
	}

	public static float SaidAt
	{
		get
		{
			return <SaidAt>k__BackingField;
		}
		private set
		{
			<SaidAt>k__BackingField = value;
		}
	}

	public static bool Busy => false;

	public static int Looks
	{
		get
		{
			return <Looks>k__BackingField;
		}
		private set
		{
			<Looks>k__BackingField = value;
		}
	}

	public static string LastNotice
	{
		get
		{
			return <LastNotice>k__BackingField;
		}
		private set
		{
			<LastNotice>k__BackingField = value;
		}
	}

	public static bool Offline
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static int Unseen => 0;

	private static long Seen => 0L;

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	private static void LoadBlocked()
	{
	}

	private static void SaveBlocked()
	{
	}

	public static bool IsBlocked(string id)
	{
		return false;
	}

	public static bool IsFriend(string id)
	{
		return false;
	}

	public static bool AsksYou(string id)
	{
		return false;
	}

	public static bool YouAsked(string id)
	{
		return false;
	}

	public static void MarkSeen()
	{
	}

	public static string Line(News news)
	{
		return null;
	}

	public static string Where(Friend f)
	{
		return null;
	}

	private static void Say(string what)
	{
	}

	public static void Watched()
	{
	}

	public static void Refresh()
	{
	}

	private void Update()
	{
	}

	private void Look(bool quick)
	{
	}

	private void Take(State s, bool quick)
	{
	}

	private void SaveName()
	{
	}

	private void Presence(float t)
	{
	}

	public static void Ask(string id, string name)
	{
	}

	public static void Answer(string id, string name, bool yes)
	{
	}

	public static void Cancel(string id, string name)
	{
	}

	public static void Remove(string id, string name)
	{
	}

	public static void Block(string id, string name)
	{
	}

	public static void Unblock(string id, string name)
	{
	}

	private static void Do(string function, string id, string name, bool? yes)
	{
	}

	private void Send(string function, string id, string name, bool? yes)
	{
	}

	private static void Nudge(string id)
	{
	}

	private static void Notice(string title, string line)
	{
	}

	public static void TakeForTest(State s)
	{
	}

	private static string Outcome(string function, Reply a, string name)
	{
		return null;
	}

	public static void Join(Friend f)
	{
	}

	private void Joins(float t)
	{
	}

	private void <SaveName>b__84_1(PlayFabError error)
	{
	}

	private void <Presence>b__85_1(PlayFabError error)
	{
	}
}
public class GillaFuse : MonoBehaviour
{
	private GillaItem item;

	public GillaItem Item => null;
}
public class GillaFuseBox : MonoBehaviour
{
	private sealed class <>c__DisplayClass93_0
	{
		public GillaFriends <>4__this;

		public string function;

		public string name;

		public string id;

		internal void <Send>b__0(string json)
		{
		}

		internal void <Send>b__1(string why)
		{
		}
	}

	private enum Hunt_
	{
		// error: enumerator has no value
		Make,
		// error: enumerator has no value
		Hold,
		// error: enumerator has no value
		None
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<GillaFuse> <>9__44_0;

		internal bool <Hunt>b__44_0(GillaFuse f)
		{
			return false;
		}
	}

	public GillaDoor door;

	public Transform[] seats;

	public GameObject[] seated;

	public Renderer[] lamps;

	public Renderer powerLamp;

	public Renderer buttonCap;

	public Transform press;

	public GameObject fusePrefab;

	public Transform spotsSpace;

	public Vector3[] spots;

	public float reach;

	public float handReach;

	public float stayOpen;

	public AudioClip seatSound;

	public AudioClip powerSound;

	public AudioClip acceptSound;

	public AudioClip denySound;

	public Color offColour;

	public Color onColour;

	private static readonly int BaseColorId;

	private const float Again = default(float);

	private const float LieHigh = default(float);

	private static GillaFuseBox <Instance>k__BackingField;

	private readonly List<GillaFuse> yours;

	private readonly Dictionary<GillaFuse, int> spotOf;

	public const int Places = default(int);

	private MaterialPropertyBlock block;

	private readonly Dictionary<Renderer, int> shownColour;

	private bool touching;

	private float nextTry;

	private float openSince;

	private float nextMake;

	public static GillaFuseBox Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public IReadOnlyList<GillaFuse> Yours => null;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private static Hunt_ Hunting()
	{
		return (Hunt_)0;
	}

	private void Hunt()
	{
	}

	private GillaFuse MakeFuse()
	{
		return null;
	}

	private void ThrowAway()
	{
	}

	private void TakeFuses()
	{
	}

	private void ShutInTime()
	{
	}

	private bool SomeoneInDoorway()
	{
		return false;
	}

	private static bool HandAt(GorillaLocomotion.Player gt, Vector3 p, float within)
	{
		return false;
	}

	private void Beep(AudioClip clip, float buzz)
	{
	}

	private void Refresh()
	{
	}

	private void Show(Renderer r, bool on)
	{
	}

	private bool <SomeoneInDoorway>g__In|50_0(Vector3 p, ref GillaGlass.<>c__DisplayClass50_0 P_1)
	{
		return false;
	}
}
public class GillaGlass : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass50_0
	{
		public Vector3 foot;

		public GillaFuseBox <>4__this;

		public Vector3 side;
	}

	private class Shard
	{
		public Transform t;

		public Mesh mesh;

		public MeshRenderer r;

		public Rigidbody body;

		public BoxCollider box;
	}

	public float runSpeed;

	public float regrow;

	public int shardCount;

	public float shardReach;

	public float shardOpacity;

	public float slowTo;

	public AudioClip[] breakSounds;

	private const float ShardLife = default(float);

	private const float ShardFade = default(float);

	private const float BreakFade = default(float);

	private const float FadeSeconds = default(float);

	private static readonly int FadeId;

	private const int ShardLayer = default(int);

	private const float Teleport = default(float);

	private const float Lift = default(float);

	private static readonly Dictionary<int, GillaGlass> panes;

	private static readonly Dictionary<(Material, float), Material> shardMats;

	private static int notShards;

	private BoxCollider solid;

	private MeshRenderer glass;

	private MaterialPropertyBlock block;

	private int id;

	private bool broken;

	private bool tracking;

	private float brokenAt;

	private float fade;

	private GillaGoreAssets.Track head;

	private GillaGoreAssets.Track body;

	private GillaGoreAssets.Track handL;

	private GillaGoreAssets.Track handR;

	private Shard[] shards;

	private const float Smooth = default(float);

	private const float ClearGap = default(float);

	private const float ClearFor = default(float);

	private string <LastBreak>k__BackingField;

	public string LastBreak
	{
		get
		{
			return <LastBreak>k__BackingField;
		}
		private set
		{
			<LastBreak>k__BackingField = value;
		}
	}

	public bool IsBroken => false;

	public int ShardsOut => 0;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void DropShards()
	{
	}

	private int StableId()
	{
		return 0;
	}

	private void Update()
	{
	}

	private static void Follow(ref GillaGoreAssets.Track t, Vector3 now, float dt, float k)
	{
	}

	private static Vector3 Hand(Transform controller, Vector3 offset)
	{
		return default;
	}

	private static float Biggest(Transform t)
	{
		return 0f;
	}

	private void Frame(out Vector3 c, out Vector3 u, out Vector3 w, out Vector3 n, out float hw, out float hh, out float ht)
	{
		c = default;
		u = default;
		w = default;
		n = default;
		hw = default;
		hh = default;
		ht = default;
	}

	private bool Meets(ref GillaGoreAssets.Track t, float r, float ahead, float now, out Vector3 at)
	{
		at = default;
		return false;
	}

	private float Into(GillaGoreAssets.Track t)
	{
		return 0f;
	}

	public void Click(Vector3 at, Vector3 push)
	{
	}

	public void Struck(Vector3 at, Vector3 push)
	{
	}

	private void BreakByYou(Vector3 at, Vector3 push, bool left, bool right, string how)
	{
	}

	private static void Buzz(XRNode node)
	{
	}

	public static void BrokenByOther(int pane, Vector3 at, Vector3 push)
	{
	}

	public void Break(Vector3 at, Vector3 push)
	{
	}

	private void WhileBroken()
	{
	}

	private void SetFade(Renderer r, float f)
	{
	}

	private bool YouAreInIt()
	{
		return false;
	}

	private bool Inside(Vector3 p, float r)
	{
		return false;
	}

	private void FadeIn()
	{
	}

	private void Shatter(Vector3 at, Vector3 push)
	{
	}

	private static float ToEdge(Vector2 p, Vector2 d, float hw, float hh)
	{
		return 0f;
	}

	private void Piece(Shard s, Vector2[] poly, Vector3 c, Vector3 u, Vector3 w, float depth, Vector2 hit, Vector3 push, Vector3 side)
	{
	}

	private void EnsureShards(int count)
	{
	}

	private static Material ShardMaterial(Material pane, float opacity)
	{
		return null;
	}
}
public class GillaGoreAssets : ScriptableObject
{
	private struct Track
	{
		public Vector3 at;

		public Vector3 v;

		public float clear;
	}

	public Material wound;

	public Material bone;

	public GillaHands.Piece[] pieces;

	public Mesh chunk;

	public Material chunkMaterial;

	public Material chipMaterial;

	public Material lump;

	public Material spray;

	public Material strand;

	public Material splat;

	public Material stain;

	public AudioClip[] punchSounds;
}
public class GillaHands : MonoBehaviour
{
	[Serializable]
	public class Piece
	{
		public string bone;

		public GoreSection section;

		public Mesh mesh;

		public Material material;

		public float gone;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<HandPoser, bool> <>9__29_0;

		internal bool <Start>b__29_0(HandPoser p)
		{
			return false;
		}
	}

	public float reach;

	public float throwBoost;

	public AudioClip[] pickUps;

	public AudioClip[] putDowns;

	public static Func<GillaItem, Vector3, Vector3, bool> LettingGo;

	public static Func<int, Vector3, GillaItem> Reaching;

	private static GillaHands you;

	private const int Mouse = default(int);

	private const int Trail = default(int);

	private const float SettleRate = default(float);

	private const float GripTake = default(float);

	private const float GripLetGo = default(float);

	private readonly GillaItem[] holding;

	private readonly Vector3[] heldAt;

	private readonly Vector3[] settling;

	private readonly Quaternion[] heldTurn;

	private readonly HeldShape[] shapes;

	private readonly bool[] knocking;

	private readonly bool[] was;

	private readonly bool[] testHeld;

	private readonly Vector3[,] trailAt;

	private readonly Quaternion[,] trailTurn;

	private readonly float[] trailTime;

	private int head;

	private int frames;

	private GorillaLocomotion.Player gt;

	private Collider[] rig;

	private HandPoser[] posers;

	private const int MostBalls = default(int);

	private const float LeastBall = default(float);

	private const float MostBall = default(float);

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public static void IgnoreYou(Collider[] colliders)
	{
	}

	public static void Drop(GillaItem item)
	{
	}

	public static GillaItem Holding(int hand)
	{
		return null;
	}

	public static Vector3 HandPoint(int hand)
	{
		return default;
	}

	public static bool Reaches(int hand)
	{
		return false;
	}

	public static void TakeForTest(int hand, GillaItem item)
	{
	}

	public static void ThrowForTest(int hand, Vector3 velocity)
	{
	}

	public static void GripForTest(int hand, bool closed)
	{
	}

	private void LateUpdate()
	{
	}

	private static void InHand(int h, GillaItem item)
	{
	}

	private void Touches()
	{
	}

	private static HeldShape ShapeOf(GillaItem item, Quaternion toHand, Vector3 at, Vector3 from)
	{
		return null;
	}

	private static void Box(Transform t, Vector3 middle, Vector3 e, Vector3 s, Action<Vector3, float> ball)
	{
	}

	private static int Count(float half, float r)
	{
		return 0;
	}

	private static float Spread(int i, int n)
	{
		return 0f;
	}

	private static Vector3 Abs(Vector3 v)
	{
		return default;
	}

	private static List<Vector3> Furthest(Vector3[] points, Vector3 middle, int many)
	{
		return null;
	}

	private Vector3 Point(int h)
	{
		return default;
	}

	private Quaternion Turn(int h)
	{
		return default;
	}

	private void Record()
	{
	}

	private static bool Allowed(GillaItem item)
	{
		return false;
	}

	private GillaItem Nearest(Vector3 at)
	{
		return null;
	}

	private static Vector3 NearestOn(GillaItem item, Vector3 at)
	{
		return default;
	}

	private void Take(int h, GillaItem item)
	{
	}

	private void LetGo(int h, bool thrown)
	{
	}

	private void Throw(int h, out Vector3 velocity, out Vector3 spin)
	{
		velocity = default;
		spin = default;
	}

	private void Fingers(int h, float k)
	{
	}

	private void MouseHands(bool free)
	{
	}

	private static bool Grip(XRNode node, bool holding)
	{
		return false;
	}
}
public class GillaHeadlamp : MonoBehaviour
{
	public float range;

	public float angle;

	public float intensity;

	public Color colour;

	public AudioClip clickOn;

	public AudioClip clickOff;

	private static bool <Lit>k__BackingField;

	private static GillaHeadlamp instance;

	private Light lamp;

	private Transform head;

	private bool was;

	public static bool Lit
	{
		get
		{
			return <Lit>k__BackingField;
		}
		private set
		{
			<Lit>k__BackingField = value;
		}
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public static void Set(bool on)
	{
	}

	public static Light MakeLamp(Transform head, float range, float angle, float intensity, Color colour)
	{
		return null;
	}

	private void Update()
	{
	}

	private void Switch()
	{
	}

	private static bool Pressed()
	{
		return false;
	}

	private static void Forget()
	{
	}
}
public class GillaHeldApe : MonoBehaviour
{
	private const int Free = default(int);

	private const int Held = default(int);

	private const int Dropped = default(int);

	private const int Down = default(int);

	private const float SeamRate = default(float);

	private const float LongestSeam = default(float);

	private const float EyesOverFloor = default(float);

	private const float HeadRadius = default(float);

	private const float MostGoing = default(float);

	private const float LongestFall = default(float);

	private const float DrawnBehindWord = default(float);

	private const int Solid = default(int);

	private NetworkApe who;

	private Transform yourHand;

	private float yourHandTill;

	private Vector3 yourEyes;

	private int state;

	private bool started;

	private bool falling;

	private bool landed;

	private Vector3 seam;

	private Vector3 drawn;

	private Vector3 fallAt;

	private Vector3 fallGoing;

	private Vector3 lastNet;

	private Vector3 going;

	private float fellFor;

	private float landedAfter;

	private float toldFor;

	private float tiltFollow;

	private float yawTook;

	private bool tookAgain;

	public bool InHand => false;

	public bool Falling => false;

	public Vector3 Going => default;

	private void Awake()
	{
	}

	public void Take(Transform hand, Vector3 eyesFromHand)
	{
	}

	public void Take(Transform hand, float seconds = default(float))
	{
	}

	public void NotFalling()
	{
	}

	public void LetGo(Vector3 eyes, Vector3 velocity)
	{
	}

	private void LateUpdate()
	{
	}

	private bool Slammed(Vector3 at, Vector3 normal)
	{
		return false;
	}

	private Vector3 Fall(float dt)
	{
		return default;
	}
}
public class GillaHover : MonoBehaviour
{
	public float height;

	public float period;

	public float spin;

	public float sway;

	public float swaySpeed;

	public Vector3 drift;

	private Vector3 rest;

	private Quaternion restTurn;

	private float turned;

	private void Awake()
	{
	}

	private void Update()
	{
	}
}
public class GillaHud : MonoBehaviour
{
	private sealed class <>c__DisplayClass45_0
	{
		public List<Vector3> balls;

		public Vector3 at;

		public Quaternion toHand;

		public Vector3 from;

		public List<float> sizes;

		internal void <ShapeOf>g__Ball|0(Vector3 world, float r)
		{
		}
	}

	private class Message
	{
		public string top;

		public string bottom;

		public Color32[] topColours;

		public Color32[] bottomColours;

		public bool hunt;

		public float lasts;
	}

	private struct Clock
	{
		public int key;

		public int bucket;

		public bool on;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<Message, bool> <>9__70_0;

		public static Func<Message, bool> <>9__70_1;

		internal bool <LetGoOfHunt>b__70_0(Message m)
		{
			return false;
		}

		internal bool <LetGoOfHunt>b__70_1(Message m)
		{
			return false;
		}
	}

	public const int W = default(int);

	public const int H = default(int);

	public const float Ahead = default(float);

	public const float Below = default(float);

	public const float Wide = default(float);

	public const float ShowFor = default(float);

	public const float FadeIn = default(float);

	public const float FadeOut = default(float);

	public const float Every = default(float);

	public Material material;

	public TextAsset titleFont;

	public TextAsset textFont;

	private static GillaHud <Instance>k__BackingField;

	private static readonly Color32[] Gold;

	private static readonly Color32[] Lime;

	private static readonly Color32[] Milk;

	private static readonly Color32[] Red;

	private static readonly Color32[] Blue;

	private static readonly Color32[] Grey;

	private static readonly int BaseMap;

	private static readonly int Alpha;

	private readonly Queue<Message> waiting;

	private Message current;

	private float shownAt;

	private Renderer picture;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private bool[] questDone;

	private float nextQuestLook;

	private Clock hunt;

	private Clock race;

	private bool following;

	private string <Last>k__BackingField;

	private Action<string> m_Said;

	private float <Shown>k__BackingField;

	public static GillaHud Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public Renderer Picture => null;

	public string Showing => null;

	public string Last
	{
		get
		{
			return <Last>k__BackingField;
		}
		private set
		{
			<Last>k__BackingField = value;
		}
	}

	public float Shown
	{
		get
		{
			return <Shown>k__BackingField;
		}
		private set
		{
			<Shown>k__BackingField = value;
		}
	}

	public event Action<string> Said
	{
		add
		{
		}
		remove
		{
		}
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnGained(int amount, int levelsUp)
	{
	}

	public void QuestClaimed(int coins, int xp, int levelsUp)
	{
	}

	public void Show(string top, string bottom)
	{
	}

	public void Alert(string top, string bottom, float lasts = default(float))
	{
	}

	private void Show(string top, string bottom, Color32[] topColours, Color32[] bottomColours, bool hunt = default(bool), float lasts = default(float))
	{
	}

	public void Clear()
	{
	}

	private void Update()
	{
	}

	private bool Attach()
	{
		return false;
	}

	private void LookAtQuests()
	{
	}

	private void LookAtClocks()
	{
	}

	private void LetGoOfHunt()
	{
	}

	public void TimeLeft(bool isRace, int key, float left, int role = default(int))
	{
	}

	private static string Minutes(int seconds)
	{
		return null;
	}

	private void Draw(Message m)
	{
	}

	private static int Measure(ScreenFont font, string s, int scale)
	{
		return 0;
	}

	private List<string> Wrap(string s, int wide, int most, int scale, out bool cut)
	{
		cut = default;
		return null;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style)
	{
	}
}
public class GillaIntegrity : MonoBehaviour
{
	private sealed class <>c__DisplayClass73_0
	{
		public GillaHud <>4__this;

		public int small;

		internal int <Draw>b__0(string l)
		{
			return 0;
		}
	}

	public enum Verdict
	{
		// error: enumerator has no value
		Unchecked,
		// error: enumerator has no value
		Checking,
		// error: enumerator has no value
		Cleared,
		// error: enumerator has no value
		Outdated,
		// error: enumerator has no value
		Tampered
	}

	[Serializable]
	public class Stamp
	{
		public string identifier;

		public string version;

		public string signer;

		public string commit;

		public string built;

		public int code;

		public int net;
	}

	[Serializable]
	public class VersionFile
	{
		public string latest;

		public string message;

		public int minimumBuild;

		public int netVersion;

		public string[] signers;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<string> <>9__46_0;

		internal bool <CheckVersion>b__46_0(string s)
		{
			return false;
		}
	}

	private sealed class <CheckVersion>d__46 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		private UnityWebRequest <request>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <CheckVersion>d__46(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <Start>d__43 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaIntegrity <>4__this;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Start>d__43(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public const string VersionUrl = null;

	public const string VersionPage = null;

	public static readonly bool RequireStoreInstall;

	public static readonly bool EnforceApk;

	private static readonly string[] StoreInstallers;

	private static readonly string[] Injected;

	private static Verdict <Result>k__BackingField;

	private static string <Status>k__BackingField;

	private static string <Codes>k__BackingField;

	private static Stamp <Build>k__BackingField;

	private static string <Latest>k__BackingField;

	private static string <Message>k__BackingField;

	private static string apkSigner;

	private static readonly List<string> outdated;

	private static readonly List<string> tampered;

	private const int GetSigningCertificates = default(int);

	private const int FlagDebuggable = default(int);

	public static Verdict Result
	{
		get
		{
			return <Result>k__BackingField;
		}
		private set
		{
			<Result>k__BackingField = value;
		}
	}

	public static bool Done => false;

	public static bool Cleared => false;

	public static string Status
	{
		get
		{
			return <Status>k__BackingField;
		}
		private set
		{
			<Status>k__BackingField = value;
		}
	}

	public static string Codes
	{
		get
		{
			return <Codes>k__BackingField;
		}
		private set
		{
			<Codes>k__BackingField = value;
		}
	}

	public static Stamp Build
	{
		get
		{
			return <Build>k__BackingField;
		}
		private set
		{
			<Build>k__BackingField = value;
		}
	}

	public static string Latest
	{
		get
		{
			return <Latest>k__BackingField;
		}
		private set
		{
			<Latest>k__BackingField = value;
		}
	}

	public static string Message
	{
		get
		{
			return <Message>k__BackingField;
		}
		private set
		{
			<Message>k__BackingField = value;
		}
	}

	public static void Begin()
	{
	}

	public static IEnumerator WaitForVerdict()
	{
		return null;
	}

	private static Stamp LoadStamp()
	{
		return null;
	}

	private IEnumerator Start()
	{
		return null;
	}

	private static void TellOwner(List<string> found, bool turnedAway)
	{
	}

	private static void Fail(List<string> list, char code, string why)
	{
	}

	private IEnumerator CheckVersion()
	{
		return null;
	}

	private void CheckApk()
	{
	}
}
public class GillaItem : MonoBehaviour
{
	public string label;

	public int coins;

	public AudioClip[] knocks;

	public bool keeps;

	public bool recycles;

	public static readonly List<GillaItem> All;

	private int <Hand>k__BackingField;

	private bool <Swallowed>k__BackingField;

	private bool <Gone>k__BackingField;

	private bool <Pinned>k__BackingField;

	private bool <Floats>k__BackingField;

	private bool <Laid>k__BackingField;

	private bool passes;

	private bool <ForMonsters>k__BackingField;

	private bool <StaffOnly>k__BackingField;

	private bool <Stuck>k__BackingField;

	private bool <Worn>k__BackingField;

	public Action<Vector3, Vector3, float, Collider> Knocked;

	private float <KnockLoudness>k__BackingField;

	private Vector3 <InHandAt>k__BackingField;

	private Quaternion <InHandTurn>k__BackingField;

	private Rigidbody <Body>k__BackingField;

	private Collider[] <Colliders>k__BackingField;

	private GillaItemNet <Net>k__BackingField;

	private Renderer[] renderers;

	private float bornY;

	private float stirred;

	private float knockCool;

	private bool throwWaits;

	private Vector3 throwVelocity;

	private Vector3 throwSpin;

	public int Hand
	{
		get
		{
			return <Hand>k__BackingField;
		}
		private set
		{
			<Hand>k__BackingField = value;
		}
	}

	public bool Swallowed
	{
		get
		{
			return <Swallowed>k__BackingField;
		}
		private set
		{
			<Swallowed>k__BackingField = value;
		}
	}

	public bool Gone
	{
		get
		{
			return <Gone>k__BackingField;
		}
		private set
		{
			<Gone>k__BackingField = value;
		}
	}

	public bool Pinned
	{
		get
		{
			return <Pinned>k__BackingField;
		}
		set
		{
			<Pinned>k__BackingField = value;
		}
	}

	public bool Floats
	{
		get
		{
			return <Floats>k__BackingField;
		}
		set
		{
			<Floats>k__BackingField = value;
		}
	}

	public bool Laid
	{
		get
		{
			return <Laid>k__BackingField;
		}
		set
		{
			<Laid>k__BackingField = value;
		}
	}

	public bool Passes
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool ForMonsters
	{
		get
		{
			return <ForMonsters>k__BackingField;
		}
		set
		{
			<ForMonsters>k__BackingField = value;
		}
	}

	public bool StaffOnly
	{
		get
		{
			return <StaffOnly>k__BackingField;
		}
		set
		{
			<StaffOnly>k__BackingField = value;
		}
	}

	public bool Stuck
	{
		get
		{
			return <Stuck>k__BackingField;
		}
		set
		{
			<Stuck>k__BackingField = value;
		}
	}

	public bool Worn
	{
		get
		{
			return <Worn>k__BackingField;
		}
		set
		{
			<Worn>k__BackingField = value;
		}
	}

	public float KnockLoudness
	{
		get
		{
			return <KnockLoudness>k__BackingField;
		}
		set
		{
			<KnockLoudness>k__BackingField = value;
		}
	}

	public Vector3 InHandAt
	{
		get
		{
			return <InHandAt>k__BackingField;
		}
		set
		{
			<InHandAt>k__BackingField = value;
		}
	}

	public Quaternion InHandTurn
	{
		get
		{
			return <InHandTurn>k__BackingField;
		}
		set
		{
			<InHandTurn>k__BackingField = value;
		}
	}

	public bool JustKnocked => false;

	public Rigidbody Body
	{
		get
		{
			return <Body>k__BackingField;
		}
		private set
		{
			<Body>k__BackingField = value;
		}
	}

	public Collider[] Colliders
	{
		get
		{
			return <Colliders>k__BackingField;
		}
		private set
		{
			<Colliders>k__BackingField = value;
		}
	}

	public GillaItemNet Net
	{
		get
		{
			return <Net>k__BackingField;
		}
		private set
		{
			<Net>k__BackingField = value;
		}
	}

	public bool Mine => false;

	public bool HeldByOther => false;

	public bool PaysMe => false;

	public bool HeldLastByMe => false;

	public bool Lost => false;

	public bool Still => false;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Lay()
	{
	}

	public void Take(int hand)
	{
	}

	private void Hold()
	{
	}

	public void Release(Vector3 velocity, Vector3 spin)
	{
	}

	private void Fly(Vector3 velocity, Vector3 spin)
	{
	}

	public void AuthorityChanged(bool mine)
	{
	}

	public void Swallow(int recycler)
	{
	}

	public void Recycle()
	{
	}

	public void ShowSwallowed()
	{
	}

	public void ShowGone()
	{
	}

	private void OnCollisionEnter(Collision hit)
	{
	}

	public void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on)
	{
	}

	public void Knock(Vector3 at, float speed)
	{
	}

	public void Hush(float seconds)
	{
	}
}
public class GillaItemDirector : MonoBehaviour
{
	private sealed class <WaitForVerdict>d__41 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <WaitForVerdict>d__41(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	[Serializable]
	public class Kind
	{
		public GameObject prefab;

		public float chance;

		public Vector3 lie;

		public float lift;
	}

	[Serializable]
	public class Spot
	{
		public Kind kind;

		public Vector3 at;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<Kind, bool> <>9__34_0;

		public static Func<Kind, GillaItem> <>9__34_1;

		public static Func<GillaItem, string> <>9__34_2;

		public static Func<IGrouping<string, GillaItem>, (string, int)> <>9__34_3;

		public static Func<(string, int), int> <>9__34_4;

		public static Func<(string, int), string> <>9__34_5;

		public static Predicate<GameObject> <>9__37_0;

		public static Func<Kind, bool> <>9__46_0;

		public static Func<Kind, float> <>9__46_1;

		internal bool <Prices>b__34_0(Kind k)
		{
			return false;
		}

		internal GillaItem <Prices>b__34_1(Kind k)
		{
			return null;
		}

		internal string <Prices>b__34_2(GillaItem i)
		{
			return null;
		}

		internal (string, int) <Prices>b__34_3(IGrouping<string, GillaItem> g)
		{
			return default;
		}

		internal int <Prices>b__34_4((string, int) p)
		{
			return 0;
		}

		internal string <Prices>b__34_5((string, int) p)
		{
			return null;
		}

		internal bool <Update>b__37_0(GameObject go)
		{
			return false;
		}

		internal bool <Pick>b__46_0(Kind k)
		{
			return false;
		}

		internal float <Pick>b__46_1(Kind k)
		{
			return 0f;
		}
	}

	public Kind[] kinds;

	public Vector3[] places;

	public int most;

	public int first;

	public Vector2 every;

	public float lasts;

	public Kind keycard;

	public Vector3 keycardAt;

	public Spot[] spots;

	public float spotRefill;

	private static GillaItemDirector <Instance>k__BackingField;

	private const float Apart = default(float);

	private const float Unseen = default(float);

	private const float KeycardEvery = default(float);

	private const float SpotHolds = default(float);

	public const float Settle = default(float);

	private readonly List<GameObject> local;

	private float offlineFor;

	private float nextAt;

	private float nextKeycard;

	private float nextCard;

	private float joinedAt;

	private float[] spotGone;

	private NetworkRunner joined;

	private GillaItem card;

	public static GillaItemDirector Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public GillaItem YourCard => null;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public (string, int)[] Prices()
	{
		return null;
	}

	public static bool AnyoneNear(Vector3 p, float within = default(float))
	{
		return false;
	}

	private static float Nearest(Vector3 p)
	{
		return 0f;
	}

	private void Update()
	{
	}

	private void MakeCard()
	{
	}

	private void ThrowAwayCard()
	{
	}

	private void Spots(NetworkRunner runner)
	{
	}

	public bool OnSpot(Vector3 p)
	{
		return false;
	}

	public bool Stays(GillaItem item)
	{
		return false;
	}

	private void ClearLocal()
	{
	}

	private bool Due(bool online)
	{
		return false;
	}

	private int Lying(bool online)
	{
		return 0;
	}

	private Kind Pick()
	{
		return null;
	}

	private bool PlaceFor(out Vector3 at)
	{
		at = default;
		return false;
	}

	private GillaItem Make(NetworkRunner runner, Kind kind, Vector3? place)
	{
		return null;
	}

	public GillaItem MakeNow(int k, Vector3 at)
	{
		return null;
	}

	private bool <Spots>b__40_0(GillaItem i)
	{
		return false;
	}
}
public class GillaItemNet : NetworkBehaviour, !0, !!0
{
	public GillaItem item;

	private PlayerRef _Holder;

	private PlayerRef _LastHolder;

	private NetworkBool _Gone;

	private float _GoneAt;

	private float _Stirred;

	private int _Eats;

	private byte _EatenBy;

	private PlayerRef _PaidTo;

	private byte _InHand;

	private Vector3 _InHandAt;

	private Quaternion _InHandTurn;

	private const float GoneFor = default(float);

	private int seenEats;

	private float nextClaim;

	private float knockCool;

	private Vector3 lastAt;

	private Vector3 lastVelocity;

	private PlayerRef Holder
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private PlayerRef LastHolder
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkBool Gone
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float GoneAt
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float Stirred
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private int Eats
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte EatenBy
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private PlayerRef PaidTo
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private byte InHand
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private Vector3 InHandAt
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private Quaternion InHandTurn
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool Live => false;

	public bool HeldByOther => false;

	public bool PaysMe => false;

	public bool HeldLastByMe => false;

	public override void Spawned()
	{
	}

	public void TakeOver()
	{
	}

	public void Swallowed(int recycler)
	{
	}

	public void StateAuthorityChanged()
	{
	}

	public void RemoveFromRoom()
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	public override void Render()
	{
	}

	private void Knock()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Glue()
	{
	}

	private void Update()
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}
}
public class GillaKeycardReader : MonoBehaviour
{
	private sealed class <>c__DisplayClass45_0
	{
		public GillaItemDirector <>4__this;

		public bool online;

		internal bool <Lying>b__0(GillaItem i)
		{
			return false;
		}
	}

	public GillaDoor door;

	public Renderer strip;

	public float reach;

	public float handReach;

	public float stayOpen;

	public AudioClip acceptSound;

	public AudioClip denySound;

	public Color lockedColour;

	public Color openColour;

	private static readonly int BaseColorId;

	private const float Again = default(float);

	private MaterialPropertyBlock block;

	private int shown;

	private bool touching;

	private float nextTry;

	private float openSince;

	public bool ShowsOpen => false;

	private void Update()
	{
	}

	private bool CardHere()
	{
		return false;
	}

	private bool HandHere(GorillaLocomotion.Player gt)
	{
		return false;
	}

	private bool SomeoneInDoorway()
	{
		return false;
	}

	private void Beep(AudioClip clip, float buzz)
	{
	}

	private void Show(bool open)
	{
	}

	private bool <SomeoneInDoorway>g__In|21_0(Vector3 p, ref GillaLeaderboard.<>c__DisplayClass21_0 P_1)
	{
		return false;
	}
}
public class GillaLeaderboard : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass21_0
	{
		public Vector3 foot;

		public GillaKeycardReader <>4__this;

		public Vector3 side;
	}

	public enum Page
	{
		// error: enumerator has no value
		Lobby,
		// error: enumerator has no value
		Friends,
		// error: enumerator has no value
		Pending,
		// error: enumerator has no value
		Blocked,
		// error: enumerator has no value
		News
	}

	public struct Row
	{
		public string name;

		public string id;

		public string uid;

		public int level;

		public Color32 colour;

		public bool you;
	}

	private struct Entry
	{
		public string id;

		public string name;

		public string info;

		public string left;

		public string right;

		public Color32 colour;

		public int level;

		public bool you;

		public bool dim;

		public bool muted;

		public GillaFriends.Friend friend;
	}

	public const int Rows = default(int);

	public const int W = default(int);

	public const int H = default(int);

	public const int RowTop = default(int);

	public const int RowStep = default(int);

	public static readonly string[] Reasons;

	public static readonly string[] Keys;

	public static readonly string[] Titles;

	public static readonly string[] LeftWords;

	public static readonly string[] RightWords;

	public const float Hold = default(float);

	public Renderer screen;

	public PressKey[] leftKeys;

	public PressKey[] rightKeys;

	public PressKey[] muteKeys;

	public PressKey[] reportKeys;

	public PressKey[] reasonKeys;

	public GameObject reasonPanel;

	public PressKey[] pageKeys;

	public PressKey offlineKey;

	public GameObject pagePanel;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip sentSound;

	public AudioClip nopeSound;

	public AudioClip doneSound;

	public AudioClip pageSound;

	public ScrollDrum drum;

	public float watchFrom;

	public Page page;

	public static List<Row> Preview;

	private static string <LastReport>k__BackingField;

	public static bool ShotKeys;

	private static readonly int BaseMap;

	private static readonly HashSet<string> reported;

	private const int LevelRight = default(int);

	private readonly List<Row> rows;

	private readonly List<Entry> entries;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string shown;

	private float nextRefresh;

	private float pickUntil;

	private float saidAt;

	private Row picking;

	private int chosen;

	private float sendAt;

	public const float ChangeFor = default(float);

	private string said;

	private int top;

	private readonly float[] heldSince;

	private readonly bool[] spent;

	public static string LastReport
	{
		get
		{
			return <LastReport>k__BackingField;
		}
		private set
		{
			<LastReport>k__BackingField = value;
		}
	}

	public int Top => 0;

	public IReadOnlyList<Row> Shown => null;

	private static void Forget()
	{
	}

	public static bool Reported(string id)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	public void Refresh()
	{
	}

	private bool Target(PressKey[] keys, PressKey key, out Row row)
	{
		row = default;
		return false;
	}

	private void Sound(AudioClip clip, PressKey key, float volume)
	{
	}

	private void OnMute(PressKey key)
	{
	}

	private static bool MutedRow(string id, string uid)
	{
		return false;
	}

	private void OnReport(PressKey key)
	{
	}

	private void OnReason(PressKey key)
	{
	}

	private void SendReport(PressKey key)
	{
	}

	private void OnPage(PressKey key)
	{
	}

	private void OnOffline(PressKey key)
	{
	}

	private void Say(string words)
	{
	}

	private bool Holds()
	{
		return false;
	}

	private float Held(int row)
	{
		return 0f;
	}

	private void Act(int row, bool right, PressKey key)
	{
	}

	private void ShowKeys()
	{
	}

	private static void Out(PressKey key, bool on)
	{
	}

	private static void KeyShows(PressKey key, string does)
	{
	}

	private void Gather()
	{
	}

	private static string NameOf(string id, string kept)
	{
		return null;
	}

	private static string Ago(long ms)
	{
		return null;
	}

	private void Redraw(bool force)
	{
	}

	private string Empty()
	{
		return null;
	}

	private string Fits(int width, string[] tries)
	{
		return null;
	}

	private string Cut(string s, int width)
	{
		return null;
	}

	private static int Measure(ScreenFont font, string s, int scale)
	{
		return 0;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
	}

	private void Fill(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void OnDestroy()
	{
	}
}
public static class GillaLevel
{
	private const string SaveKey = null;

	private static bool loaded;

	private static int xp;

	private static Action m_Changed;

	private static Action<int, int> m_Gained;

	public static int Xp => 0;

	public static int Level => 0;

	public static int IntoLevel => 0;

	public static int ForNext => 0;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<int, int> Gained
	{
		add
		{
		}
		remove
		{
		}
	}

	public static int Need(int level)
	{
		return 0;
	}

	public static int TotalFor(int level)
	{
		return 0;
	}

	private static int LevelAt(int total)
	{
		return 0;
	}

	public static int ForYou(int xp)
	{
		return 0;
	}

	public static int Add(int amount, bool quiet = default(bool), bool boost = default(bool))
	{
		return 0;
	}

	public static void Adopt(int total)
	{
	}

	private static void Load()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaLevelPanel : MonoBehaviour
{
	public Renderer screen;

	public PressKey[] tabKeys;

	public PressKey[] buyKeys;

	public GameObject buyGroup;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip buySound;

	public AudioClip nopeSound;

	public AudioClip levelUpSound;

	public AudioClip tabSound;

	public const int W = default(int);

	public const int H = default(int);

	public const int Rewards = default(int);

	public const int Buy = default(int);

	public static readonly int[] RowTops;

	public const int RowHeight = default(int);

	public static readonly int[] RowXp;

	public const int TabTop = default(int);

	public const int TabHeight = default(int);

	public const int TabLeft = default(int);

	public const int TabWidth = default(int);

	public const int TabGap = default(int);

	public const int MostAtOnce = default(int);

	public static bool NoServerForTest;

	private static readonly int BaseMap;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string shown;

	private string said;

	private float sayUntil;

	private bool sayBad;

	private int tab;

	public int Tab => 0;

	public static int ToNextLevel => 0;

	private static void Fresh()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnChanged()
	{
	}

	private void Update()
	{
	}

	public void ShowTab(int which)
	{
	}

	private void ShowKeys()
	{
	}

	private void OnTab(PressKey key)
	{
	}

	private void OnBuy(PressKey key)
	{
	}

	public static int BuyXp(int xp)
	{
		return 0;
	}

	public void Refresh()
	{
	}

	private void Redraw(bool force)
	{
	}

	private static string Label(string monster)
	{
		return null;
	}

	private static int Measure(ScreenFont font, string s, int scale)
	{
		return 0;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
	}

	private void Fill(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaLimp : MonoBehaviour
{
	private const float EaseBack = default(float);

	private const float NoWordAfter = default(float);

	private NetworkApe who;

	private ApeAvatarDriver driver;

	private GillaCorpse limp;

	private Transform[] real;

	private Transform[] copied;

	private Vector3[] startedAt;

	private Vector3[] posedAt;

	private Vector3[] drawnAt;

	private Vector3[] easedAt;

	private Quaternion[] startedTurned;

	private Quaternion[] posedTurned;

	private Quaternion[] drawnTurned;

	private Quaternion[] easedTurned;

	private bool heard;

	private bool pushed;

	private Vector3 way;

	private float since;

	private float easing;

	public bool IsDown => false;

	public Vector3 Eyes => default;

	public Vector3 Middle => default;

	public Vector3 Front => default;

	public Vector3 Going => default;

	public Vector3 Way => default;

	public Vector3 Hand(bool right)
	{
		return default;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void Begin(Vector3 going)
	{
	}

	public void End(bool ease)
	{
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	private void PutBackPosed()
	{
	}
}
public class GillaLinkButton : MonoBehaviour
{
	public string url;

	public float hold;

	public Transform fill;

	public AudioClip openSound;

	public bool store;

	private Action m_Opened;

	public static Action<GillaLinkButton> OpenInstead;

	private const float Again = default(float);

	private const float Drain = default(float);

	private PressKey key;

	private Collider box;

	private float next;

	private float held;

	private bool spent;

	public float Held => 0f;

	public event Action Opened
	{
		add
		{
		}
		remove
		{
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void Pressed(PressKey _)
	{
	}

	private void Show()
	{
	}

	private bool MouseOn()
	{
		return false;
	}

	private void Open()
	{
	}

	public static void OpenStore(string web)
	{
	}
}
public class GillaLivCamera : MonoBehaviour, !0
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Comparison<GillaLeaderboard.Row> <>9__87_0;

		public static Comparison<GillaFriends.Friend> <>9__87_1;

		internal int <Gather>b__87_0(GillaLeaderboard.Row p, GillaLeaderboard.Row q)
		{
			return 0;
		}

		internal int <Gather>b__87_1(GillaFriends.Friend a, GillaFriends.Friend b)
		{
			return 0;
		}
	}

	public enum Mode
	{
		// error: enumerator has no value
		Selfie,
		// error: enumerator has no value
		FirstPerson,
		// error: enumerator has no value
		ThirdPerson
	}

	private sealed class <>c__DisplayClass236_0
	{
		public LckResult r;

		public GillaLivCamera <>4__this;

		internal void <Started>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass237_0
	{
		public LckResult r;

		public GillaLivCamera <>4__this;

		internal void <Stopped>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass238_0
	{
		public GillaLivCamera <>4__this;

		public LckResult<RecordingData> r;

		internal void <Saved>b__0()
		{
		}
	}

	public Renderer body;

	public int screenSlot;

	public int tallySlot;

	public Transform selfieEye;

	public Transform selfieAim;

	public Transform lensEye;

	public Transform lensAim;

	public Transform upMark;

	public Transform seat;

	public Transform seatAim;

	public Transform seatUp;

	public PressKey[] keys;

	public TextAsset titleFont;

	public TextAsset textFont;

	public LckQualityConfig quality;

	public AudioClip startSound;

	public AudioClip saveSound;

	public AudioClip shutterSound;

	public const int W = default(int);

	public const int H = default(int);

	public static readonly RectInt Preview;

	public static readonly RectInt PortraitPreview;

	public static readonly (string, RectInt)[] Buttons;

	private static GillaLivCamera <Yours>k__BackingField;

	private bool <MadeKeys>k__BackingField;

	private string <LastSaved>k__BackingField;

	private int <PhotosSaved>k__BackingField;

	private int <VideosSaved>k__BackingField;

	private int <PressesRefused>k__BackingField;

	private string <LastRefusal>k__BackingField;

	private const string MonitorName = null;

	private const float WakeNear = default(float);

	private const float HomeFar = default(float);

	private const float HomeAfter = default(float);

	private const float DockSnap = default(float);

	private const float FollowAfter = default(float);

	private const int FovMin = default(int);

	private const int FovMax = default(int);

	private const int FovStep = default(int);

	private const int SmoothMost = default(int);

	private const float DistMin = default(float);

	private const float DistMax = default(float);

	private const float DistStep = default(float);

	private const float ThirdHeight = default(float);

	private static readonly int BaseMap;

	private static readonly int PreviewTex;

	private static readonly int PreviewOn;

	private static readonly int PreviewBox;

	private static readonly int BaseColor;

	private static ILckService service;

	private static string trouble;

	private static bool started;

	private GillaItem item;

	private GillaLivLens lens;

	private bool docked;

	private bool awake;

	private bool wasHeld;

	private bool hooked;

	private bool monitorOn;

	private bool activeSet;

	private bool presetDone;

	private bool dirty;

	private int startedIn;

	private float farSince;

	private float noticeUntil;

	private float flashUntil;

	private float pressedUntil;

	private float nextDraw;

	private string notice;

	private string pressedId;

	private Color32[] noticeColours;

	private Mode mode;

	private readonly int[] fov;

	private readonly int[] smooth;

	private float distance;

	private bool selfieBack;

	private bool thirdFront;

	private bool mic;

	private bool portrait;

	private List<QualityOption> options;

	private int qualityAt;

	private Vector3 deviceFront;

	private Vector3 deviceUp;

	private Vector3 lensPos;

	private Quaternion lensRot;

	private bool lensPlaced;

	private RenderTexture seen;

	private Texture2D tex;

	private Color32[] px;

	private string shown;

	private ScreenFont title;

	private ScreenFont text;

	private MaterialPropertyBlock screenBlock;

	private MaterialPropertyBlock tallyBlock;

	private readonly Queue<Action> later;

	private const int Trail = default(int);

	private const float PokeFastest = default(float);

	private const float InFrontBefore = default(float);

	private const float RunningFrom = default(float);

	private const float LookBack = default(float);

	private readonly Vector3[,] tipTrail;

	private readonly float[] trailTime;

	private int trailHead;

	private int trailCount;

	private Transform[] tips;

	private Rigidbody you;

	private const float RecallAhead = default(float);

	private const float RecallBelow = default(float);

	private const float RecallTime = default(float);

	private float flyT;

	private const float TapLongest = default(float);

	private const float GripOpenUnder = default(float);

	private bool equipped;

	private bool hidden;

	private bool xWas;

	private bool xSpoilt;

	private bool recNow;

	private float xDownAt;

	private readonly List<Renderer> hiddenLooks;

	private static readonly List<UnityEngine.XR.InputDevice> lefts;

	private Camera eyesCam;

	private UniversalAdditionalCameraData eyesData;

	private const float ThirdTurnTime = default(float);

	private Vector3 thirdOffset;

	private Renderer[] ownLooks;

	private static int solidMask;

	private static int firstPersonLayer;

	private static int mirrorOnlyLayer;

	private static int rigLayer;

	private Vector3 flyFrom;

	private Vector3 flyTo;

	private Quaternion flyFromTurn;

	private Quaternion flyToTurn;

	private static readonly Color32[] Silver;

	private static readonly Color32[] Milk;

	private static readonly Color32[] Orange;

	private static readonly Color32[] Lime;

	private static readonly Color32[] Grey;

	private static readonly Color32[] Dim;

	private static readonly Color32[] Red;

	private static readonly Color32 Shadow;

	private static readonly Color32 Clear;

	private static readonly Color32 ButtonFill;

	private static readonly Color32 ButtonLit;

	private static readonly Color32 PickedFill;

	private static readonly Color32 RecFill;

	private static readonly Color32 Band;

	private int dockedIn;

	public bool Docked => false;

	public bool IsAwake => false;

	public bool Hidden => false;

	public bool Equipped => false;

	public static GillaLivCamera Yours
	{
		get
		{
			return <Yours>k__BackingField;
		}
		private set
		{
			<Yours>k__BackingField = value;
		}
	}

	public Mode Filming => (Mode)0;

	public bool Flipped => false;

	public int Fov => 0;

	public float Distance => 0f;

	public int Smoothing => 0;

	public bool Mic => false;

	public bool Portrait => false;

	public RectInt Picture => default;

	public bool MadeKeys
	{
		get
		{
			return <MadeKeys>k__BackingField;
		}
		private set
		{
			<MadeKeys>k__BackingField = value;
		}
	}

	public string QualityName => null;

	public bool Recording => false;

	public string Notice => null;

	public GillaLivLens Lens => null;

	public RenderTexture PreviewTexture => null;

	public Texture2D Page => null;

	public string Trouble => null;

	public string LastSaved
	{
		get
		{
			return <LastSaved>k__BackingField;
		}
		private set
		{
			<LastSaved>k__BackingField = value;
		}
	}

	public int PhotosSaved
	{
		get
		{
			return <PhotosSaved>k__BackingField;
		}
		private set
		{
			<PhotosSaved>k__BackingField = value;
		}
	}

	public int VideosSaved
	{
		get
		{
			return <VideosSaved>k__BackingField;
		}
		private set
		{
			<VideosSaved>k__BackingField = value;
		}
	}

	public int PressesRefused
	{
		get
		{
			return <PressesRefused>k__BackingField;
		}
		private set
		{
			<PressesRefused>k__BackingField = value;
		}
	}

	public string LastRefusal
	{
		get
		{
			return <LastRefusal>k__BackingField;
		}
		private set
		{
			<LastRefusal>k__BackingField = value;
		}
	}

	public static bool CanRecordHere => false;

	public string MonitorId => null;

	public (byte, Vector3, Quaternion) ForOthers()
	{
		return default;
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private static Color32 G(byte v)
	{
		return default;
	}

	private static void Fresh()
	{
	}

	private void Awake()
	{
	}

	private void AddMissingKeys()
	{
	}

	private static int Index(string id)
	{
		return 0;
	}

	private static Vector2 Middle(string id)
	{
		return default;
	}

	private void OnDestroy()
	{
	}

	public void Dock()
	{
	}

	private (Transform, Transform, Transform) SeatHere()
	{
		return default;
	}

	public void ComeToYou(bool now = default(bool))
	{
	}

	private void Fly()
	{
	}

	public void GoHome()
	{
	}

	private void Update()
	{
	}

	private void LetGo()
	{
	}

	private static void ReadLeft(out bool x, out float grip)
	{
		x = default;
		grip = default;
	}

	private void XInput(bool down, float grip)
	{
	}

	public void XInputForTest(bool down, float grip)
	{
	}

	public void TapX()
	{
	}

	private void Hide()
	{
	}

	private void Show()
	{
	}

	private void Showing(bool on)
	{
	}

	private void SetAwake(bool on)
	{
	}

	private ILckService Service()
	{
		return null;
	}

	private void Ready()
	{
	}

	private void Hook(bool on)
	{
	}

	private void Later(Action a)
	{
	}

	private void Started(LckResult r)
	{
	}

	private void Stopped(LckResult r)
	{
	}

	private void Saved(LckResult<RecordingData> r)
	{
	}

	private void PhotoSaved(LckResult r)
	{
	}

	private void LowStorage(LckResult r)
	{
	}

	private static string Short(LckResult r, string doing)
	{
		return null;
	}

	private static bool Ok(LckResult<bool> r)
	{
		return false;
	}

	private void Sound(AudioClip clip)
	{
	}

	public void SetRenderTexture(RenderTexture renderTexture)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void BeforeCamera(ScriptableRenderContext context, Camera c)
	{
	}

	private void AfterCamera(ScriptableRenderContext context, Camera c)
	{
	}

	private void OnKey(PressKey key)
	{
	}

	private bool AllowPress(PressKey key, int hand)
	{
		return false;
	}

	private bool Refuse(string why)
	{
		return false;
	}

	private void Trace()
	{
	}

	private bool Meant(int h, PressKey key)
	{
		return false;
	}

	public void FingertipsForTest(Transform[] t)
	{
	}

	public void Press(string id)
	{
	}

	private void Orient(bool tall)
	{
	}

	private static CameraTrackDescriptor Oriented(CameraTrackDescriptor d, bool tall)
	{
		return default;
	}

	private void Switch(Mode to)
	{
	}

	private void NextQuality()
	{
	}

	private void Photo()
	{
	}

	private void Record()
	{
	}

	private void Say(string words, Color32[] colours, float seconds)
	{
	}

	private void LateUpdate()
	{
	}

	public float LensFov()
	{
		return 0f;
	}

	private static int Solid()
	{
		return 0;
	}

	private void Tally(bool recording)
	{
	}

	private string Seconds(TimeSpan t)
	{
		return null;
	}

	private void Redraw()
	{
	}

	private void DrawStandby()
	{
	}

	private void DrawCamera(bool live, bool recording, string time, bool blink, string pressed, bool flash)
	{
	}

	private void Button(RectInt box, Color32 fill, bool down)
	{
	}

	private void Outline(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void Stepper(int i, string value, string pressed)
	{
	}

	private void Foot(int i, string name, string value, Color32[] colours, string pressed)
	{
	}

	private void Round(int x, int y, int size)
	{
	}

	private int Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
		return 0;
	}

	private void <LowStorage>b__240_0()
	{
	}
}
public class GillaLivCameraRemote : MonoBehaviour
{
	private static readonly Dictionary<int, GillaLivCameraRemote> byPlayer;

	private static ScreenFont titleFont;

	private static ScreenFont textFont;

	private static TextAsset titleFrom;

	private static TextAsset textFrom;

	private static readonly int BaseMap;

	private static readonly int PreviewOn;

	private static readonly int BaseColor;

	private const int W = default(int);

	private const int H = default(int);

	private const float FarthestInHand = default(float);

	private const float FarthestOut = default(float);

	private const int LongestName = default(int);

	private static readonly Color32[] Silver;

	private static readonly Color32[] Orange;

	private static readonly Color32[] Lime;

	private static readonly Color32[] Red;

	private static readonly Color32 Shadow;

	private int player;

	private Func<bool, Transform> handOf;

	private readonly List<Renderer> looks;

	private Renderer body;

	private int screenSlot;

	private int tallySlot;

	private byte state;

	private Vector3 at;

	private Quaternion turn;

	private string whose;

	private bool shown;

	private Texture2D page;

	private Color32[] px;

	private string pageSays;

	private MaterialPropertyBlock screenBlock;

	private MaterialPropertyBlock tallyBlock;

	public static IReadOnlyCollection<GillaLivCameraRemote> All => null;

	public int Player => 0;

	public bool Shown => false;

	public byte State => 0;

	public Texture2D Page => null;

	public string PageSays => null;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private static Color32 G(byte v)
	{
		return default;
	}

	private static void Fresh()
	{
	}

	public static GillaLivCameraRemote Of(int player, Func<bool, Transform> handOf)
	{
		return null;
	}

	public static void Drop(int player)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void CopyLooks(GillaLivCamera source)
	{
	}

	private static float Nonzero(float f)
	{
		return 0f;
	}

	public void Set(byte said, Vector3 where, Quaternion how, string name)
	{
	}

	private void Show(bool on)
	{
	}

	private void Place()
	{
	}

	private static bool Real(Vector3 v)
	{
		return false;
	}

	private static bool Real(Quaternion q)
	{
		return false;
	}

	private void Screen()
	{
	}

	private static string Clean(string name)
	{
		return null;
	}

	private void Line(ScreenFont font, int y, string text, ShiftAuth.Style style)
	{
	}

	private void Tally()
	{
	}

	public bool On(Transform target, float mm, float degrees, out float offBy, out float turnedBy)
	{
		offBy = default;
		turnedBy = default;
		return false;
	}
}
public class GillaLivDock : MonoBehaviour
{
	public Transform seat;

	public Transform seatAim;

	public Transform seatUp;

	private static readonly List<GillaLivDock> on;

	public static IReadOnlyList<GillaLivDock> On => null;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
public class GillaLivLens : MonoBehaviour, !!0
{
	public const string Id = null;

	private Camera <Cam>k__BackingField;

	private UniversalAdditionalCameraData <Data>k__BackingField;

	public Camera Cam
	{
		get
		{
			return <Cam>k__BackingField;
		}
		private set
		{
			<Cam>k__BackingField = value;
		}
	}

	public UniversalAdditionalCameraData Data
	{
		get
		{
			return <Data>k__BackingField;
		}
		private set
		{
			<Data>k__BackingField = value;
		}
	}

	public string CameraId => null;

	public static GillaLivLens Make()
	{
		return null;
	}

	public static UniversalAdditionalCameraData Configure(Camera cam, bool post)
	{
		return null;
	}

	public static RenderTexture TargetLike(int width, int height)
	{
		return null;
	}

	private void OnDestroy()
	{
	}

	public void ActivateCamera(RenderTexture renderTexture)
	{
	}

	public void DeactivateCamera()
	{
	}

	public Camera GetCameraComponent()
	{
		return null;
	}
}
public class GillaLoading : MonoBehaviour
{
	private sealed class <>c__DisplayClass239_0
	{
		public GillaLivCamera <>4__this;

		public LckResult r;

		internal void <PhotoSaved>b__0()
		{
		}
	}

	public struct Words
	{
		public GillaIntegrity.Verdict verdict;

		public string status;

		public string latest;

		public string message;

		public string codes;

		public float progress;

		public int build;
	}

	public Transform head;

	public Transform panel;

	public Renderer picture;

	public Renderer words;

	public TextAsset titleFont;

	public TextAsset textFont;

	public string next;

	public AudioSource intro;

	public GillaTerms terms;

	private const float Distance = default(float);

	private const float Settle = default(float);

	private const float PlaceFor = default(float);

	private const int FramesBeforeLoad = default(int);

	private const float ExitTime = default(float);

	private const float MinShown = default(float);

	private static readonly float[] StepAt;

	private const double Lead = default(double);

	private const float TurnAfter = default(float);

	private static readonly int[] Steps;

	private const int SourceSize = default(int);

	private const int W = default(int);

	private const int H = default(int);

	private static readonly Color32[] Blue;

	private static readonly Color32[] Milk;

	private static readonly Color32[] Gold;

	private static readonly Color32[] Red;

	private static readonly Color32[] Grey;

	private static readonly Color32 BarOff;

	private static readonly Color32 Clear;

	private static readonly int CellsId;

	private static readonly int LodId;

	private static readonly int LevelsId;

	private static readonly int GainId;

	private static readonly int RevealId;

	private static readonly int GlitchId;

	private static readonly int BandId;

	private static readonly int TintId;

	private static readonly int MainTexId;

	private AsyncOperation load;

	private float started;

	private float exitAt;

	private float termsAt;

	private float shownProgress;

	private float yaw;

	private float height;

	private bool going;

	private bool placed;

	private bool queued;

	private double introAt;

	private Material pictureMat;

	private Material wordsMat;

	private Texture2D tex;

	private Color32[] px;

	private ScreenFont title;

	private ScreenFont text;

	private string drawn;

	private static int lobbyFrames;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private IEnumerator Start()
	{
		return null;
	}

	private void Update()
	{
	}

	private static void LobbyIn(Scene scene, LoadSceneMode mode)
	{
	}

	private static void LobbyFrame()
	{
	}

	private void LateUpdate()
	{
	}

	public void Preview(float t, float exitAt, Words w)
	{
	}

	private void Show(float t, float exitAt, Words w)
	{
	}

	private static Material Mat(Renderer r, ref Material own)
	{
		return null;
	}

	private static float Hash(float n)
	{
		return 0f;
	}

	private void Draw(Words w)
	{
	}

	private static string Fit(string line)
	{
		return null;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaMapVote : MonoBehaviour
{
	private sealed class <Start>d__58 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaLoading <>4__this;

		private int <i>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Start>d__58(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	[Serializable]
	public class MapEntry
	{
		public string label;

		public Texture2D preview;

		public Texture2D cover;

		public Transform[] apeSpawns;

		public Transform monsterSpawn;
	}

	internal class Canvas
	{
		private readonly int w;

		private readonly int h;

		private readonly Texture2D tex;

		private readonly Color32[] px;

		private readonly Renderer screen;

		private readonly MaterialPropertyBlock block;

		public Canvas(Renderer r, int width, int height)
		{
		}

		public void Clear(Color32 a, Color32 b)
		{
		}

		public void Set(int x, int y, Color32 c)
		{
		}

		public void Fill(RectInt r, Color32 c)
		{
		}

		public void Outline(RectInt r, Color32 c)
		{
		}

		public void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
		{
		}

		public void Picture(Color32[] src, int sw, int sh, int x, int y, int scale, float bright)
		{
		}

		public Texture2D Bake()
		{
			return null;
		}

		public void Show()
		{
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<Renderer, Canvas> <>9__65_0;

		public static Func<MapEntry, Color32[]> <>9__65_1;

		public static Func<MapEntry, bool> <>9__67_0;

		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__105_1;

		public static Func<int, int> <>9__105_2;

		public static Func<KeyValuePair<PlayerRef, byte>, bool> <>9__106_0;

		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__106_1;

		public static Func<int, int> <>9__106_2;

		internal Canvas <OnEnable>b__65_0(Renderer r)
		{
			return null;
		}

		internal Color32[] <OnEnable>b__65_1(MapEntry m)
		{
			return null;
		}

		internal bool <LeftMode>b__67_0(MapEntry m)
		{
			return false;
		}

		internal int <MonsterIndex>b__105_1(KeyValuePair<PlayerRef, byte> kv)
		{
			return 0;
		}

		internal int <MonsterIndex>b__105_2(int i)
		{
			return 0;
		}

		internal bool <ApeNumber>b__106_0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}

		internal int <ApeNumber>b__106_1(KeyValuePair<PlayerRef, byte> kv)
		{
			return 0;
		}

		internal int <ApeNumber>b__106_2(int i)
		{
			return 0;
		}
	}

	private sealed class <>c__DisplayClass105_0
	{
		public GillaModeRound round;

		internal bool <MonsterIndex>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	public MapEntry[] maps;

	public PressKey[] panels;

	public Renderer[] panelScreens;

	public Renderer[] panelCovers;

	public Renderer board;

	public Transform lobby;

	public NetworkObject roundPrefab;

	public TextAsset titleFont;

	public TextAsset textFont;

	public string monsterName;

	public AudioClip tickSound;

	public AudioClip startSound;

	public AudioClip apesWinSound;

	private static GillaMapVote <Instance>k__BackingField;

	private string <ShownLine>k__BackingField;

	private string <ShownWords>k__BackingField;

	public const string TheirTurnLine = null;

	public const string TheirTurnLineTwo = null;

	private const string TheirTurn = null;

	private const int PW = default(int);

	private const int PH = default(int);

	private const int BW = default(int);

	private const int BH = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Lit;

	private static readonly Color32 Mid;

	private static readonly Color32 Low;

	private static readonly Color32 Picked;

	private static readonly Color32 Grey;

	private static readonly Color32[] HeadText;

	private static readonly Color32[] WhiteText;

	private static readonly Color32[] PickedText;

	private static readonly Color32[] DimText;

	private Canvas boardCanvas;

	private Canvas[] panelCanvas;

	private Color32[][] pictures;

	private ScreenFont title;

	private ScreenFont text;

	private int seenRound;

	private int lastTick;

	private int paidRound;

	private GillaModeRound seenIn;

	private byte seenPhase;

	private bool inHunt;

	private bool becameMonster;

	private bool outOfIt;

	private bool infected;

	private float nextCheck;

	private float nextDraw;

	private string drawn;

	private static int <RoundsPlayed>k__BackingField;

	public const string TogetherIn = null;

	private const int Solid = default(int);

	public const float MonsterApart = default(float);

	public const float DoorStep = default(float);

	private const int MostLamps = default(int);

	private static readonly Vector3[] Around;

	private static readonly string[] GillaFigure;

	private static readonly Color32 MonsterRed;

	private static readonly Color32 MonsterFace;

	private static readonly Color32 GillaWhite;

	private static readonly Color32 GillaFace;

	private static readonly Color32 Infected;

	private static readonly Color32 InfectedFace;

	private static MaterialPropertyBlock coverBlock;

	private static readonly int BaseColor;

	public static GillaMapVote Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public string ShownLine
	{
		get
		{
			return <ShownLine>k__BackingField;
		}
		private set
		{
			<ShownLine>k__BackingField = value;
		}
	}

	public string ShownWords
	{
		get
		{
			return <ShownWords>k__BackingField;
		}
		private set
		{
			<ShownWords>k__BackingField = value;
		}
	}

	public static int RoundsPlayed
	{
		get
		{
			return <RoundsPlayed>k__BackingField;
		}
		private set
		{
			<RoundsPlayed>k__BackingField = value;
		}
	}

	public static bool OutOfHunt => false;

	public static bool InHunt => false;

	public static bool HuntingApes => false;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void LeftMode()
	{
	}

	private void Update()
	{
	}

	private void MakeRound(NetworkRunner runner)
	{
	}

	public void VoteFor(int map)
	{
	}

	private void OnPanel(PressKey key)
	{
	}

	public static int ModeOf(int panel, int count)
	{
		return 0;
	}

	public static string ModeLabel(int mode)
	{
		return null;
	}

	public void PickMode(int mode)
	{
	}

	private void Follow(GillaModeRound round)
	{
	}

	private void PlayedOne(GillaModeRound round, PlayerRef me)
	{
	}

	public static Vector3 Beside(Vector3 spawn, int number)
	{
		return default;
	}

	public Pose MonsterStart(MapEntry map, int number, int apes)
	{
		return default;
	}

	private static bool Standing(Vector3 floor, Vector3 from, bool offWalls, out Vector3 at)
	{
		at = default;
		return false;
	}

	private static Vector3 Clearest(Vector3 at)
	{
		return default;
	}

	private static Vector3 Flat(Vector3 v)
	{
		return default;
	}

	private void GoIn(GillaModeRound round, bool hunter, int number)
	{
	}

	private void ComeBack()
	{
	}

	private void OnDying()
	{
	}

	private void OnDied()
	{
	}

	private void Infect(GillaModeRound round)
	{
	}

	private static bool Hunts(GillaModeRound round)
	{
		return false;
	}

	private void Announce(GillaModeRound round)
	{
	}

	private static int MonsterIndex(GillaModeRound round, PlayerRef me)
	{
		return 0;
	}

	private static int ApeNumber(GillaModeRound round, PlayerRef me)
	{
		return 0;
	}

	private int MonsterNumber()
	{
		return 0;
	}

	private void Draw(GillaModeRound round)
	{
	}

	private static string Clock(int seconds)
	{
		return null;
	}

	private static void Figure(Canvas c, string[] rows, int x, int y, int scale, Color32 colour, Color32 face)
	{
	}

	private void DrawModePanel(Canvas c, int i, GillaModeRound round, byte myMode)
	{
	}

	public static string ChanceText(float share)
	{
		return null;
	}

	internal static bool ShowCover(Renderer quad, Texture2D cover, float bright)
	{
		return false;
	}

	internal static Color32 <DrawModePanel>g__Shade|118_0(Color32 c32, ref GillaMeta.<>c__DisplayClass118_0 P_1)
	{
		return default;
	}
}
public class GillaMeta : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass118_0
	{
		public bool open;
	}

	private class Answer
	{
		public bool done;

		public bool ok;

		public string why;

		public User user;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<Action<string>> <>9__15_3;

		internal void <Start>b__15_3(Action<string> done)
		{
		}
	}

	private sealed class <>c__DisplayClass15_0
	{
		public Answer a;

		internal void <Start>b__0(Message<PlatformInitialize> m)
		{
		}
	}

	private sealed class <>c__DisplayClass15_1
	{
		public Answer a;

		internal void <Start>b__1(Message m)
		{
		}
	}

	private sealed class <>c__DisplayClass15_2
	{
		public Answer a;

		internal void <Start>b__2(Message<User> m)
		{
		}
	}

	private sealed class <>c__DisplayClass15_3
	{
		public Action<string> done;

		internal void <Start>b__4(Message<UserProof> proof)
		{
		}
	}

	private sealed class <Await>d__17 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public Answer a;

		private float <until>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Await>d__17(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public const string AppId = null;

	private static string <Problem>k__BackingField;

	private static bool <Passed>k__BackingField;

	public const float StepTimeout = default(float);

	public const float RetryFirst = default(float);

	public const float RetryMost = default(float);

	private const float AskAgainAfter = default(float);

	public static string Problem
	{
		get
		{
			return <Problem>k__BackingField;
		}
		private set
		{
			<Problem>k__BackingField = value;
		}
	}

	public static bool Passed
	{
		get
		{
			return <Passed>k__BackingField;
		}
		private set
		{
			<Passed>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	private IEnumerator Start()
	{
		return null;
	}

	private static IEnumerator Await(Answer a)
	{
		return null;
	}

	private static string Why(Message m)
	{
		return null;
	}

	private void Update()
	{
	}
}
public static class GillaMic
{
	private sealed class <Start>d__15 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		private GillaMeta.<>c__DisplayClass15_1 <>8__1;

		private GillaMeta.<>c__DisplayClass15_2 <>8__2;

		private float <wait>5__2;

		private GillaMeta.Answer <starting>5__3;

		private float <startedAt>5__4;

		private string <problem>5__5;

		private string <said>5__6;

		private GillaMeta.Answer <user>5__7;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Start>d__15(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private const string NeverAskKey = null;

	private static bool asked;

	public static bool Allowed => false;

	public static void AskOnce()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaMinePick : NetworkBehaviour
{
	public GillaItem item;

	public int hitsPerOre;

	public Vector3 headMiddle;

	public Vector3 tip;

	public Vector3 edge;

	public Vector3 balance;

	public float strikeSpeed;

	public float clangSpeed;

	public float headReach;

	public bool sparks;

	public AudioClip[] stoneSounds;

	public AudioClip[] metalSounds;

	public float loudness;

	private const float SwingLasts = default(float);

	private const float MostSpeed = default(float);

	private Vector3 wasTip;

	private Vector3 wasEdge;

	private Vector3 swung;

	private float swungAt;

	private float clangAt;

	private bool started;

	private readonly GillaNetGuard.Holder holder;

	private const float ClangSlack = default(float);

	private const float ClangBudget = default(float);

	public int MiningDamage => 0;

	private bool Live => false;

	public float Swing => 0f;

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on)
	{
	}

	public void Hit(Vector3 at, Vector3 faces, float speed, Collider on)
	{
	}

	public bool OnHead(Vector3 at)
	{
		return false;
	}

	private static float Off(Vector3 p, Vector3 a, Vector3 b)
	{
		return 0f;
	}

	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = default(RpcInfo))
	{
	}

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard)
	{
	}

	private void Buzz(float strength, float seconds)
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Clang@Invoker612542847([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaModeButton : MonoBehaviour
{
	public string room;

	public Transform arrive;

	public Transform cap;

	public Renderer lamp;

	public float reach;

	public float travel;

	public Color readyColour;

	public Color busyColour;

	public AudioClip[] clickSounds;

	private const float Again = default(float);

	private static readonly int BaseColorId;

	private BoxCollider box;

	private Renderer shows;

	private MaterialPropertyBlock block;

	private Vector3 capRest;

	private bool touching;

	private int shown;

	private float nextPush;

	private float depth;

	private bool Busy => false;

	public bool ShowsBusy => false;

	private void Awake()
	{
	}

	private void Update()
	{
	}

	public static bool Arrival(NetworkBootstrap.Lobby kind, out Transform at)
	{
		at = null;
		return false;
	}

	public void Click()
	{
	}

	private void Show(bool busy)
	{
	}

	private int TouchingHand(GorillaLocomotion.Player gt)
	{
		return 0;
	}

	private void Push(int hand)
	{
	}
}
public class GillaModeRound : NetworkBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly GillaModeRound.<>c <>9;

		public static Action<string> <>9__4_0;

		public static Action<string> <>9__4_1;

		public static Action<string> <>9__4_2;

		internal void <AskOnce>b__4_0(string _)
		{
		}

		internal void <AskOnce>b__4_1(string _)
		{
		}

		internal void <AskOnce>b__4_2(string _)
		{
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly GillaModeRound.<>c <>9;

		public static Func<float> <>9__116_0;

		public static Func<double> <>9__117_0;

		public static Func<PlayerRef, PlayerRef> <>9__129_2;

		internal float <Begin>b__116_0()
		{
			return 0f;
		}

		internal double <PickMonsters>b__117_0()
		{
			return 0.0;
		}

		internal PlayerRef <DrawMany>b__129_2(PlayerRef p)
		{
			return default;
		}
	}

	private sealed class <>c__DisplayClass100_0
	{
		public PlayerRef besides;

		public GillaModeRound <>4__this;

		internal bool <HuntersIn>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass103_0
	{
		public int[] counts;

		public int most;

		internal bool <PickMode>b__0(int i)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass104_0
	{
		public int mode;

		public GillaModeRound <>4__this;

		internal bool <ModeVotesFor>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass112_0
	{
		public int map;

		public GillaModeRound <>4__this;

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass115_0
	{
		public int[] counts;

		public int most;

		internal bool <MapChosen>b__0(int i)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass125_0
	{
		public int n;

		public int k;

		internal double <Chances>b__0(int w)
		{
			return 0.0;
		}
	}

	private sealed class <>c__DisplayClass129_0
	{
		public Dictionary<PlayerRef, int> waited;

		public int n;

		public int k;

		public List<PlayerRef> picked;

		public HashSet<PlayerRef> due;

		public Dictionary<PlayerRef, int> next;

		public int dueAt;

		internal int <DrawMany>b__0(PlayerRef p)
		{
			return 0;
		}

		internal double <DrawMany>b__1(int w)
		{
			return 0.0;
		}

		internal int <DrawMany>b__3(PlayerRef p)
		{
			return 0;
		}

		internal bool <DrawMany>b__4(PlayerRef p)
		{
			return false;
		}
	}

	public const byte Vote = default(byte);

	public const byte Hunt = default(byte);

	public const byte Over = default(byte);

	public const byte ModePick = default(byte);

	public const byte Alive = default(byte);

	public const byte Dead = default(byte);

	public const byte Hunter = default(byte);

	public const byte MonsterWins = default(byte);

	public const byte ApesWin = default(byte);

	public const int Maps = default(int);

	public const byte OneMonster = default(byte);

	public const byte Infection = default(byte);

	public const byte TwoMonsters = default(byte);

	public const int Modes = default(int);

	public static int TwoMonstersLeast;

	public static float VoteSeconds;

	public static float HuntSeconds;

	public static float OverSeconds;

	public static float ModeSeconds;

	public static float BigHuntSeconds;

	public static int BigHunt;

	public static int LeastPlayers;

	public static bool HeldForTest;

	public static int TwoMonstersFrom;

	public const int MostMonsters = default(int);

	private byte _Phase;

	private float _VoteEnds;

	private SerializableDictionary<PlayerRef, byte> _Votes;

	private byte _Map;

	private PlayerRef _Monster;

	private int _Round;

	private float _HuntEnds;

	private float _OverEnds;

	private SerializableDictionary<PlayerRef, byte> _Players;

	private byte _Winner;

	private SerializableDictionary<PlayerRef, byte> _Turns;

	private byte _Mode;

	private float _ModeEnds;

	private SerializableDictionary<PlayerRef, byte> _ModeVotes;

	private byte _StartApes;

	private byte _StartMonsters;

	private static readonly GillaNetWatch.Single<GillaModeRound> rounds;

	public const int NewcomerWait = default(int);

	public const int DueBit = default(int);

	public const int MostWait = default(int);

	public byte Phase
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float VoteEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> Votes => default;

	public byte Map
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public PlayerRef Monster
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public int Round
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float HuntEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float OverEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> Players => default;

	public byte Winner
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> Turns => default;

	public byte Mode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float ModeEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> ModeVotes => default;

	public byte StartApes
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public byte StartMonsters
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static GillaModeRound Current => null;

	public bool Live => false;

	public float Now => 0f;

	public bool Enough => false;

	public byte NextMode => 0;

	public float HuntLength => 0f;

	public bool TwoMonstersOpen => false;

	public int MonstersNext => 0;

	public static int MonstersFor(int players)
	{
		return 0;
	}

	public static int MonstersFor(byte mode, int players)
	{
		return 0;
	}

	public static bool ModeAllowed(int mode, int players)
	{
		return false;
	}

	private static void Fresh()
	{
	}

	public override void Spawned()
	{
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
	}

	public void RPC_Vote(byte map, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_ModeVote(byte mode, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Out(RpcInfo info = default(RpcInfo))
	{
	}

	public static byte PartWhenOut(byte mode, byte part)
	{
		return 0;
	}

	public int HuntersIn(PlayerRef besides = default(PlayerRef))
	{
		return 0;
	}

	public bool Hunting(PlayerRef p)
	{
		return false;
	}

	public static byte Outcome(byte mode, int startApes, int alive, int huntersIn, bool monsterIn, bool timeUp)
	{
		return 0;
	}

	public static byte PickMode(int[] counts, Func<float> roll)
	{
		return 0;
	}

	public int ModeVotesFor(int mode)
	{
		return 0;
	}

	private int[] ModeCounts()
	{
		return null;
	}

	public (int, int) Apes()
	{
		return default;
	}

	public bool IsOut(PlayerRef p)
	{
		return false;
	}

	public int VotesFor(int map)
	{
		return 0;
	}

	private bool InRoom(PlayerRef p)
	{
		return false;
	}

	public override void FixedUpdateNetwork()
	{
	}

	private void MapChosen()
	{
	}

	private void Begin()
	{
	}

	private List<PlayerRef> PickMonsters(List<PlayerRef> everyone, int monsters)
	{
		return null;
	}

	public static int Waited(IDictionary<PlayerRef, int> waited, PlayerRef p)
	{
		return 0;
	}

	public static double Growth(int players, int monsters = default(int))
	{
		return 0.0;
	}

	public static double Weight(int rounds, int players, int monsters = default(int))
	{
		return 0.0;
	}

	public static int DueAfter(int players, int monsters = default(int))
	{
		return 0;
	}

	public static Dictionary<PlayerRef, float> Chances(IEnumerable<PlayerRef> everyone, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, int monsters = default(int))
	{
		return null;
	}

	private static void Picks(int[] waits, bool[] dues, double[] weights, bool[] taken, double reach, int picks, double[] share)
	{
	}

	private static int Longest(int[] waits, bool[] dues, bool[] taken, ref int left)
	{
		return 0;
	}

	private static double Pull(int[] waits, bool[] dues, double[] weights, int most, int i)
	{
		return 0.0;
	}

	public static List<PlayerRef> DrawMany(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll, int monsters)
	{
		return null;
	}

	public static PlayerRef Draw(List<PlayerRef> everyone, Dictionary<PlayerRef, int> waited, HashSet<PlayerRef> due, Func<double> roll)
	{
		return default;
	}

	private int WaitedOf(PlayerRef p)
	{
		return 0;
	}

	private bool DueOf(PlayerRef p)
	{
		return false;
	}

	public float MonsterChance(PlayerRef p)
	{
		return 0f;
	}

	public bool OthersTurn(PlayerRef p)
	{
		return false;
	}

	public static bool OthersTurnOf(IEnumerable<PlayerRef> here, PlayerRef p, Func<PlayerRef, int> waitedOf, Func<PlayerRef, bool> dueOf, float chance)
	{
		return false;
	}

	private void End(byte winner)
	{
	}

	private bool <FixedUpdateNetwork>b__114_0(KeyValuePair<PlayerRef, byte> kv)
	{
		return false;
	}

	private bool <FixedUpdateNetwork>b__114_1(PlayerRef p)
	{
		return false;
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Vote@Invoker1408835608([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_ModeVote@Invoker855452797([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Out@Invoker2511415377([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaModeration : MonoBehaviour
{
	private sealed class <>c__DisplayClass139_0
	{
		public PlayerRef p;

		public Func<PlayerRef, bool> dueOf;

		internal bool <OthersTurnOf>b__0(PlayerRef q)
		{
			return false;
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<bool> <>9__94_0;

		public static Func<float> <>9__94_1;

		internal bool <Forget>b__94_0()
		{
			return false;
		}

		internal float <Forget>b__94_1()
		{
			return 0f;
		}

		internal bool <.cctor>b__121_0()
		{
			return false;
		}

		internal float <.cctor>b__121_1()
		{
			return 0f;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass114_0
	{
		public Dictionary<string, string> values;
	}

	private sealed class <>c__DisplayClass117_0
	{
		public Action<Dictionary<string, string>> done;

		public Action<string> failed;

		internal void <ReadFromPlayFab>b__0(GetUserDataResult result)
		{
		}

		internal void <ReadFromPlayFab>b__1(PlayFabError error)
		{
		}
	}

	private sealed class <>c__DisplayClass119_0
	{
		public Action<long> done;

		public Action<string> failed;

		internal void <TimeFromPlayFab>b__0(GetTimeResult result)
		{
		}

		internal void <TimeFromPlayFab>b__1(PlayFabError error)
		{
		}
	}

	public const string MuteKey = null;

	public const string MuteWhyKey = null;

	public const string BanKey = null;

	public const string BanWhyKey = null;

	public const string Tag = null;

	public const string Forever = null;

	public const string KickKey = null;

	public const string KickWhyKey = null;

	public const string RoomKickKey = null;

	public const string RoomKickFromKey = null;

	public const string RoomKickWhyKey = null;

	public const float CheckEvery = default(float);

	public const float ClockRetry = default(float);

	public static float RemindEvery;

	public static float TalkLevel;

	public static float BanRemindEvery;

	private const string PrefsKey = null;

	private const string KickPrefsKey = null;

	private const string RoomKickPrefsKey = null;

	private static GillaModeration instance;

	private static bool silenced;

	private static long <MuteUntil>k__BackingField;

	private static string <MuteWhy>k__BackingField;

	private static long <KickUntil>k__BackingField;

	private static string <KickWhy>k__BackingField;

	private static string <RoomKickFrom>k__BackingField;

	private static long <RoomKickUntil>k__BackingField;

	private static string <RoomKickWhy>k__BackingField;

	public static Func<string, bool> KeptOut;

	private static bool keptOutByClose;

	private static bool keptOutByAvoid;

	private static readonly Dictionary<string, float> avoided;

	public const string ClosedFrom = null;

	public const string ClosedCodesKey = null;

	public const float ClosedEvery = default(float);

	public const float ClosedJitter = default(float);

	private static readonly Dictionary<string, (long, string)> closed;

	private static readonly Regex ClosedEntry;

	public static Action<Action<string>, Action<string>> ReadClosed;

	private bool closedAsking;

	private float nextClosed;

	private string closedLeft;

	public static Action<Action<Dictionary<string, string>>, Action<string>> Read;

	public static Func<bool> Reading;

	public static Action<Action<long>, Action<string>> AskTime;

	public static Func<float> Loudness;

	private static bool synced;

	private static double serverAt;

	private static double realAt;

	private bool asking;

	private bool askingTime;

	private bool told;

	private bool banTold;

	private bool wasKicked;

	private bool kickTold;

	private float nextCheck;

	private float nextTime;

	private float toldAt;

	private float banToldAt;

	private float kickToldAt;

	private static readonly string[] Keys;

	public static bool Silenced => false;

	public static long MuteUntil
	{
		get
		{
			return <MuteUntil>k__BackingField;
		}
		private set
		{
			<MuteUntil>k__BackingField = value;
		}
	}

	public static string MuteWhy
	{
		get
		{
			return <MuteWhy>k__BackingField;
		}
		private set
		{
			<MuteWhy>k__BackingField = value;
		}
	}

	public static long KickUntil
	{
		get
		{
			return <KickUntil>k__BackingField;
		}
		private set
		{
			<KickUntil>k__BackingField = value;
		}
	}

	public static string KickWhy
	{
		get
		{
			return <KickWhy>k__BackingField;
		}
		private set
		{
			<KickWhy>k__BackingField = value;
		}
	}

	public static bool Kicked => false;

	public static string RoomKickFrom
	{
		get
		{
			return <RoomKickFrom>k__BackingField;
		}
		private set
		{
			<RoomKickFrom>k__BackingField = value;
		}
	}

	public static long RoomKickUntil
	{
		get
		{
			return <RoomKickUntil>k__BackingField;
		}
		private set
		{
			<RoomKickUntil>k__BackingField = value;
		}
	}

	public static string RoomKickWhy
	{
		get
		{
			return <RoomKickWhy>k__BackingField;
		}
		private set
		{
			<RoomKickWhy>k__BackingField = value;
		}
	}

	public static long ServerNowMs => 0L;

	public static bool ClockSynced => false;

	private static bool KeptOutOfKickedRoom(string room)
	{
		return false;
	}

	public static void Avoid(string room, float seconds)
	{
	}

	public static bool Avoided(string room)
	{
		return false;
	}

	public static float NextClosedRead(float now, bool first)
	{
		return 0f;
	}

	public static string CodeOf(string room)
	{
		return null;
	}

	public static bool ClosedNow(string code, out long until, out string why)
	{
		until = default;
		why = null;
		return false;
	}

	public static void TakeClosed(string json)
	{
	}

	private static void ReadClosedFromPlayFab(Action<string> done, Action<string> failed)
	{
	}

	private void WatchClosed(float now)
	{
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	public static long UntilOf(string value)
	{
		return 0L;
	}

	public static void CheckNow()
	{
	}

	public static void ResyncClock()
	{
	}

	public static void LoadSaved()
	{
	}

	private static void Save()
	{
	}

	private static void SaveKick()
	{
	}

	private static void SaveRoomKick()
	{
	}

	private void Update()
	{
	}

	private void Tell()
	{
	}

	private void TellBan()
	{
	}

	private void TellKick()
	{
	}

	private static void TellRoomKick(string top)
	{
	}

	public static void SayKeptOut()
	{
	}

	public static string Left(long ms)
	{
		return null;
	}

	private void Check()
	{
	}

	private void SyncClock()
	{
	}

	private static void ReadFromPlayFab(Action<Dictionary<string, string>> done, Action<string> failed)
	{
	}

	public static string ValueOf(GetUserDataResult result, string key)
	{
		return null;
	}

	private static void TimeFromPlayFab(Action<long> done, Action<string> failed)
	{
	}

	private void <WatchClosed>b__75_0(string json)
	{
	}

	private void <WatchClosed>b__75_1(string why)
	{
	}

	private void <Check>b__114_0(Dictionary<string, string> values)
	{
	}

	internal static string <Check>g__Of|114_2(string key, ref <>c__DisplayClass114_0 P_1)
	{
		return null;
	}

	private void <Check>b__114_1(string error)
	{
	}

	private void <SyncClock>b__115_0(long ms)
	{
	}

	private void <SyncClock>b__115_1(string error)
	{
	}
}
public class GillaMonkeyDance : MonoBehaviour
{
	public GillaTvSong song;

	public float bpm;

	public float firstBeat;

	public float nod;

	public float tip;

	public float chest;

	private Transform spine;

	private Transform neck;

	private Transform head;

	private Transform[] posed;

	private Quaternion[] rest;

	private Vector3 leftLocal;

	private Vector3 aheadLocal;

	private bool ready;

	public float Beat => 0f;

	private void Awake()
	{
	}

	public static float Bump(float beat)
	{
		return 0f;
	}

	private void LateUpdate()
	{
	}
}
public class GillaMonsterCam : MonoBehaviour
{
	public Renderer screen;

	public Renderer label;

	public TextAsset titleFont;

	public TextAsset textFont;

	public int width;

	public int height;

	public float fps;

	public float range;

	public float fov;

	public static bool ShowYours;

	private static float drawnAt;

	private const int LW = default(int);

	private const int LH = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Lit;

	private static readonly Color32[] HeadText;

	private static readonly Color32[] DimText;

	private Camera cam;

	private RenderTexture rt;

	private Texture2D standby;

	private GillaMapVote.Canvas strip;

	private ScreenFont title;

	private ScreenFont text;

	private MaterialPropertyBlock block;

	private float next;

	private int shown;

	public static bool Watched => false;

	private void OnEnable()
	{
	}

	private void OnDestroy()
	{
	}

	private static void Gone(UnityEngine.Object o)
	{
	}

	private void Update()
	{
	}

	private static NetworkApe Hunter(GillaModeRound round)
	{
		return null;
	}

	private void Render(Transform head)
	{
	}

	private void Show(bool live)
	{
	}

	private Texture2D NoSignal()
	{
		return null;
	}
}
public static class GillaMutes
{
	private const string Key = null;

	private const int MostKept = default(int);

	private static List<string> ids;

	private static HashSet<string> set;

	private static void Forget()
	{
	}

	private static void Load()
	{
	}

	public static bool IsMuted(string id)
	{
		return false;
	}

	public static bool Toggle(string id)
	{
		return false;
	}

	public static bool Set(string id, bool now)
	{
		return false;
	}
}
public static class GillaName
{
	public const int MaxLength = default(int);

	private static string meta;

	private static string disguise;

	private static Action m_Changed;

	public static string Current => null;

	public static string Real => null;

	public static string Disguise
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static bool FromMeta => false;

	public static string Default => null;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	public static void SetMeta(string username)
	{
	}

	private static void Forget()
	{
	}
}
public static class GillaNetGuard
{
	private sealed class <>c__DisplayClass74_0
	{
		public Action<string> done;

		public Action<string> failed;

		internal void <ReadClosedFromPlayFab>b__0(GetUserDataResult r)
		{
		}

		internal void <ReadClosedFromPlayFab>b__1(PlayFabError e)
		{
		}
	}

	public enum Kind
	{
		// error: enumerator has no value
		Pick,
		// error: enumerator has no value
		Scratch,
		// error: enumerator has no value
		Clang,
		// error: enumerator has no value
		Splash,
		// error: enumerator has no value
		Egg,
		// error: enumerator has no value
		Stood,
		// error: enumerator has no value
		Door,
		// error: enumerator has no value
		PutIn
	}

	public sealed class Holder
	{
		private const float HandedOnFor = default(float);

		private PlayerRef now;

		private PlayerRef was;

		private float wasTill;

		public void Watch(NetworkObject o)
		{
		}

		public bool Is(NetworkObject o, PlayerRef from)
		{
			return false;
		}
	}

	public const float Slack = default(float);

	public const float MovingSlack = default(float);

	private static readonly Dictionary<(PlayerRef, Kind), Vector2> budgets;

	private static PlayerRef master;

	private static int masterFrame;

	private static NetworkRunner masterRunner;

	private static float toldAt;

	public static bool Spend(PlayerRef from, Kind kind, float rate, float burst)
	{
		return false;
	}

	private static void Forget()
	{
	}

	public static PlayerRef Master(NetworkRunner runner)
	{
		return default;
	}

	public static bool IsMaster(NetworkRunner runner, PlayerRef p)
	{
		return false;
	}

	public static bool IsMasters(NetworkObject o)
	{
		return false;
	}

	public static int Owned<T>(IEnumerable<T> all, T self, PlayerRef owner, Func<T, bool> counts = null) where T : NetworkBehaviour
	{
		return 0;
	}

	public static void Ignore(NetworkBehaviour thing, string what, int most)
	{
	}

	public static bool Near(PlayerRef from, Vector3 at, float reach, float slack)
	{
		return false;
	}
}
public class GillaNetWatch : MonoBehaviour, !!0, !0
{
	public sealed class Single<T> where T : NetworkBehaviour
	{
		private const float Grace = default(float);

		private readonly List<T> all;

		private T current;

		private float seenAt;

		private int frame;

		public T Current => null;

		public void Add(T t)
		{
		}

		public void Remove(T t)
		{
		}

		public void Clear()
		{
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<string> <>9__19_0;

		public static Action<string> <>9__19_1;

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__19_0(string _)
		{
		}

		internal void <Fusion.INetworkRunnerCallbacks.OnShutdown>b__19_1(string why)
		{
		}
	}

	private static string <LastWhy>k__BackingField;

	private static int reported;

	private const int ReportMost = default(int);

	private float joinedAt;

	private string lost;

	private string failed;

	private readonly SortedDictionary<int, string> inRoom;

	private const int LoopDrops = default(int);

	private const float LoopWindow = default(float);

	private const float LoopAvoid = default(float);

	private static readonly Dictionary<string, List<float>> droppedBy;

	private bool ended;

	public static string LastWhy
	{
		get
		{
			return <LastWhy>k__BackingField;
		}
		private set
		{
			<LastWhy>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnConnectedToServer(NetworkRunner runner)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnShutdown(NetworkRunner runner, ShutdownReason reason)
	{
	}

	private static string Words(string name)
	{
		return null;
	}

	private void Fusion.INetworkRunnerCallbacks.OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnPlayerJoined(NetworkRunner runner, PlayerRef player)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnPlayerLeft(NetworkRunner runner, PlayerRef player)
	{
	}

	private string Host(NetworkRunner runner)
	{
		return null;
	}

	private static void NoteDrop(string room)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnInput(NetworkRunner runner, NetworkInput input)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnConnectRequest(NetworkRunner runner, NetworkRunnerUpdaterDefault.PlayerLoopSystemRegistration.ConnectRequest request, byte[] token)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ReadOnlySpan<byte> data)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadDone(NetworkRunner runner)
	{
	}

	private void Fusion.INetworkRunnerCallbacks.OnSceneLoadStart(NetworkRunner runner)
	{
	}
}
public class GillaNetworkScenes : NetworkSceneManagerDefault
{
	private static int <Refused>k__BackingField;

	public static int Refused
	{
		get
		{
			return <Refused>k__BackingField;
		}
		private set
		{
			<Refused>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	public override NetworkSceneAsyncOp LoadScene(SceneRef sceneRef, NetworkLoadSceneParameters parameters)
	{
		return default;
	}

	public override NetworkSceneAsyncOp UnloadScene(SceneRef sceneRef)
	{
		return default;
	}

	public override bool OnSceneInfoChanged(NetworkSceneInfo sceneInfo, NetworkSceneInfoChangeSource changeSource)
	{
		return false;
	}

	private static void Refuse(string what, string by, string caller)
	{
	}
}
public class GillaOfflineReport : MonoBehaviour
{
	private sealed class <>c__DisplayClass26_0
	{
		public float now;

		internal bool <NoteDrop>b__0(float t)
		{
			return false;
		}
	}

	[Serializable]
	private class Body
	{
		public string offline;

		public string step;

		public string build;

		public int secs;

		public bool back;

		public string detail;
	}

	public class Report
	{
		public string Offline;

		public string Step;

		public int Secs;

		public bool Back;
	}

	public class Decider
	{
		public const float Look = default(float);

		public const float FailAfter = default(float);

		public const float WaitAfter = default(float);

		public const float BlankAfter = default(float);

		public const float PutAway = default(float);

		public const int MostOut = default(int);

		public const int MostBack = default(int);

		public const string NoReason = null;

		private float outSince;

		private float lastLook;

		private string why;

		private string whyStep;

		private string told;

		private string toldStep;

		private int outSent;

		private int backSent;

		private readonly HashSet<string> sent;

		public Report Step(bool inRoom, string shown, string step, bool skip, float now)
		{
			return null;
		}

		public static bool Waiting(string reason)
		{
			return false;
		}

		private void Restart()
		{
		}

		private static int Mathf0(float secs)
		{
			return 0;
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static MatchEvaluator <>9__15_0;

		internal string <Scrub>b__15_0(Match m)
		{
			return null;
		}
	}

	public const string Url = null;

	public static string TestUrl;

	private static string <LastSent>k__BackingField;

	private readonly Decider decider;

	private float nextLook;

	public static string LastSent
	{
		get
		{
			return <LastSent>k__BackingField;
		}
		private set
		{
			<LastSent>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	public static GillaOfflineReport Make()
	{
		return null;
	}

	private void Update()
	{
	}

	private static string StepNow(NetworkBootstrap boot)
	{
		return null;
	}

	private static string DetailNow(Report r)
	{
		return null;
	}

	public static string Scrub(string s)
	{
		return null;
	}

	private IEnumerator Send(Report r)
	{
		return null;
	}
}
public static class GillaOneArm
{
	private static readonly int[] restFrame;

	public static bool Resting(int hand)
	{
		return false;
	}

	public static void Rest(int hand)
	{
	}

	private static void Forget()
	{
	}
}
public class GillaOnline : MonoBehaviour
{
	private sealed class <Send>d__16 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaOfflineReport.Report r;

		private string <body>5__2;

		private UnityWebRequest <request>5__3;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Send>d__16(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <>c__DisplayClass25_0
	{
		public string refused;

		public int lobbies;

		public int lobbyCount;

		public int appStats;

		public RealtimeClient c;

		internal void <Look>b__0(OperationResponse response)
		{
		}

		internal void <Look>b__1(EventData e)
		{
		}
	}

	private sealed class <>c__DisplayClass25_1
	{
		public string ticket;

		internal void <Look>b__2(bool ok, string fresh)
		{
		}
	}

	private sealed class <>c__DisplayClass26_0
	{
		public RealtimeClient client;

		internal void <Tell>g__Answer|0(OperationResponse r)
		{
		}
	}

	public const string Property = null;

	public const float Every = default(float);

	public const float Soonest = default(float);

	private const float GiveUp = default(float);

	private static string <LastLook>k__BackingField;

	private static string <TellReply>k__BackingField;

	private float nextLook;

	private float lastLook;

	private bool looking;

	private NetworkRunner roomOf;

	private RealtimeClient client;

	private const float Fresh = default(float);

	private static int lastCount;

	private static float lastCountAt;

	private static readonly FieldInfo CloudField;

	public static string LastLook
	{
		get
		{
			return <LastLook>k__BackingField;
		}
		private set
		{
			<LastLook>k__BackingField = value;
		}
	}

	public static string TellReply
	{
		get
		{
			return <TellReply>k__BackingField;
		}
		private set
		{
			<TellReply>k__BackingField = value;
		}
	}

	public static int Total => 0;

	private static void Forget()
	{
	}

	public static int Told(NetworkRunner runner)
	{
		return 0;
	}

	private void Update()
	{
	}

	private IEnumerator Look(NetworkRunner runner)
	{
		return null;
	}

	private static bool Tell(NetworkRunner runner, int count)
	{
		return false;
	}

	private static RealtimeClient RoomClient(NetworkRunner runner)
	{
		return null;
	}

	private void Finish(string what)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaOre : MonoBehaviour
{
	private sealed class <Look>d__25 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaOnline <>4__this;

		private GillaOnline.<>c__DisplayClass25_1 <>8__1;

		private GillaOnline.<>c__DisplayClass25_0 <>8__2;

		public NetworkRunner runner;

		private float <began>5__2;

		private float <until>5__3;

		private float <onMaster>5__4;

		private bool <asked>5__5;

		private DisconnectCause <cause>5__6;

		private float <bye>5__7;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Look>d__25(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public enum Kind : byte
	{
		// error: enumerator has no value
		None,
		// error: enumerator has no value
		Copper,
		// error: enumerator has no value
		Silver,
		// error: enumerator has no value
		Gold,
		// error: enumerator has no value
		Amethyst
	}

	public static readonly GillaOreVeins.Look[] Kinds;

	public static readonly string[] Sizes;

	public static readonly float[] SizeChance;

	public int node;

	public MeshRenderer mineralView;

	public MeshRenderer crystalView;

	private Kind <Shown>k__BackingField;

	private bool <BrokeHere>k__BackingField;

	private int <HitsTaken>k__BackingField;

	private const float Apart = default(float);

	private const float FlashFor = default(float);

	private const float GrowFor = default(float);

	private static readonly int HealthId;

	private static readonly int FlashId;

	private GillaOreVeins veins;

	private Collider solid;

	private MaterialPropertyBlock block;

	private Vector3 size;

	private float lastHit;

	private float flash;

	private float grow;

	private float kick;

	private float kickSpeed;

	private float brokeAt;

	private float health;

	private float painted;

	private int hereDamage;

	public Kind Shown
	{
		get
		{
			return <Shown>k__BackingField;
		}
		private set
		{
			<Shown>k__BackingField = value;
		}
	}

	public bool BrokeHere
	{
		get
		{
			return <BrokeHere>k__BackingField;
		}
		private set
		{
			<BrokeHere>k__BackingField = value;
		}
	}

	public int HitsTaken
	{
		get
		{
			return <HitsTaken>k__BackingField;
		}
		private set
		{
			<HitsTaken>k__BackingField = value;
		}
	}

	private static Color Hex(int rgb)
	{
		return default;
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Show(Kind kind, int damage, bool fresh)
	{
	}

	private void Appear(Kind kind, bool fresh)
	{
	}

	private void Hide()
	{
	}

	public void Struck(Vector3 at, Vector3 normal, int damage)
	{
	}

	public void Knocked(Vector3 at, Vector3 normal)
	{
	}

	private void Update()
	{
	}

	private void Paint()
	{
	}
}
public class GillaOreFX
{
	private readonly GillaOreVeins veins;

	private ParticleSystem chips;

	private ParticleSystem flares;

	private ParticleSystem sparks;

	private bool made;

	public GillaOreFX(GillaOreVeins veins)
	{
	}

	public void Hit(GillaOre ore, GillaOre.Kind kind, Vector3 at, Vector3 normal)
	{
	}

	public void Break(GillaOre ore, GillaOre.Kind kind, Vector3 at, Vector3 normal)
	{
	}

	private void Chips(Vector3 at, Vector3 normal, GillaOreVeins.Look look, int many, float size0, float size1, float life0, float life1, float speed0, float speed1, float spread)
	{
	}

	private bool Make()
	{
		return false;
	}

	private static ParticleSystem Particles(Transform root, string name, Material material, int most)
	{
		return null;
	}
}
public class GillaOreField : NetworkBehaviour
{
	public const int Most = default(int);

	private static readonly GillaNetWatch.Single<GillaOreField> fields;

	private const int MostHit = default(int);

	private const float HitReach = default(float);

	private const float OnOre = default(float);

	private byte[] _Kinds;

	private byte[] _Damage;

	private float[] _Changed;

	private NetworkBool _Filled;

	private float[] ticks;

	private bool hadAuthority;

	private static float nextTry;

	public static GillaOreField Current => null;

	private NetworkArray<byte> Kinds => default;

	private NetworkArray<byte> Damage => default;

	private NetworkArray<float> Changed => default;

	private NetworkBool Filled
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public bool Live => false;

	public float Now => 0f;

	private float Stamp => 0f;

	public override void Spawned()
	{
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
	}

	private static void Forget()
	{
	}

	public byte KindAt(int i)
	{
		return 0;
	}

	public int DamageAt(int i)
	{
		return 0;
	}

	public float ChangedAt(int i)
	{
		return 0f;
	}

	public void Hit(int node, int amount, Vector3 at, Vector3 normal)
	{
	}

	public void RPC_Hit(byte node, byte amount, Vector3 at, Vector3 normal, RpcInfo info = default(RpcInfo))
	{
	}

	private void Count(int node, byte amount)
	{
	}

	private void Put(int node, byte kind)
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	public void SetForTest(int node, GillaOre.Kind kind)
	{
	}

	public static void Keep(NetworkObject prefab)
	{
	}

	private byte <FixedUpdateNetwork>b__35_0(int i)
	{
		return 0;
	}

	private byte <FixedUpdateNetwork>b__35_1(int i)
	{
		return 0;
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Hit@Invoker3672582437([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaOreVeins : MonoBehaviour
{
	public struct Look
	{
		public string name;

		public Color mineral;

		public Color rock;

		public float glowBase;

		public float glow;

		public int health;

		public bool crystal;

		public int[] bolts;

		public float[] mass;
	}

	[Serializable]
	public struct Node
	{
		public Vector3 at;

		public Vector3 normal;

		public int vein;
	}

	[Serializable]
	public class Rule
	{
		public GillaOre.Kind kind;

		public int most;

		public int each;

		public float every;

		public int[] veins;
	}

	private static GillaOreVeins <Instance>k__BackingField;

	public Node[] nodes;

	public int[] links;

	public Rule[] rules;

	public GillaOre[] ores;

	public Material oreMaterial;

	public Mesh[] chipMeshes;

	public Material chipMaterial;

	public Material sparkMaterial;

	public AudioClip[] hitSounds;

	public AudioClip[] breakSounds;

	public AudioClip[] crystalHitSounds;

	public AudioClip[] crystalBreakSounds;

	public AudioClip[] dropSounds;

	public const int Most = default(int);

	private const float Clear = default(float);

	private GillaOreFX <FX>k__BackingField;

	private readonly Dictionary<GillaOre.Kind, Material> materials;

	private List<int>[] next;

	private byte[] kinds;

	private byte[] damage;

	private float[] changed;

	private float[] ticks;

	private bool filled;

	public static int SizeForTest;

	public static GillaOreVeins Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public GillaOreFX FX
	{
		get
		{
			return <FX>k__BackingField;
		}
		private set
		{
			<FX>k__BackingField = value;
		}
	}

	private GillaOreField LiveField => null;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Awake()
	{
	}

	public Material MaterialOf(GillaOre.Kind kind)
	{
		return null;
	}

	private void Update()
	{
	}

	public void Hit(int node, int amount, Vector3 at, Vector3 normal)
	{
	}

	public void Heard(int node, Vector3 at, Vector3 normal)
	{
	}

	private void RunHere()
	{
	}

	private void SetHere(int node, byte kind)
	{
	}

	public void SetForTest(int node, GillaOre.Kind kind)
	{
	}

	public int Grow(Rule rule, int count, Func<int, byte> kindAt, Action<int, byte> set, bool anywhere)
	{
		return 0;
	}

	public static bool SomeoneBy(Vector3 p)
	{
		return false;
	}

	public void Drop(GillaOre.Kind kind, int node)
	{
	}

	private static int RollSize()
	{
		return 0;
	}

	private static GameObject ItemPrefab(string name)
	{
		return null;
	}

	private byte <RunHere>b__41_0(int i)
	{
		return 0;
	}

	private byte <RunHere>b__41_1(int i)
	{
		return 0;
	}
}
public class GillaOutOfMap : MonoBehaviour
{
	private sealed class <>c__DisplayClass47_0
	{
		public Vector3 pop;

		internal void <Drop>b__0(NetworkRunner r, NetworkObject o)
		{
		}
	}

	public struct Reading
	{
		public int backs;

		public int fronts;

		public int open;

		public bool solid;

		public bool Out => false;

		public override string ToString()
		{
			return null;
		}
	}

	public const float LookEvery = default(float);

	public const float OutFor = default(float);

	public const float Reach = default(float);

	private const float KeepEvery = default(float);

	private const int Kept = default(int);

	private const float BeforeOut = default(float);

	private const float FloorWithin = default(float);

	public const int NotSolid = default(int);

	private static readonly Vector3[] Ways;

	private static readonly Collider[] touching;

	private static int <PutBacks>k__BackingField;

	private static Reading <Last>k__BackingField;

	public static bool CheckInTests;

	private GorillaLocomotion.Player gt;

	private Transform head;

	private float nextLook;

	private float nextKeep;

	private float outSince;

	private readonly GillaOutfits.Spot[] kept;

	private int keptNext;

	private int keptCount;

	public static int PutBacks
	{
		get
		{
			return <PutBacks>k__BackingField;
		}
		private set
		{
			<PutBacks>k__BackingField = value;
		}
	}

	public static Reading Last
	{
		get
		{
			return <Last>k__BackingField;
		}
		private set
		{
			<Last>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private static void Attach()
	{
	}

	private static Vector3[] MakeWays()
	{
		return null;
	}

	public static int Mask(GorillaLocomotion.Player player)
	{
		return 0;
	}

	public static Reading Read(Vector3 eyes, int mask)
	{
		return default;
	}

	private void Start()
	{
	}

	private bool Watching()
	{
		return false;
	}

	private void Update()
	{
	}

	private void Keep(Vector3 eyes, int mask)
	{
	}

	private void PutBack(Vector3 eyes, Reading why, int mask)
	{
	}

	private void DropAfter(float after)
	{
	}

	private void Show()
	{
	}

	private void Put(Vector3 eyes, Vector3 facing)
	{
	}
}
public static class GillaOutfits
{
	private struct Spot
	{
		public float time;

		public Vector3 feet;

		public float tall;

		public Vector3 facing;
	}

	[Serializable]
	public class Outfit
	{
		public string[] names;

		public int colour;

		public int title;
	}

	public const int MostSaved = default(int);

	private const string Key = null;

	private static List<Outfit> saved;

	public static int Count => 0;

	public static Outfit At(int i)
	{
		return null;
	}

	public static bool Save()
	{
		return false;
	}

	public static void Delete(int i)
	{
	}

	public static void Wear(int i)
	{
	}

	public static bool IsOn(int i)
	{
		return false;
	}

	public static byte[] IdsOf(Outfit o)
	{
		return null;
	}

	public static byte FaceOf(Outfit o)
	{
		return 0;
	}

	private static Outfit Now()
	{
		return null;
	}

	private static List<Outfit> Load()
	{
		return null;
	}

	private static void Store()
	{
	}

	private static void Forget()
	{
	}
}
public static class GillaOwned
{
	[Serializable]
	private class Kept
	{
		public GillaOutfits.Outfit[] outfits;
	}

	private class Seen
	{
		public HashSet<string> names;

		public bool unpublished;

		public long mutedUntil;

		public long bannedUntil;

		public string photon;

		public float at;

		public float asked;

		public bool pending;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<KeyValuePair<string, Seen>> <>9__35_0;

		public static Comparison<KeyValuePair<string, Seen>> <>9__35_1;

		public static Action<string, string, string> <>9__37_0;

		public static Action<string> <>9__37_1;

		internal bool <Trim>b__35_0(KeyValuePair<string, Seen> e)
		{
			return false;
		}

		internal int <Trim>b__35_1(KeyValuePair<string, Seen> a, KeyValuePair<string, Seen> b)
		{
			return 0;
		}

		internal void <CheckingNow>b__37_0(string value, string muted, string banned)
		{
		}

		internal void <CheckingNow>b__37_1(string error)
		{
		}
	}

	private sealed class <>c__DisplayClass34_0
	{
		public Seen s;

		public string account;

		public Action<string, string, string> got;

		internal void <Ask>b__0(string value, string muted, string banned)
		{
		}

		internal void <Ask>b__1(string error)
		{
		}

		internal void <Ask>b__2(string value)
		{
		}
	}

	public const string Key = null;

	public const string Tag = null;

	public static float Again;

	public static float Stale;

	public static float MuteStale;

	private static readonly Dictionary<string, Seen> seen;

	private static readonly Dictionary<string, string> photonRead;

	public const string PhotonKey = null;

	public const string Republish = null;

	private const float AsksEvery = default(float);

	private const float AsksBurst = default(float);

	private const int MostSeen = default(int);

	private static float askTokens;

	private static float askTokensAt;

	private static bool? live;

	private static bool askingLive;

	private static int <Version>k__BackingField;

	public static Action<string, Action<string, string, string>, Action<string>> ReadAccount;

	public static Action<string, Action<string>, Action<string>> Read;

	public static Func<bool?> Checking;

	public static int Version
	{
		get
		{
			return <Version>k__BackingField;
		}
		private set
		{
			<Version>k__BackingField = value;
		}
	}

	private static void Forget()
	{
	}

	public static int Filter(byte[] said, string account, bool trusted, byte[] shown)
	{
		return 0;
	}

	public static bool Allows(string account, byte id)
	{
		return false;
	}

	public static HashSet<string> Known(string account)
	{
		return null;
	}

	public static string PhotonOf(string account)
	{
		return null;
	}

	public static bool HasItem(string account, string item)
	{
		return false;
	}

	public static bool Republished(string account)
	{
		return false;
	}

	public static bool ServerMutedIfKnown(string account)
	{
		return false;
	}

	private static Seen Entry(string account)
	{
		return null;
	}

	public static bool ServerMuted(string account)
	{
		return false;
	}

	private static void Ask(string account, Seen s)
	{
	}

	private static void Trim()
	{
	}

	public static HashSet<string> Parse(string value)
	{
		return null;
	}

	private static bool? CheckingNow()
	{
		return null;
	}

	private static void ReadFromPlayFab(string account, Action<string, string, string> done, Action<string> failed)
	{
	}
}
public class GillaPerformance : MonoBehaviour
{
	private sealed class <>c__DisplayClass38_0
	{
		public string account;

		public Action<string, string, string> done;

		public Action<string> failed;

		internal void <ReadFromPlayFab>b__0(GetUserDataResult result)
		{
		}

		internal void <ReadFromPlayFab>b__1(PlayFabError error)
		{
		}
	}

	private const float Foveation = default(float);

	private const float FarClip = default(float);

	private static void Boot()
	{
	}

	private static void Loaded(Scene scene, LoadSceneMode mode)
	{
	}

	public static int BakedLampsOff()
	{
		return 0;
	}

	private IEnumerator Start()
	{
		return null;
	}

	private static void Apply()
	{
	}
}
public static class GillaPhotonVersion
{
	private sealed class <Start>d__5 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Start>d__5(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private static string <Current>k__BackingField;

	public static string Current
	{
		get
		{
			return <Current>k__BackingField;
		}
		private set
		{
			<Current>k__BackingField = value;
		}
	}

	private static void Apply()
	{
	}
}
public class GillaPickaxe : NetworkBehaviour
{
	[Serializable]
	private class Stamp
	{
		public int code;
	}

	private enum Into : byte
	{
		// error: enumerator has no value
		Nothing,
		// error: enumerator has no value
		Player,
		// error: enumerator has no value
		Dummy,
		// error: enumerator has no value
		Body,
		// error: enumerator has no value
		Monster
	}

	private struct Landed
	{
		public Into into;

		public int id;

		public NetworkId thing;

		public GoreSection section;

		public Vector3 point;
	}

	private struct Skin
	{
		public Into into;

		public int id;

		public NetworkId thing;

		public GoreSection section;

		public Vector3 world;

		public Vector3 body;

		public Vector3 normal;

		public float inside;

		public GillaWounds wounds;

		public GillaCorpse corpse;
	}

	private sealed class <>c__DisplayClass150_0
	{
		public int id;

		internal bool <NearWhatItsIn>b__0(NetworkApe x)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass161_0
	{
		public Landed l;

		internal bool <FacingAt>b__0(NetworkApe x)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass170_0
	{
		public int id;

		internal bool <Scratch>b__0(NetworkApe x)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass175_0
	{
		public int id;

		internal bool <Hold>b__0(NetworkApe a)
		{
			return false;
		}
	}

	private const int Spike = default(int);

	private const int Chisel = default(int);

	private const byte JustHurts = default(byte);

	private const byte Counts = default(byte);

	private const byte Kills = default(byte);

	internal const byte Soft = default(byte);

	internal const byte Stone = default(byte);

	internal const byte Metal = default(byte);

	public GillaItem item;

	public Vector3 spikeTip;

	public Vector3 spikeBase;

	public Vector3 edgeTip;

	public Vector3 edgeBase;

	public Vector3 balance;

	public Renderer wet;

	public float inLine;

	public float pushSpeed;

	public float hardSpeed;

	public float knockSpeed;

	public float stabSpeed;

	public float glassSpeed;

	public int miningDamage;

	public float reach;

	public Vector2 firstIn;

	public float chiselIn;

	public float countsAt;

	public float skullStops;

	public float holeRadius;

	public float chiselRadius;

	public float pushRate;

	public float pullRate;

	public float leverMost;

	public float bodyLeverMost;

	public float yanksAt;

	public float bodyYanksAt;

	public float monsterHarm;

	public float monsterHeadHarm;

	public AudioClip[] stabSounds;

	public AudioClip[] skullSounds;

	public AudioClip[] slideSounds;

	public AudioClip[] pullSounds;

	public AudioClip[] stoneSounds;

	public AudioClip[] metalSounds;

	public float loudness;

	private const float Stick = default(float);

	private const float HandSlides = default(float);

	private const float FollowsThrough = default(float);

	private const float Gives = default(float);

	private const float SwingLasts = default(float);

	private const float MostSpeed = default(float);

	private const float ComesBackIn = default(float);

	private const float SlidesFrom = default(float);

	private const float Slips = default(float);

	private const float PullStiff = default(float);

	private const float PullDamp = default(float);

	private const float PullHardest = default(float);

	private const float ScratchReach = default(float);

	private const float ThrownInLine = default(float);

	private const float ThrownBounce = default(float);

	private const float ScratchHold = default(float);

	private const float MostPush = default(float);

	private const float ScratchStep = default(float);

	private const float ScratchJump = default(float);

	private const float ScratchWidth = default(float);

	private static readonly int TipId;

	private static readonly int EdgeId;

	private static readonly int DryId;

	private float _Depth;

	private Vector3 _PullTo;

	private NetworkBool _Pulling;

	private Into into;

	private int end;

	private int targetId;

	private int bodyId;

	private GoreSection section;

	private Vector3 point;

	private Transform on;

	private Vector3 onLocal;

	private Vector3 axisOn;

	private Quaternion turnOn;

	private float depth;

	private float mostIn;

	private float stuckAt;

	private float slidWas;

	private float slideAt;

	private float hiddenSince;

	private bool harmed;

	private bool through;

	private readonly GillaNetGuard.Holder holder;

	private const float PickBudget = default(float);

	private const float ScratchBudget = default(float);

	private const float PickSlack = default(float);

	private const float MonsterBulk = default(float);

	private NetworkApe ape;

	private Dismemberment copy;

	private GillaDummy dummy;

	private MonsterBrain monster;

	private Rigidbody pulls;

	private Vector3 pullTo;

	private readonly Vector3[] was;

	private readonly Vector3[] swung;

	private readonly float[] swungAt;

	private readonly float[] wetTo;

	private float againAt;

	private float clangAt;

	private float comeFor;

	private Vector3 comeFrom;

	private Quaternion comeTurn;

	private int heldWas;

	private float wetAt;

	private float wetSaid;

	private bool wetChanged;

	private Vector3 tipOnMesh;

	private Vector3 edgeOnMesh;

	private float perMesh;

	private MaterialPropertyBlock props;

	private static GillaGoreAssets gore;

	private static ParticleSystem sparks;

	private static ParticleSystem flash;

	private static readonly List<Collider> found;

	private const float ThrownLooks = default(float);

	private readonly bool[] scraping;

	private readonly Skin[] scrapedFrom;

	private const float PickReach = default(float);

	private float Depth
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private Vector3 PullTo
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkBool Pulling
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private bool Live => false;

	private static Material Spray => null;

	private Vector3 HoleOn => default;

	private Vector3 Tip(int e)
	{
		return default;
	}

	private Vector3 Along(int e)
	{
		return default;
	}

	private float Blade(int e)
	{
		return 0f;
	}

	private void Awake()
	{
	}

	public override void Spawned()
	{
	}

	private void Remember()
	{
	}

	private void LateUpdate()
	{
	}

	private void Swings(float dt)
	{
	}

	private void HeldKnock(Vector3 at, Vector3 faces, float speed, Collider on)
	{
	}

	private bool Clangs(Vector3 from, Vector3 to, float speed)
	{
		return false;
	}

	internal static byte StuffOf(Collider c)
	{
		return 0;
	}

	public void RPC_Clang(Vector3 at, Vector3 normal, byte stuff, float hard, RpcInfo info = default(RpcInfo))
	{
	}

	private bool FromHolder(RpcInfo info, bool scratch = default(bool))
	{
		return false;
	}

	private bool ByIt(Vector3 at)
	{
		return false;
	}

	private bool NearWhatItsIn(Into kind, int id, NetworkId thing)
	{
		return false;
	}

	private void Clang(Vector3 at, Vector3 normal, byte stuff, float hard)
	{
	}

	internal static void Sparks(Vector3 at, Vector3 normal, int many, float hard)
	{
	}

	private static void MakeSparks()
	{
	}

	private static ParticleSystem Particles(string name, Material material, int most)
	{
		return null;
	}

	private bool Looks(int e, Vector3 from, Vector3 to, Vector3 going, float speed)
	{
		return false;
	}

	private bool LandsOn(Vector3 at, Vector3 going, out Landed l)
	{
		l = default;
		return false;
	}

	private bool OnABody(Vector3 from, Vector3 to, out Landed l)
	{
		l = default;
		return false;
	}

	private static GoreSection SectionOf(Transform t)
	{
		return (GoreSection)0;
	}

	private bool Lands(int e, Landed l, Vector3 at, Vector3 going, float speed)
	{
		return false;
	}

	private bool FacingAt(Landed l, Vector3 at, out Vector3 normal)
	{
		normal = default;
		return false;
	}

	private void Bounce(Vector3 skin)
	{
	}

	private void Scrapes(int e, Vector3 tip)
	{
	}

	private bool OnSkin(Vector3 tip, float reach, out Skin s)
	{
		s = default;
		return false;
	}

	public void RPC_Scratch(byte kind, int id, NetworkId thing, byte s, Vector3 from, Vector3 to, RpcInfo info = default(RpcInfo))
	{
	}

	private void Scratch(byte kind, int id, NetworkId thing, byte s, Vector3 from, Vector3 to)
	{
	}

	public void RPC_Knock(Vector3 at, float hard, RpcInfo info = default(RpcInfo))
	{
	}

	private void Knock(Vector3 at, float hard)
	{
	}

	public void RPC_In(byte e, byte kind, int id, NetworkId thing, byte s, Vector3 p, Vector3 way, float first, float hard, RpcInfo info = default(RpcInfo))
	{
	}

	private void In(int e, Into kind, int id, NetworkId thing, GoreSection s, Vector3 p, Vector3 way, float first, float hard)
	{
	}

	private bool Hold(Into kind, int id, NetworkId thing, GoreSection s, Vector3 p)
	{
		return false;
	}

	private static Dismemberment YourBody()
	{
		return null;
	}

	private bool OnBody(int id, Vector3 p)
	{
		return false;
	}

	private void InIt(float dt)
	{
	}

	private bool Held(Vector3 hole, float dt)
	{
		return false;
	}

	private void Pin()
	{
	}

	private bool StillThere()
	{
		return false;
	}

	private float ThroughAt()
	{
		return 0f;
	}

	private void Slides(float dt)
	{
	}

	private void FixedUpdate()
	{
	}

	private void Harms()
	{
	}

	public void RPC_BodyStab(int id, byte s, Vector3 p, float radius, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Monster(NetworkId who, byte s, Vector3 p, float harm, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Bled(RpcInfo info = default(RpcInfo))
	{
	}

	private void Bled()
	{
	}

	private void BloodAt(Vector3 at, Vector3 way, float seconds, int burst, int beats, bool first)
	{
	}

	private void GoesThrough()
	{
	}

	public void RPC_Through(Vector3 tip, RpcInfo info = default(RpcInfo))
	{
	}

	private void Through(Vector3 tip)
	{
	}

	private void ComesOut(bool yanked)
	{
	}

	public void RPC_Out(NetworkBool yanked, RpcInfo info = default(RpcInfo))
	{
	}

	private void Out(bool yanked, bool seen)
	{
	}

	private void Drips()
	{
	}

	private void CameFrom(float dt)
	{
	}

	private void WetsTo(int e, float deep)
	{
	}

	private void Wets()
	{
	}

	private void Buzz(float strength, float seconds)
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Clang@Invoker1371460200([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Scratch@Invoker2618516507([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Knock@Invoker3666117485([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_In@Invoker2229528253([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_BodyStab@Invoker3899275263([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Monster@Invoker3201255347([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Bled@Invoker2272601190([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Through@Invoker4118636233([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Out@Invoker3659790931([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaPitKill : MonoBehaviour
{
	public Bounds pits;

	private const float RoomOver = default(float);

	private const float LookEvery = default(float);

	private static readonly List<GillaPitKill> live;

	private Vector3 outside;

	private bool wasOutside;

	private float lookAt;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public bool Covers(Vector3 at)
	{
		return false;
	}

	private bool Under(Vector3 at)
	{
		return false;
	}

	public static bool InRoom(Vector3 at)
	{
		return false;
	}

	public static bool Fallen(Vector3 at)
	{
		return false;
	}

	private void Update()
	{
	}
}
public class GillaPlaces : MonoBehaviour
{
	private sealed class <>c__DisplayClass190_0
	{
		public Vector3 hole;

		public Dismemberment keepOff;

		internal void <Bled>b__0()
		{
		}
	}

	public GillaProximityDoor.Place[] places;

	private static GillaPlaces instance;

	private int current;

	public static int Current => 0;

	public static string CurrentName => null;

	public static bool AreaNamed(string name, out Bounds area)
	{
		area = default;
		return false;
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private void KeepOut()
	{
	}

	public bool InMode(Vector3 at, out NetworkBootstrap.Lobby mode)
	{
		mode = default;
		return false;
	}

	public static void Prepare(Vector3 at)
	{
	}

	private static Vector3 Eyes()
	{
		return default;
	}

	private int Find(Vector3 at)
	{
		return 0;
	}

	private void Apply(int p)
	{
	}
}
public static class GillaPlayerPunching
{
	private const string Key = null;

	private static bool loaded;

	private static bool on;

	public static bool On
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private static void Load()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaProximityDoor : MonoBehaviour
{
	[Serializable]
	public class Place
	{
		public string name;

		public Bounds area;

		public GameObject[] roots;

		public int with;
	}

	public float openAngle;

	public Vector3 middle;

	public float reach;

	public float openTime;

	public bool moderatorsOnly;

	public Vector3 openSide;

	public static Func<bool> YouModerate;

	private Quaternion shut;

	private float open;

	private float speed;

	private float nextLook;

	private bool someoneNear;

	private const float WallIn = default(float);

	private const float WallWide = default(float);

	private const float WallTall = default(float);

	private const float WallThick = default(float);

	private const float VentFrom = default(float);

	private const float VentTo = default(float);

	private const float VentSide = default(float);

	private const float VentBelow = default(float);

	private const float VentAbove = default(float);

	private const float BlockFrom = default(float);

	private const float BlockBelow = default(float);

	private const float BlockAbove = default(float);

	private BoxCollider wall;

	private BoxCollider room;

	private Bounds block;

	private bool hasBlock;

	public BoxCollider StaffOnlyWall => null;

	private static void Forget()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private bool Near()
	{
		return false;
	}

	private bool Beyond(Vector3 at)
	{
		return false;
	}

	private void KeepOut()
	{
	}

	public bool InStaffRoom(Vector3 at)
	{
		return false;
	}
}
public class GillaPull : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<bool> <>9__7_0;

		internal bool <Forget>b__7_0()
		{
			return false;
		}

		internal bool <.cctor>b__39_0()
		{
			return false;
		}
	}

	private class Limb
	{
		public Transform drawn;

		public GillaCorpse body;

		public int part;

		public Transform shoulder;

		public Transform up;

		public Transform lo;

		public Transform end;

		public Transform head;

		public Vector3 shoulderAt;

		public Vector3 loAt;

		public Vector3 endAt;

		public Vector3 upRest;

		public Vector3 loRest;

		public Vector3 endRest;

		public Vector3 headAt;

		public Vector3 upHad;

		public Vector3 loHad;

		public Vector3 offset;

		public Quaternion upTurn;

		public Quaternion loTurn;

		public Quaternion endTurn;

		public Quaternion headTurn;

		public float keepOffset;

		public float lengthUp;

		public float lengthLo;

		public float reach;

		public bool off;

		public Transform away;

		public Transform eyes;

		public Vector3 awayAt;

		public Transform spine;

		public Vector3 spineAt;

		public int across;

		public float width;

		public readonly List<(Transform, Vector3)> onSpine;
	}

	private const float LeastStretch = default(float);

	private const float ShoulderShare = default(float);

	private const float DrawShare = default(float);

	private const float MiddleWide = default(float);

	private const float Takes = default(float);

	private const float EasesBack = default(float);

	private const float Follows = default(float);

	private const float ArmFromHead = default(float);

	private const float Spring = default(float);

	private const float Damping = default(float);

	private static readonly List<GillaQuests.Pull> pulls;

	private static GillaQuests.Pull mine;

	private readonly Dictionary<int, int> grips;

	public static float MineStrain => 0f;

	private static void Make()
	{
	}

	public static void Mine(Dismemberment ape, GillaCorpse body, ApePart part, Transform grip, Transform a, Transform b, float tears)
	{
	}

	public static void MineMiddle(Dismemberment ape, Transform grip, Transform a, Transform b, float tears)
	{
	}

	private static void Mine(Dismemberment ape, GillaCorpse body, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears)
	{
	}

	public static bool Tearing(Dismemberment ape, ApePart part)
	{
		return false;
	}

	public static bool Tearing(GillaCorpse body, ApePart part)
	{
		return false;
	}

	public static void Done(Dismemberment ape)
	{
	}

	private static bool Owns(GillaQuests.Pull p, Dismemberment ape)
	{
		return false;
	}

	public static void WetSnap(Vector3 at)
	{
	}

	private static void Snap(GillaQuests.Pull p)
	{
	}

	private static GillaQuests.Pull Pulling(Dismemberment ape, GillaCorpse body, bool yours, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears)
	{
		return null;
	}

	private static void Add(GillaQuests.Pull p, Limb l)
	{
	}

	private static Limb OfApe(Dismemberment ape, ApePart part, Transform grip, bool drawnAlong)
	{
		return null;
	}

	private static Limb OfBody(GillaCorpse body, ApePart part, Transform grip)
	{
		return null;
	}

	private static void Arm(Limb l, Transform grip)
	{
	}

	private static float Across(Transform bone)
	{
		return 0f;
	}

	private static Limb OfMiddle(Dismemberment ape, bool drawnAlong)
	{
		return null;
	}

	private void Watch()
	{
	}

	private static void Closed(NetworkApe by, bool right)
	{
	}

	private static void StartOn(NetworkApe by, bool right, NetworkApe who, GillaDummy dummy, GillaCorpse body, ApePart part, bool middle, Transform grip, Transform a, Transform b, float tears)
	{
	}

	private static bool Still(GillaQuests.Pull p)
	{
		return false;
	}

	private void Update()
	{
	}

	private static void Unstretch(Limb l)
	{
	}

	private void LateUpdate()
	{
	}

	public static void Tick(float dt)
	{
	}

	private static bool Step(GillaQuests.Pull p, float dt)
	{
		return false;
	}

	private static void Pose(GillaQuests.Pull p, Limb l)
	{
	}

	private static void PoseAway(GillaQuests.Pull p, Limb l)
	{
	}

	private static void PoseHead(GillaQuests.Pull p, Limb l)
	{
	}

	private static void PoseMiddle(GillaQuests.Pull p, Limb l)
	{
	}

	private static void PoseArm(GillaQuests.Pull p, Limb l)
	{
	}

	private static Vector3 AlongY(Vector3 scale, float by)
	{
		return default;
	}

	private static void Back(Limb l)
	{
	}

	private static void Finish(GillaQuests.Pull p)
	{
	}
}
public class GillaQuestBoard : MonoBehaviour
{
	public Renderer screen;

	public PressKey[] claimKeys;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip claimSound;

	public AudioClip nopeSound;

	public AudioClip levelUpSound;

	private const int W = default(int);

	private const int H = default(int);

	private static readonly int BaseMap;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string shown;

	private float nextRefresh;

	private float levelUpUntil;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnChanged()
	{
	}

	private void Update()
	{
	}

	private void OnKey(PressKey key)
	{
	}

	public void Refresh()
	{
	}

	private void Redraw(bool force)
	{
	}

	private static int Measure(ScreenFont font, string s, int scale)
	{
		return 0;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
	}

	private void Fill(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaQuestTracker : MonoBehaviour
{
	private Transform head;

	private Vector3 last;

	private float metres;

	private float lit;

	private int roundSeen;

	private int raceSeen;

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	private static void Attach()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDied()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnApplicationPause(bool paused)
	{
	}

	private void OnApplicationQuit()
	{
	}
}
public static class GillaQuests
{
	private class Pull
	{
		public NetworkApe by;

		public bool right;

		public NetworkApe who;

		public GillaDummy dummy;

		public GillaCorpse body;

		public Dismemberment ape;

		public bool yours;

		public ApePart part;

		public bool middle;

		public Transform grip;

		public Transform pulling;

		public Transform holding;

		public float start;

		public float tears;

		public Vector3 from;

		public Vector3 way;

		public float strain;

		public float blend;

		public float x;

		public float v;

		public bool live;

		public bool snapped;

		public int said;

		public readonly List<GillaPull.Limb> limbs;
	}

	public enum Stat
	{
		// error: enumerator has no value
		Recycle,
		// error: enumerator has no value
		RecycleGold,
		// error: enumerator has no value
		RecycleDiamond,
		// error: enumerator has no value
		RecycleBolts,
		// error: enumerator has no value
		Doors,
		// error: enumerator has no value
		Glass,
		// error: enumerator has no value
		FlashlightSeconds,
		// error: enumerator has no value
		Stow,
		// error: enumerator has no value
		Metres,
		// error: enumerator has no value
		MonsterRound,
		// error: enumerator has no value
		Caught,
		// error: enumerator has no value
		TryOn,
		// error: enumerator has no value
		SplashRace
	}

	public static readonly GillaRecycler.Quest[] Pool;

	private static readonly int[] Repurposed;

	public const int Count = default(int);

	public const int CoinsEach = default(int);

	private const string SaveKey = null;

	private static Action m_Changed;

	private static Action<int, int, int> m_Claimed;

	private static int day;

	private static readonly GillaRecycler.Quest[] today;

	private static readonly int[] progress;

	private static readonly bool[] claimed;

	private static float lastSave;

	private static bool unsaved;

	public static int Day => 0;

	public static TimeSpan UntilNew => default;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action<int, int, int> Claimed
	{
		add
		{
		}
		remove
		{
		}
	}

	public static GillaRecycler.Quest QuestAt(int i)
	{
		return null;
	}

	public static int ProgressAt(int i)
	{
		return 0;
	}

	public static bool DoneAt(int i)
	{
		return false;
	}

	public static bool ClaimedAt(int i)
	{
		return false;
	}

	public static void Report(Stat stat, int amount = default(int))
	{
	}

	public static int Claim(int i)
	{
		return 0;
	}

	public static void Adopt(int serverDay, int[] claimedPool)
	{
	}

	private static void Load()
	{
	}

	private static bool Retired(GillaRecycler.Quest q)
	{
		return false;
	}

	private static void Pick(GillaRecycler.Quest[] into, int d, bool withRetired)
	{
	}

	private static void Save()
	{
	}

	public static void Flush()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaRecycler : MonoBehaviour
{
	public sealed class Quest
	{
		public readonly GillaQuests.Stat stat;

		public readonly int goal;

		public readonly int xp;

		public readonly string text;

		public Quest(GillaQuests.Stat stat, int goal, int xp, string text)
		{
		}
	}

	private class Going
	{
		public GillaItem item;

		public float t;

		public Vector3 from;

		public Vector3 size;

		public Vector3 spin;

		public Quaternion turn;

		public bool moves;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Comparison<GillaRecycler> <>9__90_0;

		public static Func<Transform, Quaternion> <>9__91_0;

		public static Func<GillaItem, bool> <>9__91_1;

		public static Func<GillaItem, string> <>9__91_2;

		public static Func<IGrouping<string, GillaItem>, (string, int)> <>9__91_3;

		public static Func<(string, int), int> <>9__91_4;

		public static Func<(string, int), string> <>9__91_5;

		internal int <OnEnable>b__90_0(GillaRecycler a, GillaRecycler b)
		{
			return 0;
		}

		internal Quaternion <Start>b__91_0(Transform s)
		{
			return default;
		}

		internal bool <Start>b__91_1(GillaItem i)
		{
			return false;
		}

		internal string <Start>b__91_2(GillaItem i)
		{
			return null;
		}

		internal (string, int) <Start>b__91_3(IGrouping<string, GillaItem> g)
		{
			return default;
		}

		internal int <Start>b__91_4((string, int) p)
		{
			return 0;
		}

		internal string <Start>b__91_5((string, int) p)
		{
			return null;
		}
	}

	public Renderer screen;

	public Transform mouth;

	public Transform lip;

	public Transform nip;

	public Vector3 front;

	public Transform[] spinners;

	public Vector3[] axes;

	public float[] rates;

	public Renderer body;

	public int lampSlot;

	public Light beacon;

	public TextAsset titleFont;

	public TextAsset textFont;

	public float wakeRange;

	public float idleSpeed;

	public float workSpeed;

	public AudioClip hum;

	public AudioClip[] grind;

	public AudioClip[] crunch;

	public AudioClip coinSound;

	public AudioClip sparkleSound;

	public AudioClip tickSound;

	public AudioClip bootSound;

	public AudioClip offSound;

	private const float HumVolume = default(float);

	private const float GrindVolume = default(float);

	private const float CrunchVolume = default(float);

	private const float TickVolume = default(float);

	private const float CoinVolume = default(float);

	private const float SparkleVolume = default(float);

	private const float WakeVolume = default(float);

	private const float CrunchEvery = default(float);

	private const float ChimeEvery = default(float);

	private const int W = default(int);

	private const int H = default(int);

	private const float Swallowing = default(float);

	private const float Recycling = default(float);

	private static readonly int BaseMap;

	private static readonly int BaseColor;

	private static readonly RectInt PriceRect;

	private static readonly RectInt WalletRect;

	private static readonly RectInt MainRect;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Green;

	private static readonly Color32 Dim;

	private static readonly Color32 Dark;

	private static readonly Color32 Yellow;

	private static readonly Color32[] GreenText;

	private static readonly Color32[] DimText;

	private static readonly Color32[] BoltText;

	private static readonly List<GillaRecycler> all;

	private readonly List<Going> going;

	private readonly Queue<(string, int, bool)> waiting;

	private readonly List<(string, int, string)> log;

	private readonly Dictionary<string, int> kinds;

	private readonly List<string> unpaid;

	private bool mine;

	private int total;

	private int paidOut;

	private float shown;

	private float paidAt;

	private float countedF;

	private float tickIn;

	private int counted;

	private float work;

	private float turned;

	private float awake;

	private float flash;

	private float nextDraw;

	private bool wanted;

	private bool dirty;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private MaterialPropertyBlock lampBlock;

	private ScreenFont title;

	private ScreenFont text;

	private AudioSource humming;

	private AudioSource grinding;

	private int grindClip;

	private float crunchedAt;

	private float chimedAt;

	private ParticleSystem sparks;

	private Quaternion[] rest;

	private Color lampColour;

	private int lastBalance;

	private (string, int)[] prices;

	private static readonly Dictionary<string, (string[], Color32, Color32, Color32)> Icons;

	public Vector3 Front => default;

	public (string, int) Last => default;

	public bool Showing => false;

	private string Shown => null;

	private string Most => null;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	public static GillaRecycler Number(int i)
	{
		return null;
	}

	public static bool Inside(Transform box, Vector3 p)
	{
		return false;
	}

	private void Swallow()
	{
	}

	public void Watch(GillaItem item)
	{
	}

	private void Begin(GillaItem item, bool moves)
	{
	}

	private void GoDown(float dt)
	{
	}

	private void Grind()
	{
	}

	private void Count(float dt)
	{
	}

	private void Add((string, int, bool) thing)
	{
	}

	private void Pay()
	{
	}

	private void Spin(float dt)
	{
	}

	private void Lamps(float dt)
	{
	}

	private void Wake(float dt)
	{
	}

	private void Spark(Vector3 at, float dt)
	{
	}

	private ParticleSystem MakeSparks()
	{
		return null;
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private void Draw()
	{
	}

	private void DrawUi()
	{
	}

	private void DrawIdle(int cx)
	{
	}

	private void DrawWork(int cx)
	{
	}

	private void Chevron(int x, int y, Color32 c)
	{
	}

	private void Icon(string label, int x, int y)
	{
	}

	private void BoltIcon(int x, int y, int scale)
	{
	}

	private string Fit(string s, int width, int scale)
	{
		return null;
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void FillRect(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}
}
public class GillaReviewBoard : MonoBehaviour
{
	private sealed class <>c__DisplayClass103_0
	{
		public GillaItem item;

		internal bool <Watch>b__0(GillaRecycler.Going g)
		{
			return false;
		}
	}

	public Renderer screen;

	public GillaLinkButton button;

	public Renderer label;

	public TextAsset titleFont;

	public TextAsset textFont;

	public const int W = default(int);

	public const int H = default(int);

	public const string Ask = null;

	public const string Thanks = null;

	public const string PlateAsk = null;

	private const int StarW = default(int);

	private const int StarH = default(int);

	private const int StarGap = default(int);

	private const int StarTop = default(int);

	private const float Every = default(float);

	private const float Empty = default(float);

	private const float Step = default(float);

	private const float Flash = default(float);

	private const float ThanksFor = default(float);

	private const int BarX = default(int);

	private const int BarY = default(int);

	private const int BarW = default(int);

	private const int BarH = default(int);

	private const float LabelPx = default(float);

	private const int LabelScale = default(int);

	private static readonly Color32[] Orange;

	private static readonly Color32[] Green;

	private static readonly Color32 StarRim;

	private static readonly Color32 StarGlint;

	private static readonly Color32 Hollow;

	private static readonly int BaseMap;

	private Texture2D tex;

	private Texture2D plateTex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string shown;

	private float thanksUntil;

	private float start;

	private GillaLinkButton heard;

	private static sbyte[] starMask;

	private static readonly (int, int)[] Glint;

	private int <Filled>k__BackingField;

	private string <Showing>k__BackingField;

	private float <BarShown>k__BackingField;

	private string <PlateShowing>k__BackingField;

	public int Filled
	{
		get
		{
			return <Filled>k__BackingField;
		}
		private set
		{
			<Filled>k__BackingField = value;
		}
	}

	public string Showing
	{
		get
		{
			return <Showing>k__BackingField;
		}
		private set
		{
			<Showing>k__BackingField = value;
		}
	}

	public float BarShown
	{
		get
		{
			return <BarShown>k__BackingField;
		}
		private set
		{
			<BarShown>k__BackingField = value;
		}
	}

	public Texture Drawn => null;

	public string PlateShowing
	{
		get
		{
			return <PlateShowing>k__BackingField;
		}
		private set
		{
			<PlateShowing>k__BackingField = value;
		}
	}

	public static float LabelWidth(TextAsset font)
	{
		return 0f;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public void Refresh()
	{
	}

	private void Update()
	{
	}

	private void Thanked()
	{
	}

	private void Redraw(bool force)
	{
	}

	private void Plate(string line)
	{
	}

	private void Star(int x, int y, bool filled, bool bright)
	{
	}

	private void Dot(int x, int y, Color32 c)
	{
	}

	private static sbyte[] MakeStar()
	{
		return null;
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
	}

	private void Fill(int x, int y, int w, int h, Color32 colour)
	{
	}

	private void OnDestroy()
	{
	}

	internal static bool <MakeStar>g__In|71_0(int a, int b, ref GillaRip.Shape.<>c__DisplayClass71_0 P_2)
	{
		return false;
	}
}
public static class GillaRip
{
	private sealed class <>c__DisplayClass10_1
	{
		public int e;

		public RimGrid.<>c__DisplayClass10_0 CS$<>8__locals1;

		internal void <.ctor>b__1(int sq)
		{
		}
	}

	public struct Along
	{
		public Vector3 n;

		public Vector3 y;

		public Vector3 z;

		public float off;

		public static Along Middle => default;

		public bool IsMiddle => false;

		public string Key => null;

		public static Along Across(Vector3 normal, float off)
		{
			return default;
		}

		public Vector3 In(Vector3 p)
		{
			return default;
		}

		public Vector3 Out(Vector3 q)
		{
			return default;
		}

		public Vector3 WayIn(Vector3 d)
		{
			return default;
		}

		public Vector3 Way(Vector3 d)
		{
			return default;
		}
	}

	public class Half
	{
		internal Built builtSkin;

		internal Built builtInside;

		private Mesh skin_;

		private Mesh inside_;

		public Vector3 middle;

		public float across;

		public float took;

		public int loops;

		public int covered;

		public int open;

		public readonly float[] laps;

		public int rimEdges;

		public int fleshPoints;

		public Mesh skin => null;

		public Mesh inside => null;
	}

	internal class Built
	{
		public string name;

		public List<Vector3> at;

		public List<Vector3> normals;

		public List<Vector3> third;

		public List<Vector3> fourth;

		public List<Vector2> uv;

		public List<Vector4> second;

		public List<Vector2> secondShort;

		public BoneWeight[] weights;

		public Matrix4x4[] binds;

		public List<int>[] tris;

		public bool workOutNormals;

		public float flipNormals;

		public List<Vector2> thirdShort;
	}

	private class Source
	{
		public string name;

		public Vector3[] at;

		public Vector3[] faces;

		public Vector2[] uv;

		public BoneWeight[] weights;

		public Matrix4x4[] binds;

		public int[][] tris;
	}

	private class Shape
	{
		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass71_0
		{
			public bool[] inside;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass6_0
		{
			public Func<Vector3, Vector3, bool> splits;

			public Shape <>4__this;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass6_1
		{
			public Dictionary<long, int> mids;
		}

		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass6_2
		{
			public List<int> now;
		}

		public readonly List<Vector3> at;

		public readonly List<Vector3> faces;

		public readonly List<Vector2> uv;

		public readonly List<BoneWeight> weights;

		public List<int>[] tris;

		public int Between(int a, int b, float t)
		{
			return 0;
		}

		public void Refine(Func<Vector3, Vector3, bool> splits, int passes)
		{
		}

		public List<(int, int)> Clip(Func<Vector3, float> into)
		{
			return null;
		}

		private int <Refine>g__Mid|6_0(int a, int b, ref <>c__DisplayClass6_0 P_2, ref <>c__DisplayClass6_1 P_3)
		{
			return 0;
		}

		internal static void <Refine>g__Add|6_1(int a, int b, int c, ref <>c__DisplayClass6_2 P_3)
		{
		}

		private int <Clip>g__Cross|7_0(int keep, int gone, ref RimGrid.<>c__DisplayClass7_0 P_2)
		{
			return 0;
		}
	}

	private sealed class RimGrid
	{
		[StructLayout((LayoutKind)3)]
		private struct <>c__DisplayClass7_0
		{
			public Dictionary<long, int> on;

			public Func<Vector3, float> into;

			public Shape <>4__this;
		}

		private sealed class <>c__DisplayClass10_0
		{
			public RimGrid <>4__this;

			public int[] count;

			public int[] fill;

			public Action<int> <>9__0;

			internal void <.ctor>b__0(int sq)
			{
			}
		}

		private readonly List<(Vector2, Vector2)> edges;

		private readonly float size;

		private readonly float x0;

		private readonly float y0;

		private readonly int across;

		private readonly int down;

		private readonly int[] start;

		private readonly int[] inSquare;

		private readonly int[] seen;

		private int look;

		public RimGrid(List<(Vector2, Vector2)> edges, float size)
		{
		}

		private int Col(float x)
		{
			return 0;
		}

		private int Row(float y)
		{
			return 0;
		}

		private void Span(int e, Action<int> each)
		{
		}

		public float Nearest(Vector2 p)
		{
			return 0f;
		}
	}

	private sealed class <>c__DisplayClass23_0<T>
	{
		public Func<T> work;

		internal T <Next>b__0(Task _)
		{
			return default;
		}
	}

	private sealed class <>c__DisplayClass25_0
	{
		public Source source;

		public int side;

		public int tear;

		internal Half <PrepareMesh>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass31_0
	{
		public Mesh m;

		public Vector3[] at;

		public Vector3[] faces;

		public int[] corners;

		public Bounds bounds;

		internal GillaWounds.BoneShape <PrepareShape>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass39_0
	{
		public int sign;

		public int seed;

		public Along along;

		public Source read;

		internal Half <Cut>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass40_0
	{
		public int seed;

		public Along along;
	}

	private sealed class <>c__DisplayClass40_1
	{
		public Source r;

		public int side;

		public <>c__DisplayClass40_0 CS$<>8__locals1;

		internal Half <Begin>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass44_0
	{
		public float gone;

		public int sign;

		public int seed;

		internal bool <Work>b__0(Vector3 a, Vector3 b)
		{
			return false;
		}

		internal float <Work>g__Over|1(Vector3 p)
		{
			return 0f;
		}
	}

	private sealed class <>c__DisplayClass47_0
	{
		public Stopwatch clock;

		public Half half;

		public float lapFrom;

		public Shape s;

		public float fine;

		internal float <Bowl>g__Lap|0(int i)
		{
			return 0f;
		}

		internal int <Bowl>b__1(List<int> a, List<int> b)
		{
			return 0;
		}

		internal bool <Bowl>b__2(Vector3 a, Vector3 b)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass52_0
	{
		public Shape s;

		public Dictionary<Vector3Int, List<int>> cells;

		public Dictionary<int, List<int>> onward;

		internal int <Loops>g__Point|0(int v)
		{
			return 0;
		}

		internal void <Loops>g__TakeEdge|1(int a, int b)
		{
		}

		internal int <Loops>b__2(int x, int y)
		{
			return 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass56_0
	{
		public Shape c;
	}

	private sealed class <>c__DisplayClass58_0
	{
		public GillaWounds.BoneShape s;

		public float gone;

		public float thick;

		public int sign;

		public int seed;

		public Vector4[] holes;

		public Vector4[] axes;

		public Vector4[] sides;

		public int holeCount;

		public Vector3 faceAt;

		public float faceAcross;

		public Along along;

		internal object <Bones>b__0()
		{
			return null;
		}
	}

	public const int Seeds = default(int);

	public const int SawSeed = default(int);

	public const float SawTear = default(float);

	private const float Band = default(float);

	private const float FineSkin = default(float);

	private const float FineInside = default(float);

	private const float FineInsideSaw = default(float);

	private const float MostOff = default(float);

	public const float Deep = default(float);

	private const float PastFlesh = default(float);

	public static readonly ConcurrentQueue<string> OwnCutTimes;

	private static readonly Dictionary<(string, int, int), Task<Half>> cuts;

	private static Task queue;

	private static readonly ProfilerMarker CutMark;

	private static readonly ProfilerMarker MeshMark;

	private static int made;

	public static int RimGridMisses;

	public static bool Ready => false;

	private static Mesh Make(Built b)
	{
		return null;
	}

	public static void FleshChannels(Mesh m)
	{
	}

	public static bool DrawsFlesh(Material[] mats)
	{
		return false;
	}

	private static Source Read(Mesh m)
	{
		return null;
	}

	private static Task<T> Next<T>(Func<T> work)
	{
		return null;
	}

	public static void Prepare(Dismemberment body)
	{
	}

	private static void PrepareMesh(Mesh mesh)
	{
	}

	public static int PickSeed()
	{
		return 0;
	}

	public static void MakeOneMore()
	{
	}

	private static void PrepareShape(Mesh m)
	{
	}

	public static float Line(float y, float z, int seed)
	{
		return 0f;
	}

	public static float Into(Vector3 p, int sign, int seed)
	{
		return 0f;
	}

	internal static BoneWeight MixWeights(BoneWeight a, BoneWeight b, float t)
	{
		return default;
	}

	private static BoneWeight Mix(BoneWeight a, BoneWeight b, float t)
	{
		return default;
	}

	private static int AddBone(Span<int> bone, Span<float> much, int n, int which, float how)
	{
		return 0;
	}

	public static Half Cut(Mesh source, int sign, int seed)
	{
		return null;
	}

	public static Half Cut(Mesh source, int sign, int seed, Along along)
	{
		return null;
	}

	public static void Begin(Mesh source, int seed, Along along, CancellationToken drop = default(CancellationToken))
	{
	}

	public static bool IsReady(Mesh source, int seed, Along along)
	{
		return false;
	}

	public static void Forget(Mesh source, int seed, Along along)
	{
	}

	private static Half Work(Source source, int sign, int seed)
	{
		return null;
	}

	private static Half Work(Source source, int sign, int seed, Along along)
	{
		return null;
	}

	private static void Back(Half half, Along along)
	{
	}

	private static Built Skin(Shape s, Source source, Func<Vector3, float> over, float tearScale)
	{
		return null;
	}

	private static void Bowl(Shape s, List<(int, int)> rim, Source source, Half half, int sign, int seed, float handed, Stopwatch clock = null)
	{
	}

	private static Vector2 YZ(Vector3 p)
	{
		return default;
	}

	private static float ToSegment(Vector2 p, Vector2 a, Vector2 b)
	{
		return 0f;
	}

	private static List<List<int>> Loops(Shape s, List<(int, int)> rim, Half half)
	{
		return null;
	}

	private static float Area(Shape s, List<int> loop)
	{
		return 0f;
	}

	private static bool Inside(Shape s, List<int> loop, Vector2 p)
	{
		return false;
	}

	private static void EarClip(Shape c, int start, int count)
	{
	}

	private static void Flip(Shape c)
	{
	}

	public static Task<object> Bones(Mesh whole, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross)
	{
		return null;
	}

	public static Task<object> Bones(Mesh whole, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross, Along along)
	{
		return null;
	}

	public static Mesh BoneMesh(object made)
	{
		return null;
	}

	private static Built Bone(GillaWounds.BoneShape s, float gone, float thick, int sign, int seed, Vector4[] holes, Vector4[] axes, Vector4[] sides, int holeCount, Vector3 faceAt, float faceAcross, Along along)
	{
		return null;
	}

	public static Mesh Trim(Mesh whole, int sign, int seed)
	{
		return null;
	}

	public static Mesh Trim(Mesh whole, int sign, int seed, Along along)
	{
		return null;
	}

	internal static Vector2Int <Bowl>g__SquareOf|47_3(Vector2 p)
	{
		return default;
	}

	internal static float <EarClip>g__Turn|55_0(Vector2 a, Vector2 b, Vector2 d)
	{
		return 0f;
	}

	internal static float <Flip>g__Across|56_0(int a, int b, int d, ref <>c__DisplayClass56_0 P_3)
	{
		return 0f;
	}

	internal static float <Flip>g__Turn|56_1(Vector2 a, Vector2 b, Vector2 d)
	{
		return 0f;
	}

	internal static int <Bone>g__Put|60_0(Vector3 at, Vector3 face, float isBreak, float byBreak, ref GillaSawHits.<>c__DisplayClass60_0 P_4)
	{
		return 0;
	}
}
public static class GillaSaw
{
	public const byte Door = default(byte);

	public const float Width = default(float);

	public const float BiteEvery = default(float);

	private const float MostCutWait = default(float);

	private static readonly List<(Func<bool>, Action, float)> waitingCuts;

	public static int CutsWaiting => 0;

	private static void ForgetCuts()
	{
	}

	public static void WhenCut(Func<bool> ready, Action then)
	{
	}

	internal static void PumpCuts()
	{
	}

	public static void Bite(Dismemberment copy, GoreSection section, int slot, GillaRip.Along along, Vector3 middle, Vector3 way, Vector3 half, bool bleed)
	{
	}

	public static void Spurt(GillaWounds w, GoreSection section, Vector3 middle, Vector3 way, Vector3 half, Material blood)
	{
	}

	public static void CutPart(Dismemberment copy, ApePart part, GillaRip.Along along, Vector3 impulse)
	{
	}

	public static bool Resawable(Dismemberment copy, ApePart part)
	{
		return false;
	}

	public static bool PartOf(GoreSection s, out ApePart part)
	{
		part = default;
		return false;
	}

	public static bool ArmOf(GoreSection s, out ApePart part)
	{
		part = default;
		return false;
	}
}
public class GillaSawPump : MonoBehaviour
{
	private static GillaSawPump instance;

	private static void Forget()
	{
	}

	internal static void Ensure()
	{
	}

	private void Update()
	{
	}
}
public class GillaSawHits : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass60_0
	{
		public List<Vector3> verts;

		public List<Vector3> faces;

		public List<Vector2> uv;

		public List<Vector4> opening;

		public Vector4 open;

		public List<Vector2> depth;

		public GillaRip.Along along;

		public int sign;

		public int seed;

		public float visible;

		public List<Vector3> wayOut;

		public Vector3 way;
	}

	private class Cut
	{
		public NetworkApe ape;

		public GillaDummy dummy;

		public GillaCorpse body;

		public GillaWounds wounds;

		public GoreSection section;

		public int slot;

		public GillaRip.Along along;

		public Vector3 entry;

		public Vector3 way;

		public string bone;

		public float units;

		public float halfLength;

		public float through;

		public float depth;

		public float touched;

		public bool done;

		public bool Same(NetworkApe a, GillaDummy d, GillaCorpse b, GoreSection s)
		{
			return false;
		}
	}

	private class Foreseen
	{
		public GillaWounds w;

		public GillaRip.Along along;

		public List<Mesh> meshes;

		public CancellationTokenSource drop;

		public float at;

		public float seen;
	}

	private struct Plane
	{
		public string bone;

		public Vector3 entry;

		public Vector3 way;

		public float units;

		public float stretch;

		public GillaRip.Along along;
	}

	public RobotSaw saw;

	private string <Sawing>k__BackingField;

	private float <Through>k__BackingField;

	private int <Bites>k__BackingField;

	private int <Throughs>k__BackingField;

	private GoreSection <LastThroughSection>k__BackingField;

	private GillaRip.Along <LastThrough>k__BackingField;

	private Vector3 <BiteAt>k__BackingField;

	private Vector3 <BiteNormal>k__BackingField;

	private Vector3 <BiteWay>k__BackingField;

	private const float KeepCut = default(float);

	private const float MostSlant = default(float);

	private static readonly Vector3 HeadMiddle;

	private const float HeadRadius = default(float);

	private const float HeadLowest = default(float);

	private const float SprayEvery = default(float);

	private const float BitsEvery = default(float);

	internal const int SprayDrops = default(int);

	internal const int SpurtDrops = default(int);

	private Transform sprocket;

	private Transform nose;

	private Transform[] links;

	private readonly List<(GoreSection, Vector3, Vector3, float)> shapes;

	private readonly List<Cut> cuts;

	private readonly HashSet<(UnityEngine.Object, GoreSection)> outFirst;

	private readonly HashSet<(UnityEngine.Object, GoreSection)> inPart;

	private float sprayIn;

	private float bitsIn;

	private readonly Dictionary<UnityEngine.Object, float> killed;

	private readonly Dictionary<int, float> killedOwners;

	private const float KilledFor = default(float);

	private const float ForeseeReach = default(float);

	private const float ForeseeEvery = default(float);

	private const float ForeseeKeep = default(float);

	private const float NearAngle = default(float);

	private const float NearOff = default(float);

	private readonly Dictionary<(UnityEngine.Object, GoreSection), Foreseen> foreseen;

	private int <Foresaw>k__BackingField;

	private int <UsedForeseen>k__BackingField;

	private string <LastForeseeMiss>k__BackingField;

	private const float PieceSeconds = default(float);

	private Vector3 lastBack;

	private Vector3 lastTip;

	private bool hadBar;

	private int <Slices>k__BackingField;

	private readonly Dictionary<PieceKey, float> inPiece;

	private readonly List<(GillaPieceId, Vector3)> touching;

	private readonly List<PieceKey> stillIn;

	private readonly HashSet<PieceKey> touchingNow;

	private readonly HashSet<PieceKey> waiting;

	private const float JustCut = default(float);

	public string Sawing
	{
		get
		{
			return <Sawing>k__BackingField;
		}
		private set
		{
			<Sawing>k__BackingField = value;
		}
	}

	public float Through
	{
		get
		{
			return <Through>k__BackingField;
		}
		private set
		{
			<Through>k__BackingField = value;
		}
	}

	public int Bites
	{
		get
		{
			return <Bites>k__BackingField;
		}
		private set
		{
			<Bites>k__BackingField = value;
		}
	}

	public int Throughs
	{
		get
		{
			return <Throughs>k__BackingField;
		}
		private set
		{
			<Throughs>k__BackingField = value;
		}
	}

	public GoreSection LastThroughSection
	{
		get
		{
			return <LastThroughSection>k__BackingField;
		}
		private set
		{
			<LastThroughSection>k__BackingField = value;
		}
	}

	public GillaRip.Along LastThrough
	{
		get
		{
			return <LastThrough>k__BackingField;
		}
		private set
		{
			<LastThrough>k__BackingField = value;
		}
	}

	public Vector3 BiteAt
	{
		get
		{
			return <BiteAt>k__BackingField;
		}
		private set
		{
			<BiteAt>k__BackingField = value;
		}
	}

	public Vector3 BiteNormal
	{
		get
		{
			return <BiteNormal>k__BackingField;
		}
		private set
		{
			<BiteNormal>k__BackingField = value;
		}
	}

	public Vector3 BiteWay
	{
		get
		{
			return <BiteWay>k__BackingField;
		}
		private set
		{
			<BiteWay>k__BackingField = value;
		}
	}

	public int Foresaw
	{
		get
		{
			return <Foresaw>k__BackingField;
		}
		private set
		{
			<Foresaw>k__BackingField = value;
		}
	}

	public int UsedForeseen
	{
		get
		{
			return <UsedForeseen>k__BackingField;
		}
		private set
		{
			<UsedForeseen>k__BackingField = value;
		}
	}

	public string LastForeseeMiss
	{
		get
		{
			return <LastForeseeMiss>k__BackingField;
		}
		private set
		{
			<LastForeseeMiss>k__BackingField = value;
		}
	}

	public int Slices
	{
		get
		{
			return <Slices>k__BackingField;
		}
		private set
		{
			<Slices>k__BackingField = value;
		}
	}

	private void Start()
	{
	}

	public bool Bar(out Vector3 back, out Vector3 tip, out Vector3 normal, out float half)
	{
		back = default;
		tip = default;
		normal = default;
		half = default;
		return false;
	}

	private void LateUpdate()
	{
	}

	private void Foresee(UnityEngine.Object who, GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb)
	{
	}

	private static bool Near(GillaRip.Along a, GillaRip.Along b)
	{
		return false;
	}

	private static float Turned(GillaRip.Along a, GillaRip.Along b)
	{
		return 0f;
	}

	private static float Moved(GillaRip.Along a, GillaRip.Along b)
	{
		return 0f;
	}

	private static bool Done(Foreseen f)
	{
		return false;
	}

	private void Drop((UnityEngine.Object, GoreSection) key, Foreseen f)
	{
	}

	private void DropForeseen(bool all)
	{
	}

	public bool Waiting(PieceKey key)
	{
		return false;
	}

	private void Pieces(Vector3 back, Vector3 tip, Vector3 normal, float half, float dt)
	{
	}

	private Cut Find(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GoreSection section)
	{
		return null;
	}

	private bool PlaneOf(GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb, out Plane p)
	{
		p = default;
		return false;
	}

	private Cut Begin(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GillaWounds w, GoreSection section, Vector3 onBar, Vector3 onShape, float radius, Vector3 normal, Vector3 limb)
	{
		return null;
	}

	private void Saw(Cut c, float dt, Vector3 at, Vector3 onBar, Vector3 barWay, float half)
	{
	}

	internal static Vector3 Across(Vector3 normal, Vector3 axis, float most)
	{
		return default;
	}

	private void Send(Cut c)
	{
	}

	private void SendThrough(Cut c)
	{
	}

	private void Spray(Cut c, Vector3 at, Vector3 onBar, Vector3 barWay, float dt)
	{
	}

	private void Forget()
	{
	}

	private static float Closest(Vector3 a0, Vector3 a1, Vector3 b0, Vector3 b1, out Vector3 onA, out Vector3 onB)
	{
		onA = default;
		onB = default;
		return 0f;
	}

	private bool <Pieces>b__103_0(PieceKey k)
	{
		return false;
	}
}
public sealed class GillaSceneGuard : SceneManagerAPI
{
	public const string LoadingScene = null;

	public const string LobbyScene = null;

	private static GillaSceneGuard guard;

	private static AsyncOperation lobbyLoad;

	private static bool lobbyAsking;

	private static bool takingOut;

	private static readonly HashSet<string> let;

	private static int arrived;

	private static int <Refused>k__BackingField;

	private static string <LastRefused>k__BackingField;

	public static int Refused
	{
		get
		{
			return <Refused>k__BackingField;
		}
		private set
		{
			<Refused>k__BackingField = value;
		}
	}

	public static string LastRefused
	{
		get
		{
			return <LastRefused>k__BackingField;
		}
		private set
		{
			<LastRefused>k__BackingField = value;
		}
	}

	public static bool On => false;

	private static void Install()
	{
	}

	private static void Remove()
	{
	}

	public static AsyncOperation LoadLobby(string scene)
	{
		return null;
	}

	public static void Keep()
	{
	}

	protected override AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
	{
		return null;
	}

	protected override AsyncOperation UnloadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
	{
		outSuccess = default;
		return null;
	}

	private static bool Lets(string name, LoadSceneMode mode)
	{
		return false;
	}

	private static bool EditorAsked()
	{
		return false;
	}

	private static void Refuse(string asked)
	{
	}

	public static string Caller()
	{
		return null;
	}

	private static void Arrived(Scene scene, LoadSceneMode mode)
	{
	}

	private static string NameOf(string sceneName, int buildIndex)
	{
		return null;
	}

	private static string Quoted(string sceneName, int buildIndex)
	{
		return null;
	}

	private static string Cut(string s, int most)
	{
		return null;
	}
}
public static class GillaSharpen
{
	public const float Strength = default(float);

	private static readonly int Id;

	public static void Set(float strength)
	{
	}

	private static void Boot()
	{
	}
}
public class GillaSinkPlatform : MonoBehaviour
{
	public int index;

	public Vector3 home;

	public Quaternion homeTurn;

	public const float Depth = default(float);

	public static (float, float, float, float) Times(int round)
	{
		return default;
	}

	public static float Cycle(int round)
	{
		return 0f;
	}

	public static float Under(float t, int round)
	{
		return 0f;
	}

	public static (float, float) At(float t, int seed, int round)
	{
		return default;
	}

	public bool Show(float t, int round)
	{
		return false;
	}
}
public static class GillaSkin
{
	private sealed class <>c__DisplayClass61_0
	{
		public GillaSawHits <>4__this;

		public Vector3 back;

		public Vector3 tip;

		public float half;

		public Vector3 normal;

		public float bestIn;

		public GillaSawHits.Cut best;

		public Vector3 bestAt;

		public Vector3 bestBar;

		internal void <LateUpdate>g__Try|0(NetworkApe ape, GillaDummy dummy, GillaCorpse body, GillaWounds w)
		{
		}

		internal bool <LateUpdate>b__1((UnityEngine.Object, GoreSection) k)
		{
			return false;
		}
	}

	private static float[] shapeOn;

	private const int Ways = default(int);

	private static readonly Dictionary<Mesh, GillaSlice.Points> made;

	private static readonly List<Mesh> gone;

	private const int Most = default(int);

	private static readonly List<SkinnedMeshRenderer> found;

	private static Matrix4x4[] boneTo;

	private static bool[] boneHas;

	private static float[] nearD;

	private static Vector3[] nearP;

	private static Vector3[] nearN;

	public static float Nearest(Component body, List<Vector3> at)
	{
		return 0f;
	}

	private static GillaSlice.Points Of(Mesh m, Material[] mats)
	{
		return null;
	}
}
public struct PieceKey(byte kind, int id, byte part, int path) : !0
{
	public const byte Half = default(byte);

	public const byte Part = default(byte);

	public const byte Sawn = default(byte);

	public const byte SawnBody = default(byte);

	public byte kind = 0;

	public byte part = 0;

	public int id = 0;

	public int path = 0;

	public int Depth => 0;

	public bool Valid => false;

	public PieceKey Child(int side)
	{
		return default;
	}

	public bool Equals(PieceKey o)
	{
		return false;
	}

	public override bool Equals(object o)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override string ToString()
	{
		return null;
	}
}
public class GillaPieceId : MonoBehaviour
{
	public PieceKey key;

	public GillaCorpse body;

	public float bornAt;

	public static readonly Dictionary<PieceKey, GillaPieceId> Out;

	public static readonly List<GillaPieceId> All;

	private Collider[] colliders;

	internal int heldBy;

	internal bool heldRight;

	internal Vector3 heldPos;

	internal Quaternion heldRot;

	internal const int NotHeld = default(int);

	public Collider[] Colliders => null;

	public bool Held => false;

	public (int, bool) HeldIn => default;

	public bool OnItsOwn => false;

	private static void Forget()
	{
	}

	public void Set(PieceKey k, GillaCorpse of)
	{
	}

	private void LateUpdate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}
}
public static class GillaSlice
{
	private class Points
	{
		public int count;

		public int[] bone;

		public float[] weight;

		public Vector3[] at;

		public Vector3[] way;

		public Vector3[][] shape;
	}

	private class Source
	{
		public string name;

		public Vector3[] at;

		public Vector3[] normals;

		public Vector4[] tangents;

		public Color[] colors;

		public readonly List<Vector4>[] uvs;

		public int[][] tris;

		public Material[] materials;

		public bool shadows;

		public bool cut;

		public bool plus;

		public Bounds bounds;
	}

	private class Side
	{
		public readonly List<Vector3> at;

		public readonly List<Vector3> normals;

		public readonly List<Vector4> tangents;

		public readonly List<Color> colors;

		public readonly List<Vector4>[] uvs;

		public List<int>[] tris;

		public readonly Dictionary<int, int> from;

		public readonly Dictionary<long, int> onEdge;

		public int Count => 0;
	}

	public const int MostDepth = default(int);

	public const float LeastSize = default(float);

	public const float Reach = default(float);

	public const float Settle = default(float);

	private const int LeastTriangles = default(int);

	public static string LastRefused;

	public const int MostPieces = default(int);

	private const float EachSide = default(float);

	private const int Samples = default(int);

	private const float SweepStep = default(float);

	private const int MostSweeps = default(int);

	private const float MostJoin = default(float);

	private const float MostAcross = default(float);

	private const float LipSoak = default(float);

	private static readonly string[] Frames;

	private static int <Made>k__BackingField;

	public static float LastOpen;

	public static float WorstOpen;

	private static int countedAt;

	private static int counted;

	public static int Made
	{
		get
		{
			return <Made>k__BackingField;
		}
		private set
		{
			<Made>k__BackingField = value;
		}
	}

	public static int SlicesOut => 0;

	private static void Forget()
	{
	}

	public static void Name(GameObject piece, PieceKey key, GillaCorpse body = null)
	{
	}

	public static GillaPieceId Find(PieceKey key)
	{
		return null;
	}

	public static GillaPieceId NearestFree(Vector3 at, float reach, out float away)
	{
		away = default;
		return null;
	}

	public static void HoldIt(PlayerRef by, bool right, PieceKey key, Vector3 pos, Quaternion rot)
	{
	}

	public static void LetGo(PlayerRef by, bool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin)
	{
	}

	public static GillaPieceId HeldIn(int by, bool right)
	{
		return null;
	}

	private static void Free(GillaPieceId p, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin)
	{
	}

	public static void GoneWith(GillaCorpse body)
	{
	}

	public static bool Ready(GillaPieceId p)
	{
		return false;
	}

	private static bool Sliceable(GillaPieceId p)
	{
		return false;
	}

	public static void Touching(Vector3 back, Vector3 tip, float reach, List<(GillaPieceId, Vector3)> found, bool all = default(bool), Vector3? back0 = null, Vector3? tip0 = null)
	{
	}

	public static bool Slice(GillaPieceId piece, Vector3 point, Vector3 normal, out byte frame, out Vector3 localPoint, out Vector3 localNormal)
	{
		frame = default;
		localPoint = default;
		localNormal = default;
		return false;
	}

	public static bool Apply(PieceKey key, byte frame, Vector3 localPoint, Vector3 localNormal, Vector3 near, float most)
	{
		return false;
	}

	private static Transform FrameOf(GillaPieceId piece, Vector3 point, out byte frame)
	{
		frame = default;
		return null;
	}

	private static Transform Bone(GillaPieceId piece, string name)
	{
		return null;
	}

	private static Vector3 Middle(GillaPieceId piece)
	{
		return default;
	}

	private static bool Cut(GillaPieceId piece, Vector3 point, Vector3 normal)
	{
		return false;
	}

	private static bool Across(GillaPieceId piece, Vector3 point, Vector3 normal, out float through)
	{
		through = default;
		return false;
	}

	private static List<Source> Read(GillaPieceId piece, Transform root, Vector3 point, List<Mesh> made)
	{
		return null;
	}

	private static Side Whole(Source s)
	{
		return null;
	}

	private static Side NewSide(Source s)
	{
		return null;
	}

	private static int Take(Side side, Source s, int i)
	{
		return 0;
	}

	private static int OnEdge(Side side, Source s, int i, int j, float t)
	{
		return 0;
	}

	private static (Side, Side) Split(Source s, Vector3 p, Vector3 n, List<(Vector3, Vector3)> segments)
	{
		return default;
	}

	private static List<int> Cap(List<(Vector3, Vector3)> segments, Vector3 p, Vector3 n, out List<Vector3> at, out List<float> lip)
	{
		at = null;
		lip = null;
		return null;
	}

	private static float Area(Vector2[] poly)
	{
		return 0f;
	}

	private static bool Within(Vector2 q, Vector2[] poly)
	{
		return false;
	}

	private static List<int> EarClip(Vector2[] poly)
	{
		return null;
	}

	private static bool InTriangle(Vector2 q, Vector2 a, Vector2 b, Vector2 c)
	{
		return false;
	}

	private static GameObject Build(GillaPieceId was, PieceKey key, Transform root, List<(Source, Side)> parts, List<int> capTris, List<Vector3> capAt, List<float> capLip, Vector3 faces, Vector3 nL, GillaGoreAssets gore, TornPiece source, GillaCorpse body, float mass, Vector3 going, Vector3 spin)
	{
		return null;
	}

	private static float WholeVolume(List<(Source, Side)> parts, Bounds side)
	{
		return 0f;
	}

	internal static int <Cap>g__PointOf|52_0(Vector3 v, ref GillaSonar.<>c__DisplayClass52_0 P_1)
	{
		return 0;
	}

	internal static void <Cap>g__Link|52_1(int a, int b, ref GillaSonar.<>c__DisplayClass52_0 P_2)
	{
	}

	internal static Vector2 <Cap>g__Flat|52_2(int i, ref GillaSonar.<>c__DisplayClass52_0 P_1)
	{
		return default;
	}

	internal static long <Cap>g__Edge|52_3(int a, int b)
	{
		return 0L;
	}

	internal static void <Cap>g__Walk|52_4(int start, ref GillaSonar.<>c__DisplayClass52_0 P_1)
	{
	}

	internal static Vector3 <Cap>g__First|52_5(List<int> c, ref GillaSonar.<>c__DisplayClass52_0 P_1)
	{
		return default;
	}

	internal static Vector3 <Cap>g__Last|52_6(List<int> c, ref GillaSonar.<>c__DisplayClass52_0 P_1)
	{
		return default;
	}

	internal static int <Cap>g__Mid|52_7(int a, int b, ref GillaSonar.<>c__DisplayClass52_0 P_2)
	{
		return 0;
	}
}
public class GillaSonar : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass52_0
	{
		public Dictionary<Vector3Int, List<int>> cells;

		public List<Vector3> points;

		public Dictionary<int, List<int>> next;

		public Vector3 p;

		public Vector3 u;

		public Vector3 w;

		public HashSet<long> used;

		public List<List<int>> rings;

		public List<List<int>> loose;

		public Dictionary<long, int> mids;

		public List<Vector3> points3;
	}

	public Material ghost;

	public AudioClip ping;

	public float every;

	[NonSerialized]
	public float lasts;

	public Color apeColour;

	public Color monsterColour;

	private static bool <On>k__BackingField;

	private static float <Fade>k__BackingField;

	private static bool <Pulsing>k__BackingField;

	private static int <Pings>k__BackingField;

	public static readonly List<(GameObject, bool)> Extra;

	private const float JustDied = default(float);

	private static readonly int ColorId;

	private static readonly int FadeId;

	private static GillaSonar current;

	private readonly Dictionary<SkinnedMeshRenderer, GillaSplashDirector.Copy> ghosts;

	private readonly List<GillaSplashDirector.Copy> lit;

	private readonly List<SkinnedMeshRenderer> gone;

	private readonly List<SkinnedMeshRenderer> parts;

	private MaterialPropertyBlock block;

	private AudioClip[] pings;

	private int lastPulse;

	private float nextSweep;

	public static bool On
	{
		get
		{
			return <On>k__BackingField;
		}
		private set
		{
			<On>k__BackingField = value;
		}
	}

	public static float Fade
	{
		get
		{
			return <Fade>k__BackingField;
		}
		private set
		{
			<Fade>k__BackingField = value;
		}
	}

	public static bool Pulsing
	{
		get
		{
			return <Pulsing>k__BackingField;
		}
		private set
		{
			<Pulsing>k__BackingField = value;
		}
	}

	public static int Pings
	{
		get
		{
			return <Pings>k__BackingField;
		}
		private set
		{
			<Pings>k__BackingField = value;
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static bool Yours(GillaModeRound round)
	{
		return false;
	}

	public static bool Glows(GillaModeRound round, PlayerRef who, out bool hunter)
	{
		hunter = default;
		return false;
	}

	private static bool InIt(byte part)
	{
		return false;
	}

	public static void ForScreen(bool drawing)
	{
	}

	private void Update()
	{
	}

	private void Glow(GameObject body, Color c, float fade, bool screenOnly, int frame)
	{
	}

	private GillaSplashDirector.Copy Ghost(SkinnedMeshRenderer src)
	{
		return null;
	}
}
public class GillaSpawnables : ScriptableObject
{
	public GameObject dynamite;

	public GameObject dummy;

	public GameObject egg;

	public GameObject bearTrap;

	public GameObject pickaxe;

	public GameObject woodPickaxe;

	public GameObject metalPickaxe;

	public GameObject backpack;

	private static GillaSpawnables loaded;

	public static GillaSpawnables Get()
	{
		return null;
	}
}
public class GillaSplashDirector : MonoBehaviour
{
	private sealed class Copy
	{
		public SkinnedMeshRenderer glow;

		public int wanted;

		public bool screenOnly;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<GillaSplashSpectate.Footprint, Vector3> <>9__52_1;

		public static Func<GillaSplashPool, GillaSplashLayout.Hall> <>9__52_0;

		public static Func<GameObject, Stack<GameObject>> <>9__54_0;

		public static Func<GillaSplashPool, List<GillaSplashSpectate.Footprint>> <>9__57_0;

		internal GillaSplashLayout.Hall <get_Halls>b__52_0(GillaSplashPool p)
		{
			return default;
		}

		internal Vector3 <get_Halls>b__52_1(GillaSplashSpectate.Footprint s)
		{
			return default;
		}

		internal Stack<GameObject> <Prepare>b__54_0(GameObject _)
		{
			return null;
		}

		internal List<GillaSplashSpectate.Footprint> <Put>b__57_0(GillaSplashPool _)
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass55_0
	{
		public int style;

		public int round;

		public System.Random rng;

		internal IEnumerable<GillaSplashLayout.Spot> <Preview>b__0(GillaSplashLayout.Hall hall)
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass57_0
	{
		public GillaSplashLayout.Spot spot;

		internal bool <Put>b__1(GillaSplashPool p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass61_0
	{
		public Transform[] all;

		internal Transform <Wading>b__0(string n)
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass61_1
	{
		public string n;

		internal bool <Wading>b__1(Transform t)
		{
			return false;
		}
	}

	public GillaSplashPool[] pools;

	public GameObject[] kinds;

	public Material[] decks;

	public Material[] sides;

	public Material outline;

	public GameObject monsterPrefab;

	public Transform spawn;

	public float drag;

	public float noiseEvery;

	public AudioClip[] splashSounds;

	public AudioClip[] dipSounds;

	public AudioClip[] wadeSounds;

	private static GillaSplashDirector <Instance>k__BackingField;

	private const float CheckEvery = default(float);

	private readonly List<GameObject> local;

	private float offlineFor;

	private float nextCheck;

	private readonly bool[] wasIn;

	private readonly Vector3[] lastAt;

	private readonly float[] nextWake;

	private readonly Dictionary<Transform, (Vector3, float)> others;

	private Vector3 lastNoise;

	private float nextNoise;

	private Renderer murk;

	private Material murkMat;

	private AudioLowPassFilter muffle;

	private readonly float[] asked;

	private readonly float[] sunk;

	private static readonly int SunkId;

	private readonly List<GameObject> standing;

	private readonly List<int> standingKinds;

	private readonly List<GillaSinkPlatform> sinkers;

	private Transform[] hallGroups;

	private Stack<GameObject>[] spare;

	private bool[] hasPlatforms;

	private int hallsOut;

	private int built;

	private readonly Dictionary<GillaSplashMonster, Transform[]> limbs;

	private readonly Dictionary<Transform, (Vector3, float)> wading;

	private int <Style>k__BackingField;

	private const float WakeEvery = default(float);

	private const float WakeSpeed = default(float);

	public static GillaSplashDirector Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public int Style
	{
		get
		{
			return <Style>k__BackingField;
		}
		private set
		{
			<Style>k__BackingField = value;
		}
	}

	public IReadOnlyList<GameObject> Standing => null;

	public IReadOnlyList<GillaSinkPlatform> Sinkers => null;

	public GillaSplashLayout.Hall[] Halls => null;

	public Transform HallGroup(int hall)
	{
		return null;
	}

	private void Awake()
	{
	}

	private void Prepare()
	{
	}

	public void Preview(int style, int round, int seed)
	{
	}

	private void FollowLayout()
	{
	}

	private void Put(List<GillaSplashLayout.Spot> spots)
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void HallsOut()
	{
	}

	private void Wading(float dt)
	{
	}

	private static void Wake(Vector3 at, Vector3 was, float dt, ref float next)
	{
	}

	private void Wakes(float dt)
	{
	}

	private void Sinking()
	{
	}

	private void Spawning()
	{
	}

	private void ClearLocal()
	{
	}

	private void MakeMissing(NetworkRunner runner)
	{
	}

	private static GillaSplashMonster MonsterIn(int index)
	{
		return null;
	}

	private void You(float dt)
	{
	}

	private void Heard(GillaSplashPool pool, Vector3 at, float strength, bool entering)
	{
	}

	public static void Show(Vector3 at, float strength, bool entering)
	{
	}

	private void Underwater(bool under, Transform head)
	{
	}

	private static Vector3 Flat(Vector3 v)
	{
		return default;
	}
}
public class GillaSplashGame : NetworkBehaviour
{
	private sealed class <>c__DisplayClass69_0
	{
		public byte index;

		internal void <MakeMissing>b__0(NetworkRunner r, NetworkObject obj)
		{
		}
	}

	private sealed class <>c__DisplayClass102_0
	{
		public int[] counts;

		public int most;

		internal bool <BeginGame>b__0(int i)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass98_0
	{
		public byte part;

		public GillaSplashGame <>4__this;

		internal bool <Count>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	public const byte Vote = default(byte);

	public const byte Start = default(byte);

	public const byte Race = default(byte);

	public const byte Results = default(byte);

	public const byte Over = default(byte);

	public const byte Racing = default(byte);

	public const byte Through = default(byte);

	public const byte Out = default(byte);

	public const byte Dead = default(byte);

	public const int Maps = default(int);

	public const int Levels = default(int);

	public const int MaxRounds = default(int);

	public const int MaxPlatforms = default(int);

	public static float VoteSeconds;

	public static float StartSeconds;

	public static float ResultsSeconds;

	public static float OverSeconds;

	public static float FirstRaceSeconds;

	public static float RaceSecondsLess;

	public static float LeastRaceSeconds;

	public static int DarkFromRound;

	public static bool KeepGoing;

	public static bool RaceToTheClock;

	private byte _Phase;

	private float _VoteEnds;

	private SerializableDictionary<PlayerRef, byte> _Votes;

	private byte _Map;

	private int _Round;

	private int _Starts;

	private float _PhaseEnds;

	private NetworkBool _Sinking;

	private SerializableDictionary<PlayerRef, byte> _Players;

	private float[] _SinkAt;

	private int _Layouts;

	private int _PlatformCount;

	private int[] _Platforms;

	private int _LayoutCheck;

	private static readonly GillaNetWatch.Single<GillaSplashGame> games;

	private const float StoodBudget = default(float);

	private const float StoodReach = default(float);

	public byte Phase
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float VoteEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> Votes => default;

	public byte Map
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Round
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Starts
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float PhaseEnds
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public NetworkBool Sinking
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public NetworkDictionary<PlayerRef, byte> Players => default;

	public NetworkArray<float> SinkAt => default;

	public int Layouts
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int PlatformCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public NetworkArray<int> Platforms => default;

	public int LayoutCheck
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static GillaSplashGame Current => null;

	public bool Live => false;

	public float Now => 0f;

	public int Level => 0;

	public bool Dark => false;

	public bool Tied => false;

	private static void Forget()
	{
	}

	public static int LevelOf(int round)
	{
		return 0;
	}

	public static float Dimness(int round)
	{
		return 0f;
	}

	public static float RaceSeconds(int round)
	{
		return 0f;
	}

	public override void Spawned()
	{
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
	}

	public void RPC_Vote(byte map, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Finished(RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Died(RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Stood(int platform, RpcInfo info = default(RpcInfo))
	{
	}

	private bool StoodOn(PlayerRef p, int platform)
	{
		return false;
	}

	public bool InRace(PlayerRef p)
	{
		return false;
	}

	public int Count(byte part)
	{
		return 0;
	}

	public int VotesFor(int map)
	{
		return 0;
	}

	private bool InRoom(PlayerRef p)
	{
		return false;
	}

	public override void FixedUpdateNetwork()
	{
	}

	private void BeginGame()
	{
	}

	private void StartRound()
	{
	}

	private void LayOut()
	{
	}

	public int CheckNow()
	{
		return 0;
	}

	private void EndRace()
	{
	}

	private void NextRound()
	{
	}

	private void ClearSinking()
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Vote@Invoker1533595928([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Finished@Invoker3009007143([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Died@Invoker2665585797([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Stood@Invoker4031950739([In] ref RpcInvokeContext context)
	{
	}
}
public class GillaSplashGate : MonoBehaviour
{
	public Transform[] doors;

	public Collider block;

	public float rise;

	public float seconds;

	public AudioClip[] moveSounds;

	private Vector3[] rest;

	private float open;

	private bool want;

	public bool Open => false;

	private void Awake()
	{
	}

	public void Set(bool up)
	{
	}

	private void Update()
	{
	}
}
public static class GillaSplashLayout
{
	private sealed class <>c__DisplayClass99_0
	{
		public int map;

		public GillaSplashGame <>4__this;

		internal bool <VotesFor>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	public struct Kind(string name, string model, float across, float along, bool safe = default(bool))
	{
		public string name = null;

		public string model = null;

		public float across = 0f;

		public float along = 0f;

		public bool safe = false;
	}

	public struct Spot
	{
		public int kind;

		public float x;

		public float z;

		public float yaw;
	}

	public struct Hall
	{
		public Rect water;

		public Vector3[] pillars;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass17_0
	{
		public System.Random rng;

		public string[] picks;

		public float safeShare;

		public float lo;

		public float hi;

		public Rect w;

		public Hall hall;
	}

	public static readonly Kind[] Kinds;

	public const int Styles = default(int);

	public const int MostInAHall = default(int);

	private static readonly string[][][] Picks;

	private const float Grid = default(float);

	private const float YawStep = default(float);

	public static float Hard(int round)
	{
		return 0f;
	}

	public static (float, float) Gaps(int style, int round)
	{
		return default;
	}

	public static int HowMany(int round)
	{
		return 0;
	}

	public static float SafeShare(int round)
	{
		return 0f;
	}

	public static List<Spot> Make(Hall[] halls, int style, int round, System.Random rng)
	{
		return null;
	}

	public static List<Spot> MakeHall(Hall hall, int style, int round, System.Random rng)
	{
		return null;
	}

	private static int KindOf(string name)
	{
		return 0;
	}

	private static int SafeLike(int kind)
	{
		return 0;
	}

	private static List<Spot> LayHall(Hall hall, string[] picks, int style, int round, System.Random rng)
	{
		return null;
	}

	public static Vector2[] Corners(float x, float z, float across, float along, float yaw)
	{
		return null;
	}

	private static float PointApart(Vector2 point, Vector2 middle, float across, float along, float yaw)
	{
		return 0f;
	}

	public static float Apart(Vector2[] p, Vector2[] q)
	{
		return 0f;
	}

	private static bool Separated(Vector2[] a, Vector2[] b)
	{
		return false;
	}

	private static float Nearest(Vector2[] points, Vector2[] edges)
	{
		return 0f;
	}

	public static int Pack([In] ref Spot s)
	{
		return 0;
	}

	public static Spot Unpack(int v)
	{
		return default;
	}

	internal static float <LayHall>g__R|17_0(float a, float b, ref <>c__DisplayClass17_0 P_2)
	{
		return 0f;
	}

	internal static bool <LayHall>g__Place|17_1(Vector2[] from, Vector2 at, float heading, ref <>c__DisplayClass17_0 P_3, ref GillaSplashLobby.<>c__DisplayClass17_1 P_4)
	{
		return false;
	}

	internal static Vector2 <LayHall>g__Middle|17_2(int i, ref GillaSplashLobby.<>c__DisplayClass17_1 P_1)
	{
		return default;
	}
}
public class GillaSplashLobby : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass17_1
	{
		public List<Vector2[]> shapes;

		public List<GillaSplashLayout.Spot> spots;
	}

	[Serializable]
	public class MapEntry
	{
		public string label;

		public Texture2D preview;

		public Texture2D cover;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<Renderer, GillaMapVote.Canvas> <>9__57_0;

		public static Func<Renderer, GillaMapVote.Canvas> <>9__57_1;

		public static Func<MapEntry, Color32[]> <>9__57_2;

		public static Func<KeyValuePair<PlayerRef, byte>, bool> <>9__64_0;

		public static Func<KeyValuePair<PlayerRef, byte>, int> <>9__64_1;

		public static Func<int, int> <>9__64_2;

		public static Func<KeyValuePair<PlayerRef, byte>, string> <>9__67_1;

		internal GillaMapVote.Canvas <OnEnable>b__57_0(Renderer r)
		{
			return null;
		}

		internal GillaMapVote.Canvas <OnEnable>b__57_1(Renderer r)
		{
			return null;
		}

		internal Color32[] <OnEnable>b__57_2(MapEntry m)
		{
			return null;
		}

		internal bool <GoToStart>b__64_0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}

		internal int <GoToStart>b__64_1(KeyValuePair<PlayerRef, byte> kv)
		{
			return 0;
		}

		internal int <GoToStart>b__64_2(int i)
		{
			return 0;
		}

		internal string <Winners>b__67_1(KeyValuePair<PlayerRef, byte> kv)
		{
			return null;
		}
	}

	public MapEntry[] maps;

	public PressKey[] panels;

	public Renderer[] panelScreens;

	public Renderer[] panelCovers;

	public Renderer board;

	public Renderer[] roomBoards;

	public Transform lobby;

	public Transform[] starts;

	public Bounds[] finishes;

	public GillaSplashGate[] gates;

	public NetworkObject gamePrefab;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip tickSound;

	public AudioClip goSound;

	public AudioClip throughSound;

	public AudioClip outSound;

	public AudioClip winSound;

	public Shader darkShader;

	public AudioClip lightsOutSound;

	private static GillaSplashLobby <Current>k__BackingField;

	private const int PW = default(int);

	private const int PH = default(int);

	private const int BW = default(int);

	private const int BH = default(int);

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Lit;

	private static readonly Color32 Mid;

	private static readonly Color32 Low;

	private static readonly Color32 Picked;

	private static readonly Color32[] HeadText;

	private static readonly Color32[] WhiteText;

	private static readonly Color32[] PickedText;

	private static readonly Color32[] DimText;

	private GillaMapVote.Canvas boardCanvas;

	private GillaMapVote.Canvas[] roomCanvas;

	private GillaMapVote.Canvas[] panelCanvas;

	private Color32[][] pictures;

	private ScreenFont title;

	private ScreenFont text;

	private int seenStarts;

	private int lastTick;

	private byte seenPhase;

	private bool inGame;

	private bool through;

	private bool wantStart;

	private bool wantBack;

	private GillaDarkness dark;

	private float nextCheck;

	private float nextDraw;

	private string drawn;

	public static GillaSplashLobby Current
	{
		get
		{
			return <Current>k__BackingField;
		}
		private set
		{
			<Current>k__BackingField = value;
		}
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void MakeGame(NetworkRunner runner)
	{
	}

	public void VoteFor(int map)
	{
	}

	private void OnPanel(PressKey key)
	{
	}

	private void Follow(GillaSplashGame game, NetworkBootstrap boot)
	{
	}

	private void GoToStart(GillaSplashGame game, PlayerRef me)
	{
	}

	private void Back()
	{
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private string Winners(GillaSplashGame game)
	{
		return null;
	}

	private void Draw(GillaSplashGame game)
	{
	}

	private void Board(GillaMapVote.Canvas b, string head, string what, Color32[] whatColours, string clock, Color32[] clockColours, string small, string foot)
	{
	}

	private static string Clock(int seconds)
	{
		return null;
	}
}
public class GillaSplashPool : MonoBehaviour
{
	private sealed class <>c__DisplayClass67_0
	{
		public GillaSplashGame game;

		internal bool <Winners>b__0(KeyValuePair<PlayerRef, byte> kv)
		{
			return false;
		}
	}

	public int index;

	public Rect area;

	public float depth;

	public Transform monsterStart;

	public float cell;

	public int cols;

	public int rows;

	private byte[] cells;

	public Renderer surface;

	public GillaSplashSpectate.Footprint[] standing;

	public Color murk;

	public static readonly List<GillaSplashPool> All;

	public const float BodyRoom = default(float);

	private readonly List<GillaSplashSpectate.Footprint> feet;

	private static readonly int[] StepC;

	private static readonly int[] StepR;

	public const float FoamCell = default(float);

	public const float FoamRange = default(float);

	private static readonly int FoamTexId;

	private static readonly int FoamRectId;

	private Texture2D foamMap;

	private byte[] foamBytes;

	public float Surface => 0f;

	private byte[] Cells => null;

	public Texture2D FoamMap => null;

	public Vector4 FoamRect => default;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public Vector2 Local(Vector3 world)
	{
		return default;
	}

	public Vector3 World(Vector2 local)
	{
		return default;
	}

	public bool Over(Vector3 world)
	{
		return false;
	}

	public bool In(Vector3 world, float margin = default(float))
	{
		return false;
	}

	public static GillaSplashPool At(Vector3 world)
	{
		return null;
	}

	public static GillaSplashPool Near(Vector3 world, float round)
	{
		return null;
	}

	public void Lay(List<GillaSplashSpectate.Footprint> platforms)
	{
	}

	private bool Free(int c, int r)
	{
		return false;
	}

	private (int, int) CellOf(Vector2 local)
	{
		return default;
	}

	private Vector2 CellMiddle(int c, int r)
	{
		return default;
	}

	private bool NearestFree(Vector2 local, out (int, int) at)
	{
		at = default;
		return false;
	}

	public Vector3 FreeNear(Vector3 world)
	{
		return default;
	}

	public Vector3 RandomSpot(Vector3 from, float awayFrom)
	{
		return default;
	}

	private bool Clear(Vector2 a, Vector2 b)
	{
		return false;
	}

	public List<Vector3> Path(Vector3 from, Vector3 to)
	{
		return null;
	}

	public static void Ripple(Vector3 at, float strength)
	{
	}

	public void DrawFoam()
	{
	}

	private void Stamp([In] ref GillaSplashSpectate.Footprint f, int w, int h, float scale)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaSplashSpectate : MonoBehaviour
{
	[Serializable]
	public struct Footprint
	{
		public Vector2 at;

		public Vector2 half;

		public float yaw;

		public int which;
	}

	public Renderer[] screens;

	public Renderer[] labels;

	public Transform place;

	public TextAsset titleFont;

	public TextAsset textFont;

	public int width;

	public int height;

	public float fps;

	public float range;

	public float fov;

	public float hold;

	private const int LW = default(int);

	private const int LH = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Lit;

	private static readonly Color32[] HeadText;

	private static readonly Color32[] DimText;

	private Camera cam;

	private RenderTexture rt;

	private Texture2D standby;

	private GillaMapVote.Canvas[] strips;

	private ScreenFont title;

	private ScreenFont text;

	private MaterialPropertyBlock block;

	private NetworkApe watching;

	private float next;

	private float heldUntil;

	private string shown;

	private void OnEnable()
	{
	}

	private void OnDestroy()
	{
	}

	private static void Gone(UnityEngine.Object o)
	{
	}

	private void Update()
	{
	}

	private NetworkApe Pick(GillaSplashGame game)
	{
		return null;
	}

	private bool Watched(Transform eye)
	{
		return false;
	}

	private void Render(Transform head)
	{
	}

	private void Show(NetworkApe who)
	{
	}

	private void Set(Renderer screen, Texture tex)
	{
	}

	private Texture2D NoSignal()
	{
		return null;
	}

	internal static bool <Pick>g__Racing|34_0(NetworkApe a, ref GillaSplatter.<>c__DisplayClass34_0 P_1)
	{
		return false;
	}
}
public class GillaSplatter : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass34_0
	{
		public GillaSplashGame game;
	}

	private const int MostSplats = default(int);

	private const float Stays = default(float);

	private const float Thins = default(float);

	internal const int Solid = default(int);

	public const int Tiles = default(int);

	private static GillaSplatter here;

	private static GillaGoreAssets gore;

	private Mesh mesh;

	private Vector3[] verts;

	private Vector3[] normals;

	private Vector2[] uvs;

	private Color32[] colours;

	private readonly float[] born;

	private readonly byte[] lit;

	private readonly Collider[] onCol;

	private readonly bool[] rides;

	private readonly Vector3[] onLocal;

	private readonly Vector3[] onFaces;

	private readonly Vector3[] onAt;

	private readonly Quaternion[] onTurn;

	private int next;

	private int showing;

	private float nextFade;

	private readonly Vector3[] dirs;

	private readonly Color[] heard;

	public static bool OnBodies;

	private const float RaysLately = default(float);

	private const float RaysFor = default(float);

	private static float rayed;

	private static float rayedAt;

	private static GillaGoreAssets Gore => null;

	public static void Around(Vector3 at, float strength, Dismemberment not = null)
	{
	}

	public static void Stain(int playerId, Vector3 worldPoint, float radius, GillaStains.Stuff stuff)
	{
	}

	public static void Stain(Dismemberment copy, Vector3 worldPoint, float radius, GillaStains.Stuff stuff)
	{
	}

	public static void Stump(Dismemberment copy, Vector3 at, float radius)
	{
	}

	public static Vector4 Thrown(Transform body, Vector3 from, float strength)
	{
		return default;
	}

	public static Vector4 Landed(Transform body, Vector3 at, float radius)
	{
		return default;
	}

	public static void ThrowAgain(Dismemberment copy, Vector4 v)
	{
	}

	public static void CarryOver(Renderer from, Renderer to)
	{
	}

	internal static void Here()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private bool Follow(bool all)
	{
		return false;
	}

	private void Drop(int i)
	{
	}

	private static bool Moves(Collider col)
	{
		return false;
	}

	private void Push()
	{
	}

	private static void FreshRays()
	{
	}

	private static int RaysNow(int want)
	{
		return 0;
	}

	private void Ground(Vector3 at, float strength)
	{
	}

	private void Splat(Vector3 at, Vector3 normal, float size, Vector3 came, Collider on)
	{
	}

	private static void Bodies(Vector3 at, float strength, Dismemberment not)
	{
	}

	private static bool Body(Dismemberment copy, Vector3 at, float reach, float strength, Dismemberment not)
	{
		return false;
	}
}
public static class GillaStains
{
	public enum Stuff
	{
		// error: enumerator has no value
		Blood,
		// error: enumerator has no value
		Yolk
	}

	public class Sheet
	{
		public Texture2D map;

		public readonly byte[] pixels;

		public int users;

		public int working;

		public bool changed;

		public bool egg;

		public float nextFade;

		public float fadeOver;
	}

	public class Shape
	{
		public Vector3[] at;

		public Vector3[] faces;

		public Vector2[] uv;

		public BoneWeight[] weights;

		public Matrix4x4[] binds;

		public int[] tris;

		public int[] fur;
	}

	public class Piece
	{
		public Mesh mesh;

		public string name;

		public Shape shape;

		public Matrix4x4[] bones;

		public Vector3[] at;

		public Vector3[] faces;
	}

	public class Job
	{
		public Sheet sheet;

		public List<Piece> pieces;

		public Vector3 point;

		public Vector3 to;

		public float radius;

		public float reach;

		public float strength;

		public float big;

		public bool line;

		public Stuff stuff;

		public int seed;
	}

	private struct Blot
	{
		public Vector3 a;

		public Vector3 b;

		public Vector3 faces;

		public float abX;

		public float abY;

		public float abZ;

		public float ab2;

		public float ra;

		public float rb;

		public int channel;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Piece> <>9__39_0;

		internal bool <Pump>b__39_0(Piece p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass39_0
	{
		public Job j;

		internal void <Pump>b__1(Task _)
		{
		}
	}

	public const int Size = default(int);

	private const float EggLasts = default(float);

	private const float FadeEvery = default(float);

	private const int MostSpare = default(int);

	private static readonly List<Sheet> sheets;

	private static readonly Stack<Sheet> spare;

	private static readonly Dictionary<Texture, Sheet> ofMap;

	private static readonly Queue<Job> waiting;

	private static readonly Dictionary<string, Shape> shapes;

	private static readonly Dictionary<Mesh, string> shapeNames;

	private static Task queue;

	private static bool noiseLaid;

	private static readonly int NoiseId;

	private static readonly ProfilerMarker SendMark;

	private static readonly ProfilerMarker ReadMark;

	private static readonly ProfilerMarker PaintMark;

	private static Blot[] blots;

	private static Vector4[] blotBalls;

	private static int blotCount;

	private static readonly List<int> nearBlots;

	private const int Across = default(int);

	private static readonly List<int>[] squares;

	private static readonly List<int> usedSquares;

	private static Vector3[][] posedAt;

	private static Vector3[][] posedFaces;

	private static float[] upTo;

	private static int[] upToPiece;

	private static int[] upToTri;

	private static Matrix4x4[] skinning;

	private static void Fresh()
	{
	}

	public static void LayNoise()
	{
	}

	public static Sheet NewSheet()
	{
		return null;
	}

	public static Sheet OfMap(Texture map)
	{
		return null;
	}

	public static void Add(Job j)
	{
	}

	public static void Pump()
	{
	}

	public static void Send(Sheet s)
	{
	}

	public static void Finish()
	{
	}

	private static bool Read(Job j, ref bool readOne)
	{
		return false;
	}

	private static void Work(Job j)
	{
	}

	private static void Fade(Sheet s)
	{
	}

	public static void Paint(Job j)
	{
	}

	public static void Pose(Piece p, int index)
	{
	}

	private static void Add(Vector3 a, Vector3 b, float ra, float rb, Vector3 faces, int channel)
	{
	}

	private static float Rand(System.Random rng, float lo, float hi)
	{
		return 0f;
	}

	private static void Snap(Piece p, ref Vector3 at, out Vector3 faces)
	{
		faces = default;
	}

	private static Vector3 Sideways(Vector3 faces, System.Random rng)
	{
		return default;
	}

	private static void Lobed(Piece p, Vector3 at, Vector3 faces, float r, int channel, System.Random rng)
	{
	}

	private static void Thrown(Piece p, Vector3 at, Vector3 faces, float r, int many, int channel, float big, System.Random rng)
	{
	}

	private static void Runs(Piece p, Vector3 from, Vector3 faces, float r, float each, int steps, int channel, System.Random rng)
	{
	}

	private static void Scratched(Job j, System.Random rng)
	{
	}

	private static void Landed(Job j, System.Random rng)
	{
	}

	private static void Thrown(Job j, System.Random rng)
	{
	}

	private static void Landing(Job j, System.Random rng, int many, float all, out Piece p, out Vector3 at, out Vector3 faces)
	{
		p = null;
		at = default;
		faces = default;
	}

	private static void Draw(Job j)
	{
	}

	private static int Square(float at, float from, float square)
	{
		return 0;
	}

	private static void Rasterise(Job j, byte[] px, Vector2 u0, Vector2 u1, Vector2 u2, Vector3 a, Vector3 b, Vector3 c, Vector3 na, Vector3 nb, Vector3 nc)
	{
	}
}
public class GillaBloodied : MonoBehaviour
{
	private sealed class <>c__DisplayClass39_1
	{
		public GillaStains.Sheet fading;

		internal void <Pump>b__2(Task _)
		{
		}
	}

	private sealed class <>c__DisplayClass25_0
	{
		public ApePart part;

		internal bool <OnTorn>b__0(Dismemberment.Part p)
		{
			return false;
		}
	}

	private static readonly int MapId;

	private const int Fur = default(int);

	private static MaterialPropertyBlock block;

	private Dismemberment body;

	private DismemberGroup group;

	private SkinnedMeshRenderer[] skins;

	private Transform[][] bonesOf;

	private GillaStains.Sheet sheet;

	private float nextShow;

	private CosmeticWearer wearer;

	private readonly Dictionary<string, GillaStains.Sheet> wornSheets;

	private static readonly List<(string, Renderer, Mesh)> wornNow;

	private static Material overlay;

	private static bool overlayLooked;

	public GillaStains.Sheet Sheet => null;

	public bool Showing => false;

	private bool HasWorn => false;

	public static GillaBloodied On(Dismemberment copy)
	{
		return null;
	}

	public static GillaBloodied OnBody(GameObject body)
	{
		return null;
	}

	public void Scratch(Vector3 at, Vector3 to, float width)
	{
	}

	private void Find()
	{
	}

	private void OnDestroy()
	{
	}

	public void Clear()
	{
	}

	private void LetGo(bool drawn)
	{
	}

	private void OnTorn(ApePart part, GameObject piece)
	{
	}

	public static void CarryOver(Renderer from, Renderer to)
	{
	}

	private void Share()
	{
	}

	private void Show(GillaStains.Sheet s)
	{
	}

	private void Update()
	{
	}

	private void OnWorn(GillaStains.Job j)
	{
	}

	private void ShowWorn()
	{
	}

	private void NoneWorn()
	{
	}

	private static bool Overlay()
	{
		return false;
	}

	private GillaBloodied Painter()
	{
		return null;
	}

	private List<GillaStains.Piece> Pieces()
	{
		return null;
	}

	private static bool SameBones(Transform[] x, Transform[] y)
	{
		return false;
	}

	public void Splash(Vector3 from, float reach, float strength)
	{
	}

	public void Hit(Vector3 at, float radius, GillaStains.Stuff stuff)
	{
	}

	private void Send(GillaStains.Job j)
	{
	}
}
public class GillaStainKept : MonoBehaviour
{
	[NonSerialized]
	public GillaStains.Sheet sheet;

	private void OnDestroy()
	{
	}
}
public class GillaStash : MonoBehaviour
{
	private sealed class <>c__DisplayClass33_0
	{
		public string key;

		internal bool <ShowWorn>b__0((string, Renderer, Mesh) w)
		{
			return false;
		}
	}

	private class Coming
	{
		public GillaItem item;

		public Vector3 from;

		public Vector3 to;

		public float t;

		public float seconds;
	}

	private class Going
	{
		public GillaItem item;

		public float t;

		public Vector3 from;

		public Vector3 size;

		public Vector3 spin;

		public Quaternion turn;
	}

	private class Tile
	{
		public GameObject root;

		public GameObject model;

		public string label;

		public float pop;

		public float k;

		public float kV;

		public Vector2 lean;

		public Vector2 leanV;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<(string, int), string> <>9__138_0;

		public static Func<Tile, string> <>9__142_0;

		internal string <Kinds>b__138_0((string, int) i)
		{
			return null;
		}

		internal string <MakeTiles>b__142_0(Tile t)
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass129_0
	{
		public string label;

		internal bool <Eject>b__0(Tile x)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass130_0
	{
		public GillaItem item;

		internal bool <TrayFull>b__0(Coming c)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass134_0
	{
		public bool any;

		public Bounds b;
	}

	public Renderer screen;

	public Transform hopper;

	public Transform chute;

	public Transform tray;

	public Renderer body;

	public int lampSlot;

	public Transform[] fingertips;

	public TextAsset titleFont;

	public TextAsset textFont;

	public float wakeRange;

	public float ejectEvery;

	public AudioClip[] putInSounds;

	public AudioClip storedSound;

	public AudioClip ejectSound;

	public AudioClip denySound;

	public AudioClip clickSound;

	public AudioClip hoverSound;

	public AudioClip fillSound;

	public AudioClip bootSound;

	public AudioClip offSound;

	private const int W = default(int);

	private const int H = default(int);

	private const int GridX = default(int);

	private const int GridY = default(int);

	private const int TileW = default(int);

	private const int TileH = default(int);

	private const int TileGap = default(int);

	private const int Cols = default(int);

	private const int Rows = default(int);

	private const int PerPage = default(int);

	private static readonly RectInt InfoRect;

	private static readonly RectInt PageRect;

	private static readonly RectInt ButtonRect;

	private static readonly RectInt PrevRect;

	private static readonly RectInt NextRect;

	private static readonly int BaseMap;

	private static readonly int BaseColor;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Line;

	private static readonly Color32 Dim;

	private static readonly Color32 Dark;

	private static readonly Color32 Bright;

	private static readonly Color32 Warn;

	private static readonly Color32[] Plain;

	private static readonly Color32[] Picked;

	private static readonly Color32[] DimText;

	private static readonly Color32[] Warning;

	private static readonly Color32[] DarkText;

	private static readonly Color32[] BoltText;

	private static readonly Color32 CountTag;

	private static readonly Color32 CountTagPicked;

	private const float GoingDown = default(float);

	private const float PopSeconds = default(float);

	private const float PopStagger = default(float);

	private const float ModelSize = default(float);

	private const float ModelOut = default(float);

	private const float ModelDown = default(float);

	private const float ModelTilt = default(float);

	private const float BayBelow = default(float);

	private const float BayAbove = default(float);

	private const float BayWide = default(float);

	private const float ClearAhead = default(float);

	private const float PushSpeed = default(float);

	private const float PopOut = default(float);

	private const float PopUp = default(float);

	private const float CrowdOut = default(float);

	private const float CrowdAcross = default(float);

	private const int TrayMost = default(int);

	public static readonly List<GillaStash> All;

	private readonly List<Going> going;

	private readonly List<Coming> coming;

	private readonly HashSet<GillaItem> refused;

	private readonly List<Tile> tiles;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private MaterialPropertyBlock lampBlock;

	private ScreenFont title;

	private ScreenFont text;

	private Transform tileRoot;

	private string selected;

	private int page;

	private int shownPage;

	private int shownCount;

	private float awake;

	private float holdFill;

	private float nextEject;

	private float pressFlash;

	private float bannerUntil;

	private float work;

	private float flash;

	private const float ClunkEvery = default(float);

	private const float DenyEvery = default(float);

	private float clunkedAt;

	private float deniedAt;

	private bool wanted;

	private bool mouseDown;

	private bool dirty;

	private string banner;

	private string hovered;

	private string pressedThing;

	private bool bannerBad;

	private Vector3 overAt;

	private readonly bool[] down;

	private readonly string[] downOn;

	private Color lampColour;

	private static readonly Dictionary<string, GameObject> prefabs;

	private static float prefabsAt;

	private const float ShaftFloor = default(float);

	private const float OverOpening = default(float);

	public static bool OfflineForTest;

	private int Pages => 0;

	private Vector2 Size => default;

	public string Selected => null;

	public string Banner => null;

	public bool IsOn => false;

	public int Page => 0;

	public int TileCount => 0;

	public Vector3 ButtonAt => default;

	public int GoingIn => 0;

	public int ComingOut => 0;

	public Vector3 OutOfItsFront => default;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	public static GameObject PrefabOf(string label)
	{
		return null;
	}

	private static void Learn()
	{
	}

	public static bool Takes(GillaItem item)
	{
		return false;
	}

	private static List<string> Contents(GillaItem item)
	{
		return null;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnChanged()
	{
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void Wake(float dt)
	{
	}

	private void Take()
	{
	}

	private bool InHopper(GillaItem item)
	{
		return false;
	}

	private bool InSpace(Vector3 p)
	{
		return false;
	}

	private void GoDown(float dt)
	{
	}

	public bool Eject()
	{
		return false;
	}

	private bool TrayFull()
	{
		return false;
	}

	private Vector3 Ahead()
	{
		return default;
	}

	private bool Spawn(string label, out string why)
	{
		why = null;
		return false;
	}

	private void Push(GillaItem item)
	{
	}

	private static Bounds WholeOf(GillaItem item)
	{
		return default;
	}

	private static float Reach(Bounds b, Vector3 dir)
	{
		return 0f;
	}

	private void PushOut(float dt)
	{
	}

	private void LetGo(Coming c, bool pop)
	{
	}

	private static List<string> Kinds()
	{
		return null;
	}

	private void Fix()
	{
	}

	private void MakeTiles()
	{
	}

	private Tile MakeTile(int i, string label)
	{
		return null;
	}

	private static GameObject Looks(GameObject prefab)
	{
		return null;
	}

	private void ShowTiles(float dt)
	{
	}

	private Vector3 ModelAt(int i)
	{
		return default;
	}

	private void Touch(float dt)
	{
	}

	private string Hit(Vector2Int at)
	{
		return null;
	}

	private void Press(string thing, int finger)
	{
	}

	public void Pick(int i)
	{
	}

	public void Turn(int by)
	{
	}

	private void Hold(float dt, int finger)
	{
	}

	private void Say(string s, bool bad)
	{
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private void Lamps(float dt)
	{
	}

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt)
	{
	}

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt)
	{
	}

	private static float Elastic(float k)
	{
		return 0f;
	}

	private void Draw()
	{
	}

	private void DrawUi()
	{
	}

	private static (string, string, int) About(string label)
	{
		return default;
	}

	private void DrawTile(int i)
	{
	}

	private void TileOutline(RectInt r, float k, bool sel, bool hover)
	{
	}

	private string[] Wrap(string s, int width)
	{
		return null;
	}

	private string Fit(string s, int width, int scale)
	{
		return null;
	}

	private void BoltIcon(int x, int y, int scale)
	{
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void FillRect(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}

	private static RectInt TileRect(int i)
	{
		return default;
	}

	private static bool Inside(RectInt r, Vector2Int p)
	{
		return false;
	}

	private Vector2Int ToPixel(Vector3 local)
	{
		return default;
	}

	private Vector3 ToLocal(Vector2 p)
	{
		return default;
	}

	public Vector3 TileAt(int i)
	{
		return default;
	}

	public GameObject ModelOf(int i)
	{
		return null;
	}

	public void PickLabel(string label)
	{
	}

	internal static void <Learn>g__Add|114_0(GameObject p)
	{
	}

	private bool <Take>b__123_0(GillaItem i)
	{
		return false;
	}

	internal static void <WholeOf>g__Add|134_0(Bounds x, ref <>c__DisplayClass134_0 P_1)
	{
	}

	internal static void <Looks>g__Copy|144_0(Transform from, Mesh mesh, Material[] mats, ref GillaStashSave.<>c__DisplayClass144_0 P_3)
	{
	}
}
public static class GillaStashSave
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass144_0
	{
		public GameObject root;

		public Transform top;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<GetUserDataResult> <>9__33_0;

		public static Action<PlayFabError> <>9__33_1;

		public static Action<PlayFabError> <>9__34_1;

		internal void <Read>b__33_0(GetUserDataResult result)
		{
		}

		internal void <Read>b__33_1(PlayFabError error)
		{
		}

		internal void <Save>b__34_1(PlayFabError error)
		{
		}
	}

	private sealed class <>c__DisplayClass26_0
	{
		public string label;

		internal bool <Add>b__0((string, int) i)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass27_0
	{
		public string label;

		internal bool <Take>b__0((string, int) i)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass33_0
	{
		public string label;

		internal bool <Read>b__2((string, int) i)
		{
			return false;
		}
	}

	public const int Holds = default(int);

	private const string Key = null;

	private const string UnsavedKey = null;

	private const string BaseKey = null;

	private const string DataKey = null;

	private const float SaveAfter = default(float);

	private const float SaveRetry = default(float);

	private const int MostKinds = default(int);

	private static List<(string, int)> items;

	private static int rev;

	private static int baseRev;

	private static bool reading;

	private static bool read;

	private static bool testing;

	private static float nextTry;

	private static float changedAt;

	private static Action m_Changed;

	public static IReadOnlyList<(string, int)> Items => null;

	public static int Count => 0;

	public static event Action Changed
	{
		add
		{
		}
		remove
		{
		}
	}

	private static void Fresh()
	{
	}

	public static int CountOf(string label)
	{
		return 0;
	}

	public static bool Fits(int more)
	{
		return false;
	}

	public static bool Add(string label)
	{
		return false;
	}

	public static bool Take(string label)
	{
		return false;
	}

	public static void Tick()
	{
	}

	private static void Load()
	{
	}

	private static void Changed_(bool unsaved)
	{
	}

	private static string Write(List<(string, int)> list, int number)
	{
		return null;
	}

	private static List<(string, int)> Parse(string s, out int number)
	{
		number = default;
		return null;
	}

	private static void Read()
	{
	}

	private static void Save()
	{
	}
}
public static class GillaSticks
{
	private static readonly List<UnityEngine.XR.InputDevice> devices;

	public const float TouchGrace = default(float);

	public const float PushedAt = default(float);

	public const float MiddleUnder = default(float);

	public const float PushTime = default(float);

	private static readonly bool[] doubted;

	private static readonly float[] middleAt;

	public static Func<int, (Vector2, bool, bool, float)> TestRaw;

	private static readonly bool[] touchWorks;

	private static readonly float[] touchedAt;

	private static readonly float[] toldAt;

	private const float RestMost = default(float);

	private const float RestMostGripped = default(float);

	private const float RestSettle = default(float);

	private static readonly Vector2[] rest;

	private static readonly float[] restAt;

	private const float GripOn = default(float);

	private const float GripOff = default(float);

	private static readonly bool[] gripped;

	public const float HoldOn = default(float);

	public const float HoldOff = default(float);

	public const float PushFar = default(float);

	public const float PushLeast = default(float);

	public const float PushQuick = default(float);

	public const float NearBase = default(float);

	public const float BackNear = default(float);

	private const float Creep = default(float);

	private const float NoThumb = default(float);

	private const float AfterHold = default(float);

	public const float PushSmall = default(float);

	public const float SmallNear = default(float);

	public const float SmallQuick = default(float);

	public const float GripSettle = default(float);

	public const float Resqueeze = default(float);

	private static readonly bool[] holding;

	private static readonly bool[] pushing;

	private static readonly Vector2[] holdBase;

	private static readonly float[] nearAt;

	private static readonly float[] squeezedAt;

	private static readonly float[] letGoAt;

	private static readonly float[] settledFrom;

	private static readonly float[] smallNearAt;

	private static readonly float[] gripLow;

	private static readonly float[] pushEnd;

	private static void Forget()
	{
	}

	public static void ForgetTouch()
	{
	}

	public static Vector2 Read(XRNode hand, float deadzone = default(float), bool trustPushes = default(bool))
	{
		return default;
	}

	private static Vector2 Kept(bool left, Vector2 best, bool feels, bool touched, float grip, float deadzone, bool trustPushes)
	{
		return default;
	}

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now, float deadzone, bool trustPushes = default(bool))
	{
		return default;
	}

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, float grip, float now, float deadzone, bool trustPushes = default(bool))
	{
		return default;
	}

	private static bool Hold(int hand, Vector2 stick, bool feels, bool touched, float grip, float now)
	{
		return false;
	}

	private static Vector2 Squeezed(int hand, Vector2 stick, Vector2 gated, float now)
	{
		return default;
	}

	public static (Vector2, bool, bool) HoldOf(int hand)
	{
		return default;
	}

	public static Vector2 Taken(int hand, Vector2 stick, bool feels, bool touched, float now, float deadzone)
	{
		return default;
	}

	private static Vector2 Off(Vector2 stick, Vector2 at)
	{
		return default;
	}

	public static Vector2 Dead(Vector2 stick, float deadzone)
	{
		return default;
	}

	private static void Rest(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now)
	{
	}

	public static Vector2 RestOf(int hand, bool gripped = default(bool))
	{
		return default;
	}

	public static bool Believed(int hand)
	{
		return false;
	}

	private static void Doubt(int hand, Vector2 stick, bool feels, bool touched, bool gripped, float now)
	{
	}

	public static Vector2 Gate(int hand, Vector2 stick, bool feels, bool touched, float now, bool gripped = default(bool), bool trustPushes = default(bool))
	{
		return default;
	}
}
public class GillaStrands : MonoBehaviour
{
	private sealed class <>c__DisplayClass34_0
	{
		public int sending;

		public string text;

		internal void <Save>b__0(UpdateUserDataResult _)
		{
		}
	}

	private enum Kind
	{
		// error: enumerator has no value
		Thread,
		// error: enumerator has no value
		Rope,
		// error: enumerator has no value
		Sheet
	}

	private struct Vertex
	{
		public Vector3 at;

		public Vector3 normal;

		public Color32 colour;

		public Vector2 uv;
	}

	private struct End
	{
		public int b0;

		public int b1;

		public int b2;

		public float w0;

		public float w1;

		public float w2;

		public Vector3 p0;

		public Vector3 p1;

		public Vector3 p2;
	}

	private class Strand
	{
		public End onA;

		public End onB;

		public readonly Vector3[] at;

		public readonly Vector3[] was;

		public Kind kind;

		public float wide;

		public float deep;

		public float goesAt;

		public float goesAfter;

		public float hangsFor;

		public float gone;

		public float slack;

		public float heavy;

		public float stub;

		public Vector3 drift;

		public Vector3 flatWay;

		public bool snapped;

		public bool hidden;

		public int cut;

		public int sides;

		public int firstVertex;

		public float beadAt;

		public float bead;

		public float beadBig;

		public float beadGrows;

		public float waves;

		public float phase;

		public float tone;
	}

	private struct Spot
	{
		public Vector3 at;

		public Vector3 into;

		public Transform on;

		public float room;

		public int vertex;
	}

	private const int Points = default(int);

	private const int Rings = default(int);

	private const int MostAtOnce = default(int);

	private const int MostDrops = default(int);

	private const float MostHeld = default(float);

	private const float Sink = default(float);

	public static bool On;

	private static readonly Color32 Dark;

	private static readonly Color32 Bright;

	private static readonly List<GillaStrands> live;

	private static GillaGoreAssets gore;

	private static readonly Dictionary<int, Vector2[]> rounds;

	private static readonly Dictionary<Mesh, BoneWeight[]> weightsOf;

	private static readonly List<Vector3> readAt;

	private static readonly List<Vector3> readFaces;

	private static readonly List<Vector2> readDown;

	private static readonly List<int> readTris;

	private static readonly Vector3[] ringAt;

	private static Vector3[] readWorld;

	private Transform a;

	private Transform b;

	private readonly List<Vector3> rimA;

	private Rigidbody pulled;

	private Strand[] strands;

	private Mesh mesh;

	private Vertex[] verts;

	private readonly List<Transform> anchors;

	private Matrix4x4[] anchorNow;

	private float age;

	private float held;

	private float size;

	private int left;

	private int dropFirst;

	private readonly Vector3[] dropAt;

	private readonly Vector3[] dropGoing;

	private readonly float[] dropSize;

	private readonly float[] dropLife;

	private readonly float[] dropFloor;

	private readonly bool[] dropShown;

	private int dropsOut;

	private static readonly Vector3[] DropRound;

	private static readonly int[] DropTris;

	public int Many => 0;

	public void EndsOf(int i, out Vector3 onA, out Vector3 onB, out int kind, out bool whole)
	{
		onA = default;
		onB = default;
		kind = default;
		whole = default;
	}

	public static GillaStrands Between(Transform a, Transform b, Vector3 at, Vector3 outWay, Vector3 along, float across, float longWay, int many, float size)
	{
		return null;
	}

	private void Begin(Transform sideA, Transform sideB, Vector3 where, Vector3 outWay, Vector3 along, float across, float longWay, int many, float scale)
	{
	}

	private void Shape(Strand st, Vector3 p, Vector3 q, Vector3 flat)
	{
	}

	private int Anchor(Transform t)
	{
		return 0;
	}

	private End Rigid(Transform t, Vector3 world)
	{
		return default;
	}

	private static void InsideOf(Transform half, List<Spot> found, List<Vector3> rim)
	{
	}

	private static bool CapOf(Transform piece, Vector3 cut, float near, List<Spot> found, int many, out Vector3 middle, out float round, out Vector3 into)
	{
		middle = default;
		round = default;
		into = default;
		return false;
	}

	private static void TorsoCap(SkinnedMeshRenderer torso, Transform[] bones, BoneWeight[] weights, Vector3 near, float reach, Vector3 into, int many, List<Spot> found)
	{
	}

	private static Vector3 MiddleOf(List<int> tris, out float round)
	{
		round = default;
		return default;
	}

	private static void Places(List<int> tris, Vector3 into, Transform on, int many, List<Spot> found)
	{
	}

	private static float ToSegment(Vector3 p, Vector3 from, Vector3 to)
	{
		return 0f;
	}

	private Spot Pick(List<Spot> on, Kind kind, List<Vector3> rim)
	{
		return default;
	}

	private Spot Nearest(List<Spot> on, Vector3 to, Kind kind)
	{
		return default;
	}

	private float Want(Kind kind)
	{
		return 0f;
	}

	private static BoneWeight[] WeightsOf(Mesh m)
	{
		return null;
	}

	private static SkinnedMeshRenderer TorsoOf(Transform side)
	{
		return null;
	}

	private static Transform Steady(Transform side)
	{
		return null;
	}

	private End OnSkin(Transform[] bones, BoneWeight by, Vector3 at, Transform steady)
	{
		return default;
	}

	private void Build()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
	}

	private void Fetch()
	{
	}

	private Vector3 Where([In] ref End e)
	{
		return default;
	}

	public void Step(float dt)
	{
	}

	private void HoldBack(Vector3 toA, float share, float dt)
	{
	}

	private void Snap(Strand st, float dt)
	{
	}

	private void Drip(Vector3 at, Vector3 going, float big)
	{
	}

	private void Falling(float dt)
	{
	}

	private void Hang(Strand st, Vector3 A, Vector3 B, float far, float dt)
	{
	}

	private static void Rounded(Strand st)
	{
	}

	private static Vector2[] Round(int sides)
	{
		return null;
	}

	private void Draw()
	{
	}

	internal static long <Places>g__Key|59_0(int v0, int v1)
	{
		return 0L;
	}
}
public static class GillaTeleport
{
	private const int Floors = default(int);

	public static bool To(Vector3 feet, Vector3 facing)
	{
		return false;
	}

	public static Vector3 FloorUnder(Vector3 p, float down = default(float))
	{
		return default;
	}
}
public class GillaTerms : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<GillaStrands> <>9__50_0;

		internal bool <Between>b__50_0(GillaStrands s)
		{
			return false;
		}
	}

	private struct Row
	{
		public int y;

		public int x;

		public string text;

		public bool heading;
	}

	private class Hand
	{
		public bool right;

		public LineRenderer line;

		public bool tracked;

		public bool aimed;

		public bool down;

		public Vector2 at;

		public bool dragging;

		public float grabY;

		public float grabScroll;

		public float grabAt;

		public float moved;

		public float lastY;

		public float velocity;
	}

	public const int Version = default(int);

	public const string Key = null;

	public Renderer board;

	public TextAsset terms;

	public TextAsset titleFont;

	public TextAsset textFont;

	public Transform rig;

	public Material pointerMaterial;

	public static Vector2? TestStick;

	public static bool? TestButton;

	public static readonly Pose?[] TestAim;

	public static readonly bool[] TestPress;

	public const int W = default(int);

	public const int H = default(int);

	public const float PixelSize = default(float);

	private const int Left = default(int);

	private const int Right = default(int);

	private const int BodyTop = default(int);

	private const int BodyBottom = default(int);

	private const int BarX = default(int);

	private const int BarW = default(int);

	private const int Pitch = default(int);

	private const int Gap = default(int);

	private const int HeadGap = default(int);

	private const float InTime = default(float);

	private const float OutTime = default(float);

	private const float Settle = default(float);

	private const float Speed = default(float);

	private const float Fastest = default(float);

	private const float RampTime = default(float);

	private const float RayLength = default(float);

	private const float RayWidth = default(float);

	private const float TapSlop = default(float);

	private const float TapTime = default(float);

	private const float Friction = default(float);

	private const float FlingLeast = default(float);

	private const float StickDeadzone = default(float);

	private const string ReadOn = null;

	private const string PressAny = null;

	private const string AcceptedLine = null;

	private static readonly Color32[] Silver;

	private static readonly Color32[] Words;

	private static readonly Color32[] Orange;

	private static readonly Color32[] Help;

	private static readonly Color32[] Lime;

	private static readonly Color32[] Dim;

	private static readonly Color32 Shadow;

	private static readonly Color32 Frame;

	private static readonly Color32 Track;

	private static readonly Color32 Thumb;

	private static readonly Color32 Black;

	private static readonly Color32 ArrowFill;

	private static readonly Color32 ArrowHeld;

	private static readonly Color32 ArrowEdge;

	private static readonly Color RayColour;

	private static readonly string[] Arrow;

	private static readonly int CellsId;

	private static readonly int LodId;

	private static readonly int LevelsId;

	private static readonly int GainId;

	private static readonly int RevealId;

	private static readonly int GlitchId;

	private static readonly int BandId;

	private static readonly int TintId;

	private static readonly int MainTexId;

	private static readonly int BaseColorId;

	private readonly List<Row> rows;

	private readonly Hand[] hands;

	private float shownAt;

	private float acceptedAt;

	private float endAt;

	private float scroll;

	private float heldFor;

	private int heldWay;

	private float fling;

	private bool tapped;

	private int maxScroll;

	private int bodyH;

	private bool atEnd;

	private bool held;

	private string prompt;

	private string drawn;

	private Texture2D tex;

	private Color32[] px;

	private Color32[] basePx;

	private Color32[] bodyPx;

	private ScreenFont title;

	private ScreenFont text;

	private Material mat;

	private Material madePointer;

	private static readonly List<UnityEngine.XR.InputDevice> devices;

	private static readonly InputFeatureUsage<bool>[] Usages;

	private static readonly string[] Named;

	private static readonly string[] PointerNamed;

	public static bool Accepted => false;

	public bool Showing => false;

	public bool AtEnd => false;

	public bool AcceptedHere => false;

	public bool Done => false;

	public float Scroll => 0f;

	public int MaxScroll => 0;

	public int Lines => 0;

	public string Prompt => null;

	public Texture2D Picture => null;

	public bool Dragging => false;

	public bool Flicking => false;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private static Color32 G(byte v)
	{
		return default;
	}

	public bool Aimed(int hand)
	{
		return false;
	}

	public Vector2 AimedAt(int hand)
	{
		return default;
	}

	public LineRenderer Ray(int hand)
	{
		return null;
	}

	public void Show(float after = default(float))
	{
	}

	private void Update()
	{
	}

	private void Steer(float now)
	{
	}

	private bool Points(int i)
	{
		return false;
	}

	private void Point(float now, float dt)
	{
	}

	private void Rays(bool on)
	{
	}

	private Transform Space()
	{
		return null;
	}

	private static bool Aim(bool right, Transform space, out Vector3 from, out Vector3 dir)
	{
		from = default;
		dir = default;
		return false;
	}

	private static bool PointerPose(bool right, out Vector3 pos, out Quaternion rot)
	{
		pos = default;
		rot = default;
		return false;
	}

	private static bool PointerDown(bool right)
	{
		return false;
	}

	private bool OnBoard(Vector3 from, Vector3 dir, out Vector2 at, out Vector3 point, out bool inside)
	{
		at = default;
		point = default;
		inside = default;
		return false;
	}

	private LineRenderer MakeRay(bool right)
	{
		return null;
	}

	private Material PointerMaterial()
	{
		return null;
	}

	private void Accept(float now)
	{
	}

	private static Vector2 Stronger(Vector2 a, Vector2 b)
	{
		return default;
	}

	private static bool AnyButton(bool pointsLeft, bool pointsRight)
	{
		return false;
	}

	private static bool Pressed(XRController c, bool points)
	{
		return false;
	}

	private static bool Scrolls(Key k)
	{
		return false;
	}

	public void Preview(float since, float fraction, bool end)
	{
	}

	private void Look(float since, float sinceAccepted)
	{
	}

	private static float Hash(float n)
	{
		return 0f;
	}

	private Material Mat()
	{
		return null;
	}

	private void Lay()
	{
	}

	private void Compose()
	{
	}

	private static void Put(Color32[] buf, int h, int x, int y, Color32 c)
	{
	}

	private int Measure(string s)
	{
		return 0;
	}

	private IEnumerable<string> Wrap(string body, int width)
	{
		return null;
	}

	private void OnDestroy()
	{
	}
}
public static class GillaThreads
{
	private sealed class <Wrap>d__151 : !!0, !0, !!0, !0, !!0
	{
		private int <>1__state;

		private string <>2__current;

		private int <>l__initialThreadId;

		private string body;

		public string <>3__body;

		public GillaTerms <>4__this;

		private int width;

		public int <>3__width;

		private StringBuilder <line>5__2;

		private string[] <>7__wrap2;

		private int <>7__wrap3;

		private string <word>5__5;

		private string System.Collections.Generic.IEnumerator<System.String>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Wrap>d__151(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<string> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public static readonly int Most;

	private static readonly GillaToys.Limited scheduler;

	private static readonly TaskFactory factory;

	public static TaskScheduler Scheduler => null;

	public static int Running => 0;

	public static int Waiting => 0;

	public static int MostWaiting => 0;

	public static (int, double, double) Done => default;

	public static Task<T> Run<T>(Func<T> work)
	{
		return null;
	}

	public static Task<T> Run<T>(Func<T> work, CancellationToken drop)
	{
		return null;
	}

	public static Task Run(Action work)
	{
		return null;
	}

	public static void ClearCounts()
	{
	}
}
public class GillaToys : MonoBehaviour
{
	private sealed class Limited : TaskScheduler
	{
		internal readonly LinkedList<Task> queue;

		private readonly int most;

		private int draining;

		internal int busy;

		internal int done;

		internal int mostWaiting;

		internal double ms;

		internal double longest;

		public override int MaximumConcurrencyLevel => 0;

		public Limited(int most)
		{
		}

		protected override void QueueTask(Task task)
		{
		}

		private void Drain()
		{
		}

		protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
		{
			return false;
		}

		protected override bool TryDequeue(Task task)
		{
			return false;
		}

		protected override IEnumerable<Task> GetScheduledTasks()
		{
			return null;
		}

		private void <QueueTask>b__11_0(object _)
		{
		}
	}

	private static GillaToys you;

	private GorillaLocomotion.Player gt;

	private byte shown;

	private CosmeticToy toy;

	private Transform spine;

	private Quaternion rest;

	private int hand;

	private int layer;

	private bool away;

	private float home;

	private float pop;

	private float hop;

	private Vector3 fromPos;

	private Vector3 hopFrom;

	private Quaternion fromRot;

	private SkinnedMeshRenderer body;

	public static int Held => 0;

	public static byte NetState => 0;

	public static CosmeticToy Toy => null;

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	public static void AttachToPlayer()
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void LateUpdate()
	{
	}

	private bool KeepMonkey()
	{
		return false;
	}

	public static bool TryTake(int h, Vector3 at)
	{
		return false;
	}

	private void HopTo(int h, Vector3 at)
	{
	}

	public static bool HeldIn(int h)
	{
		return false;
	}

	public static void Release(int h, Vector3 velocity)
	{
	}

	public static void Back()
	{
	}

	private void GoHome(bool popIn)
	{
	}

	private void Make(byte id)
	{
	}

	private void FindBody()
	{
	}

	private Transform HandPose(int h)
	{
		return null;
	}

	private bool <KeepMonkey>g__Gone|28_0(int h)
	{
		return false;
	}
}
public interface IToyMove
{
	void Live();

	void Taken(int hand);

	bool LetGo(Vector3 velocity);
}
public static class GillaTurn
{
	public const int Snap = default(int);

	public const int Smooth = default(int);

	public const int Off = default(int);

	private const string ModeKey = null;

	private const string AngleKey = null;

	private const string SpeedKey = null;

	private static bool loaded;

	private static int mode;

	private static int snapAngle;

	private static int smoothSpeed;

	public static int Mode
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int SnapAngle
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static int SmoothSpeed
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static float DegreesPerSecond => 0f;

	public static string Describe()
	{
		return null;
	}

	private static void Load()
	{
	}

	private static void Save()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaTvSong : MonoBehaviour
{
	public AudioSource source;

	public Bounds[] room;

	public float volume;

	public float fade;

	private const float Ease = default(float);

	private const float OutOfStep = default(float);

	private float level;

	private float nextCheck;

	public float Level => 0f;

	public float Length => 0f;

	public float SongTime => 0f;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private Vector3 Ears()
	{
		return default;
	}

	public float Inside(Vector3 p)
	{
		return 0f;
	}
}
public class GillaUpdateBoard : MonoBehaviour
{
	public Renderer screen;

	public TextAsset notes;

	public PressKey upKey;

	public PressKey downKey;

	public TextAsset titleFont;

	public TextAsset textFont;

	private const int W = default(int);

	private const int H = default(int);

	private const int Top = default(int);

	private const int Step = default(int);

	private const int Wrap = default(int);

	private const int Rows = default(int);

	private static readonly int BaseMap;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string heading;

	private readonly List<(string, bool)> lines;

	private int page;

	private int read;

	private int Pages => 0;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnKey(PressKey key)
	{
	}

	public void Refresh()
	{
	}

	private void Read()
	{
	}

	private void Redraw()
	{
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style, bool centred = default(bool))
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaVoiceClient : FusionVoiceClient
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Dismemberment.Part> <>9__36_0;

		internal bool <FindBody>b__36_0(Dismemberment.Part p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass16_0
	{
		public string got;

		internal void <Fetching>b__0(bool ok, string fresh)
		{
		}
	}

	private const float RetryFirst = default(float);

	private const float RetryMost = default(float);

	private static GillaVoiceClient <Current>k__BackingField;

	private string ticket;

	private bool fetching;

	private float retryWait;

	private float nextRetry;

	private NetworkRunner game;

	private bool warned;

	public static GillaVoiceClient Current
	{
		get
		{
			return <Current>k__BackingField;
		}
		private set
		{
			<Current>k__BackingField = value;
		}
	}

	protected override void Awake()
	{
	}

	protected override void OnDestroy()
	{
	}

	protected override bool ConnectVoice()
	{
		return false;
	}

	private void Fetch()
	{
	}

	private IEnumerator Fetching()
	{
		return null;
	}

	private void Later()
	{
	}

	protected override void Update()
	{
	}

	protected override bool JoinVoiceRoom(string voiceRoomName)
	{
		return false;
	}

	protected override Speaker InstantiateSpeakerForRemoteVoice(int playerId, byte voiceId, object userData)
	{
		return null;
	}

	private bool VoiceFrom(int voicePlayer, string user)
	{
		return false;
	}

	public static bool Theirs(Speaker speaker, string user)
	{
		return false;
	}
}
public class GillaVoiceGate : MonoBehaviour
{
	private sealed class <Fetching>d__16 : !0, !!0, !0
	{
		private int <>1__state;

		private object <>2__current;

		public GillaVoiceClient <>4__this;

		private GillaVoiceClient.<>c__DisplayClass16_0 <>8__1;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Fetching>d__16(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private static int dropped;

	private bool inVoice;

	public static int Dropped => 0;

	private void Start()
	{
	}

	private void PhotonVoiceCreated(PhotonVoiceCreatedParams p)
	{
	}

	private void PhotonVoiceRemoved()
	{
	}

	public static T[] Through<T>(T[] frame)
	{
		return null;
	}
}
public static class GillaVoiceVolume
{
	private const string Key = null;

	public const int Most = default(int);

	public const int Step = default(int);

	private static bool loaded;

	private static int percent;

	private static float factor;

	public static int Percent
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public static float Factor => 0f;

	public static void Ready()
	{
	}

	private static void Forget()
	{
	}
}
public class GillaVoxelSplash : MonoBehaviour
{
	public Mesh ball;

	public Mesh drop;

	public Material material;

	public int most;

	private const float Gravity = default(float);

	private static readonly int DotsId;

	private static readonly int BrightId;

	private static GillaVoxelSplash instance;

	private ParticleSystem balls;

	private ParticleSystem drops;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private ParticleSystem Make(string name, Mesh mesh)
	{
		return null;
	}

	public static void Emit(Vector3 at, float strength)
	{
	}

	private void Burst(ParticleSystem ps, Vector3 at, float strength, int count, float small, float big, Color colour)
	{
	}
}
public class GillaWarmUp : MonoBehaviour
{
	private class Drop<T> : !!0, T
	{
		public T[] Process(T[] buf)
		{
			return null;
		}

		public void Dispose()
		{
		}
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<Renderer, (Renderer, Mesh)> <>9__42_0;

		public static Func<(Renderer, Mesh), int> <>9__42_1;

		public static Func<Material, bool> <>9__42_2;

		public static Func<NetworkBootstrap, NetworkObject> <>9__45_0;

		public static Func<NetworkObject, bool> <>9__45_1;

		public static Func<SkinnedMeshRenderer, bool> <>9__45_2;

		public static Func<SkinnedMeshRenderer, Material[]> <>9__45_3;

		public static Func<Material[], bool> <>9__45_4;

		internal (Renderer, Mesh) <Make>b__42_0(Renderer r)
		{
			return default;
		}

		internal int <Make>b__42_1((Renderer, Mesh) x)
		{
			return 0;
		}

		internal bool <Make>b__42_2(Material m)
		{
			return false;
		}

		internal NetworkObject <Practice>b__45_0(NetworkBootstrap n)
		{
			return null;
		}

		internal bool <Practice>b__45_1(NetworkObject p)
		{
			return false;
		}

		internal bool <Practice>b__45_2(SkinnedMeshRenderer s)
		{
			return false;
		}

		internal Material[] <Practice>b__45_3(SkinnedMeshRenderer s)
		{
			return null;
		}

		internal bool <Practice>b__45_4(Material[] m)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass55_0
	{
		public List<AudioClip> clips;
	}

	private sealed class <Others>d__60 : !!0, !0, !!0, !0, !!0
	{
		private int <>1__state;

		private Material <>2__current;

		private int <>l__initialThreadId;

		private GillaGoreAssets <gore>5__2;

		private Material[] <>7__wrap2;

		private int <>7__wrap3;

		private GillaHands.Piece[] <>7__wrap4;

		private Material System.Collections.Generic.IEnumerator<UnityEngine.Material>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Others>d__60(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<Material> System.Collections.Generic.IEnumerable<UnityEngine.Material>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	private const float Size = default(float);

	private const float Ahead = default(float);

	public const int FramesEach = default(int);

	private int <Specks>k__BackingField;

	private long <PracticeMs>k__BackingField;

	private Mesh little;

	private Mesh ripSkin;

	private Material ripMat;

	private Material fleshMat;

	private Material boneMat;

	private Material[] unhurtMats;

	private readonly List<Mesh> baked;

	public static readonly HashSet<string> Warmed;

	private Light lamp;

	private Volume dread;

	private int frame;

	private Camera[] lensCopies;

	private RenderTexture lensTarget;

	private static int <LensFrames>k__BackingField;

	private static int <LensPostFrames>k__BackingField;

	private static GraphicsFormat <LensColour>k__BackingField;

	private static GraphicsFormat <LensDepth>k__BackingField;

	private const int PracticeBody = default(int);

	private static bool <KilledPractice>k__BackingField;

	public int Specks
	{
		get
		{
			return <Specks>k__BackingField;
		}
		private set
		{
			<Specks>k__BackingField = value;
		}
	}

	public long PracticeMs
	{
		get
		{
			return <PracticeMs>k__BackingField;
		}
		private set
		{
			<PracticeMs>k__BackingField = value;
		}
	}

	public static int LensFrames
	{
		get
		{
			return <LensFrames>k__BackingField;
		}
		private set
		{
			<LensFrames>k__BackingField = value;
		}
	}

	public static int LensPostFrames
	{
		get
		{
			return <LensPostFrames>k__BackingField;
		}
		private set
		{
			<LensPostFrames>k__BackingField = value;
		}
	}

	public static GraphicsFormat LensColour
	{
		get
		{
			return <LensColour>k__BackingField;
		}
		private set
		{
			<LensColour>k__BackingField = value;
		}
	}

	public static GraphicsFormat LensDepth
	{
		get
		{
			return <LensDepth>k__BackingField;
		}
		private set
		{
			<LensDepth>k__BackingField = value;
		}
	}

	public static bool KilledPractice
	{
		get
		{
			return <KilledPractice>k__BackingField;
		}
		private set
		{
			<KilledPractice>k__BackingField = value;
		}
	}

	public static string Signature(Renderer r, Material m)
	{
		return null;
	}

	public static GillaWarmUp Run()
	{
		return null;
	}

	private void Make()
	{
	}

	private void LensCopies()
	{
	}

	private void Drawn(ScriptableRenderContext context, Camera cam)
	{
	}

	private void Practice()
	{
	}

	private void KillPractice(Transform under, Dismemberment from)
	{
	}

	private void SawPractice(Transform under)
	{
	}

	private void Plain(string name, Mesh mesh, Material mat)
	{
	}

	private Mesh Four(Mesh from)
	{
		return null;
	}

	private static void Sounds()
	{
	}

	private void Piece(SkinnedMeshRenderer skin, Material[] mats)
	{
	}

	private void PracticeParticles()
	{
	}

	private static Mesh MeshOf(Renderer r)
	{
		return null;
	}

	private static IEnumerable<GameObject> Prefabs()
	{
		return null;
	}

	private static IEnumerable<Material> Others()
	{
		return null;
	}

	private void Speck(Mesh mesh, Material[] mats, Renderer like, bool lightmapped)
	{
	}

	private Mesh Little()
	{
		return null;
	}

	private void LateUpdate()
	{
	}

	private void OnDestroy()
	{
	}

	internal static void <Sounds>g__Add|55_0(AudioClip[] these, ref <>c__DisplayClass55_0 P_1)
	{
	}
}
public class GillaWaterSim : MonoBehaviour
{
	private sealed class <Prefabs>d__59 : !0, !!0, !0, !!0, !0
	{
		private int <>1__state;

		private GameObject <>2__current;

		private int <>l__initialThreadId;

		private GillaSpawnables <spawnables>5__2;

		private MonsterDirector.Entry[] <>7__wrap2;

		private int <>7__wrap3;

		private CosmeticCatalog.Entry[] <>7__wrap4;

		private MonsterDirector[] <>7__wrap5;

		private MonsterDisplay.Spawn[] <>7__wrap6;

		private int <>7__wrap7;

		private GillaItemDirector[] <>7__wrap8;

		private GillaItemDirector.Kind[] <>7__wrap9;

		private GillaSplashDirector[] <>7__wrap10;

		private NetworkBootstrap[] <>7__wrap11;

		private GameObject System.Collections.Generic.IEnumerator<UnityEngine.GameObject>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Prefabs>d__59(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<GameObject> System.Collections.Generic.IEnumerable<UnityEngine.GameObject>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public Shader simShader;

	public float spread;

	public float damp;

	public float keep;

	public const int Size = default(int);

	public const float Cell = default(float);

	private const float StepEvery = default(float);

	private const int MaxDrops = default(int);

	private static GillaWaterSim instance;

	private static readonly List<Vector4> pending;

	private static readonly Vector4[] drops;

	private static readonly int WaveTex;

	private static readonly int WaveRect;

	private static readonly int SolidTex;

	private static readonly int SolidRect;

	private static readonly int SimRect;

	private static readonly int Shift;

	private static readonly int C;

	private static readonly int Damp;

	private static readonly int Keep;

	private static readonly int DropCount;

	private static readonly int Drops;

	private RenderTexture front;

	private RenderTexture back;

	private Material mat;

	private int cornerX;

	private int cornerZ;

	private bool placed;

	private bool broken;

	private float budget;

	public static void Drop(Vector3 at, float strength)
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private bool Ready()
	{
		return false;
	}

	private void LateUpdate()
	{
	}

	private void Step(GillaSplashPool pool, int x, int z)
	{
	}

	internal static RenderTexture <Ready>g__Make|34_0(string name, ref GillaWounds.<>c__DisplayClass34_0 P_1)
	{
		return null;
	}
}
public class GillaWoundBend : MonoBehaviour
{
	private static readonly int OtherBone;

	public Transform other;

	public Matrix4x4 bind;

	private Renderer shown;

	private MaterialPropertyBlock block;

	private void LateUpdate()
	{
	}

	public void Bend()
	{
	}
}
public class GillaWounds : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass34_0
	{
		public RenderTextureFormat format;
	}

	private class KerfCut
	{
		public GoreSection section;

		public GillaRip.Along along;

		public Vector4 c;

		public Vector4 n;

		public Vector4 d;

		public Vector4 wantC;

		public Vector4 wantD;

		public readonly List<Mesh> meshes;

		public readonly List<(GameObject, Material, SkinnedMeshRenderer)> walls;

		public readonly List<Mesh> made;

		public bool walled;
	}

	private class Posed
	{
		public int frame;

		public Matrix4x4[] posing;

		public Vector3[] at;
	}

	internal class BoneShape
	{
		public Vector3[] at;

		public Vector3[] faces;

		public Vector3[] middles;

		public int[] corners;

		public int[] across;

		public int[] point;

		public int points;

		public Bounds bounds;
	}

	private class Broken
	{
		public MeshFilter filter;

		public Mesh whole;

		public Mesh left;

		public float gone;

		public float thick;

		public int version;

		public GoreSection section;

		public Vector4 cut;
	}

	private class Soon
	{
		public int at;

		public int serial;

		public GoreSection section;

		public Vector4 wound;

		public Vector4 axis;

		public Vector4 side;

		public CraterIn crater;

		public Task<CraterOut> made;

		public bool gone;

		public bool burst;

		public bool stump;

		public Vector3 point;
	}

	private struct Skin
	{
		public Vector3[] vs;

		public int[] tris;

		public Bounds box;
	}

	private class CraterIn
	{
		public int w;

		public GoreSection section;

		public Vector3 middle;

		public Vector3 axis;

		public Vector3 side;

		public Vector3 side2;

		public Vector3 openingAt;

		public float radius;

		public float length;

		public float shape;

		public float pocket;

		public Vector4 cut;

		public Skin[] skin;

		public Vector3[] lump;

		public int[] lumpTris;

		public Transform bone;

		public Transform other;

		public Matrix4x4 bind;

		public Matrix4x4 otherBind;

		public List<(Vector3, float)> places;
	}

	private class CraterOut
	{
		public List<Vector3> verts;

		public List<Vector3> wayOut;

		public List<Vector2> uv;

		public List<Vector2> skinDepth;

		public List<Vector2> bends;

		public List<Vector4> opening;

		public List<int> faces;
	}

	private class BoneOut
	{
		public List<Vector3> verts;

		public List<Vector3> faces;

		public List<Vector3> wayOut;

		public List<Vector2> uv;

		public List<Vector2> depth;

		public List<Vector4> opening;

		public List<int> index;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Dismemberment.Part> <>9__158_0;

		public static Predicate<(Broken, int, Task<BoneOut>)> <>9__229_0;

		internal bool <get_Headless>b__158_0(Dismemberment.Part p)
		{
			return false;
		}

		internal bool <Step>b__229_0((Broken, int, Task<BoneOut>) x)
		{
			return false;
		}

		internal int <.cctor>b__282_0(int i)
		{
			return 0;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass187_0
	{
		public Vector3 at;

		public float size;

		public List<(GoreSection, string)> all;

		public float reach;

		public float nearestD;

		public GoreSection nearestSection;

		public string nearestBone;

		public Vector3 nearestWay;

		public Vector3 nearestAt;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass199_0
	{
		public System.Random rng;
	}

	private sealed class <>c__DisplayClass205_0
	{
		public CraterIn c;

		internal CraterOut <OnItsWay>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass209_0
	{
		public GameObject wall;

		internal bool <ArmTorn>b__0((GameObject, GoreSection) x)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass209_1
	{
		public GameObject go;

		internal bool <ArmTorn>b__1((GameObject, GoreSection) x)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass210_0
	{
		public System.Random rng;
	}

	private sealed class <>c__DisplayClass229_0
	{
		public Vector4[] w;

		public Vector4[] ax;

		public Vector4[] sd;

		public int n;
	}

	private sealed class <>c__DisplayClass229_1
	{
		public BoneShape shape;

		public float gone;

		public float thick;

		public Vector4 cut;

		public <>c__DisplayClass229_0 CS$<>8__locals1;

		internal BoneOut <Step>b__1()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass238_0
	{
		public Vector3 from;

		public Vector3 side;

		public float half;

		public float size;

		public Vector3 side2;

		public List<Vector2>[] grid;

		public Vector3 axis;

		public float pocket;

		public float radius;

		internal float <UnderSkinAlong>b__0(Vector3 q)
		{
			return 0f;
		}
	}

	private sealed class <>c__DisplayClass250_0
	{
		public System.Random rng;

		public Vector4 cut;

		public Func<Vector3, float> inSkin;

		public float shape;

		public Vector3 side;

		public Vector3 side2;

		public Vector3 axis;

		public float turnPhoto;

		public Vector2 shiftPhoto;

		public Vector3 middle;

		public float radius;

		public float length;

		internal float <Crater>g__R|0()
		{
			return 0f;
		}

		internal float <Crater>b__1(Vector3 p)
		{
			return 0f;
		}

		internal float <Crater>g__Wobble|2(float round)
		{
			return 0f;
		}

		internal Vector3 <Crater>g__Way|3(float down, float round)
		{
			return default;
		}

		internal Vector2 <Crater>g__Photo|4(Vector3 p)
		{
			return default;
		}

		internal float <Crater>g__Down|5(Vector3 p)
		{
			return 0f;
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass252_0
	{
		public Dictionary<Transform, float> says;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass252_1
	{
		public Transform[] by;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass252_2
	{
		public BoneWeight w;

		public Transform[] by;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass264_0
	{
		public Vector4[] wounds;

		public Vector4[] axes;

		public Vector4[] sides;

		public List<Vector3> verts;

		public List<Vector3> faces;

		public List<Vector2> uv;

		public List<Vector4> opening;

		public List<Vector2> depth;

		public List<Vector3> wayOut;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass274_0
	{
		public int x;

		public int y;

		public int z;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass28_0
	{
		public List<Mesh> begun;

		public GillaRip.Along along;

		public CancellationToken drop;
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass59_0
	{
		public GillaWounds <>4__this;

		public SkinnedMeshRenderer skin;

		public ApePart part;
	}

	private sealed class <>c__DisplayClass62_0
	{
		public GillaRip.Along along;

		public int keep;

		public List<Mesh> past;

		public GillaWounds <>4__this;

		internal void <EarlierFlesh>g__Split|0(SkinnedMeshRenderer r, Action gone)
		{
		}
	}

	private sealed class <>c__DisplayClass62_1
	{
		public GameObject go;

		public int at;

		public <>c__DisplayClass62_0 CS$<>8__locals1;

		internal void <EarlierFlesh>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass62_2
	{
		public GameObject go;

		internal void <EarlierFlesh>b__2()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass63_0
	{
		public int[] map;

		public List<Vector3> oAt;

		public Vector3[] at;

		public bool hasN;

		public List<Vector3> oN;

		public Vector3[] normals;

		public bool hasW;

		public List<BoneWeight> oW;

		public BoneWeight[] weights;

		public List<Vector4>[] oUv;

		public List<Vector4>[] uvs;

		public Dictionary<long, int> crossed;

		public float[] d;
	}

	private sealed class <OpenKerfs>d__34 : !!0, !0, !!0, !0, !!0
	{
		private int <>1__state;

		private (int, GoreSection, GillaRip.Along, Vector3, Vector3, Vector3) <>2__current;

		private int <>l__initialThreadId;

		public GillaWounds <>4__this;

		private int <i>5__2;

		private (int, GoreSection, GillaRip.Along, Vector3, Vector3, Vector3) System.Collections.Generic.IEnumerator<System.ValueTuple<System.Int32,GoreSection,GillaRip.Along,UnityEngine.Vector3,UnityEngine.Vector3,UnityEngine.Vector3>>.Current => default;

		private object System.Collections.IEnumerator.Current => null;

		public <OpenKerfs>d__34(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<(int, GoreSection, GillaRip.Along, Vector3, Vector3, Vector3)> System.Collections.Generic.IEnumerable<System.ValueTuple<System.Int32,GoreSection,GillaRip.Along,UnityEngine.Vector3,UnityEngine.Vector3,UnityEngine.Vector3>>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	public const int Kerfs = default(int);

	private static readonly int[] KerfCIds;

	private static readonly int[] KerfNIds;

	private static readonly int[] KerfDIds;

	private static readonly int KerfOnId;

	private static readonly int KerfCId;

	private static readonly int KerfNId;

	private static readonly int KerfDId;

	private static readonly int RipOnId;

	private const float KerfEase = default(float);

	private readonly KerfCut[] kerfCuts;

	private int kerfsOn;

	private readonly List<UnityEngine.Object> sawnMade;

	private readonly List<(GameObject, SkinnedMeshRenderer)> sawnFlesh;

	private readonly List<(GillaRip.Along, int)>[] sawnAt;

	public static float LastSawWaitMs;

	public static float WorstSawWaitMs;

	public static string LastSawRefused;

	public const int Max = default(int);

	private const int Spots = default(int);

	public const bool ShowsBones = default(bool);

	public const bool ShowsSpray = default(bool);

	public const bool ShowsBits = default(bool);

	public const bool ShowsLumps = default(bool);

	public const bool ShowsOrgans = default(bool);

	private static GillaGoreAssets assets;

	private static readonly ProfilerMarker AddMark;

	private static readonly ProfilerMarker BonesMark;

	private static readonly ProfilerMarker CraterMark;

	private static readonly ProfilerMarker BurstMark;

	private static readonly ProfilerMarker PutMark;

	private static readonly int[] WoundIds;

	private static readonly int[] AxisIds;

	private static readonly int[] SideIds;

	private static readonly int[] SpotIds;

	private static readonly Dictionary<Mesh, Mesh> carrying;

	private static readonly Dictionary<Mesh, Vector3[]> vertices;

	private static readonly Dictionary<Mesh, Vector3[]> normals;

	private static readonly Dictionary<Mesh, BoneShape> boneShapes;

	private static readonly Dictionary<Mesh, int[]> skinPoints;

	private static readonly Dictionary<Mesh, int[]> skinTriangles;

	private static readonly Dictionary<Mesh, BoneWeight[]> boneWeights;

	private static readonly Dictionary<Mesh, Bounds> boxes;

	private static readonly Dictionary<Mesh, Matrix4x4[]> bindsOf;

	private static readonly Dictionary<SkinnedMeshRenderer, Posed> posedSkins;

	private static readonly List<(GoreSection, string)> near;

	private static readonly int OffLId;

	private static readonly int OffRId;

	private const float FarOff = default(float);

	private Dismemberment copy;

	private GillaCorpse corpse;

	private SkinnedMeshRenderer[] skins;

	private readonly Dictionary<string, (Transform, Matrix4x4)> bones;

	private readonly Vector4[] wounds;

	private readonly Vector4[] axes;

	private readonly Vector4[] sides;

	private readonly GameObject[] walls;

	private int count;

	private int next;

	private readonly bool[] showing;

	private MonsterGore fitted;

	private Mesh fittedMesh;

	private readonly bool[] armOff;

	private readonly Vector4[] cuts;

	private readonly GoreSection[] landedOn;

	private readonly bool[] stumps;

	private readonly List<(GameObject, GoreSection)> pieces;

	private readonly Dictionary<Material, Material> wounded;

	private readonly List<(SkinnedMeshRenderer, Mesh, Material[])> whole;

	private readonly List<(Transform, Vector3)> eyesOut;

	private readonly List<Material> skinMats;

	private readonly List<Mesh> wallMeshes;

	private readonly List<Broken> breakable;

	private Material boneMat;

	private Material gutMat;

	private Material wallMat;

	private bool hurt;

	private readonly bool[] drawnOn;

	private readonly Vector4[] drawn;

	private readonly Vector4[] drawnAxes;

	private readonly Vector4[] drawnSides;

	private readonly List<Soon> soons;

	private readonly HashSet<Broken> toBreak;

	private List<(Broken, int, Task<BoneOut>)> breaking;

	private int serials;

	private int breakingUpTo;

	private int brokenUpTo;

	private static readonly List<GillaWounds> busy;

	private static readonly Queue<Action> after;

	private static readonly Queue<(GillaWounds, GoreSection, Vector3, bool)> waiting;

	private static readonly Stopwatch addFor;

	private static int addFrame;

	private static bool adding;

	private const double AddMsAFrame = default(double);

	private readonly List<Vector4> had;

	private const float ShapesOff = default(float);

	private const float Under = default(float);

	private static readonly Stopwatch putFor;

	private const double PutMs = default(double);

	private const int Rings = default(int);

	private const int Round = default(int);

	private static Mesh lumpFrom;

	private static Vector3[] lumpAt;

	private static int[] lumpTris;

	internal bool HasStumps => false;

	public int KerfCount => 0;

	private static bool AddedEnough => false;

	private static GillaGoreAssets Assets => null;

	public int Count => 0;

	public int EyesOut => 0;

	private bool Headless => false;

	public static bool Coming => false;

	public static bool Pending => false;

	public static int MeshesReady => 0;

	internal bool Stump(ApePart part)
	{
		return false;
	}

	internal void TakeStumps(GillaWounds from)
	{
	}

	private void AddLimb(List<(GoreSection, Vector3, Vector3, float)> into, ApePart part, GoreSection section, string bone, Vector3 a, Vector3 b, float radius)
	{
	}

	internal bool OnStump(ApePart part, Vector3 body, float margin)
	{
		return false;
	}

	public Vector2 KerfDepth(int slot)
	{
		return default;
	}

	internal bool SawReady(GoreSection section, GillaRip.Along along)
	{
		return false;
	}

	internal static bool SawSkinReady(SkinnedMeshRenderer skin, GillaRip.Along along)
	{
		return false;
	}

	internal static bool SawPartReady(Dismemberment copy, ApePart part, GillaRip.Along along)
	{
		return false;
	}

	internal List<Mesh> BeginSaw(GoreSection section, GillaRip.Along along, CancellationToken drop)
	{
		return null;
	}

	public bool KerfWalled(int slot)
	{
		return false;
	}

	public void Kerf(int slot, GoreSection section, GillaRip.Along along, Vector3 middle, Vector3 way, Vector3 half, bool now = default(bool))
	{
	}

	internal IEnumerable<(int, GoreSection, GillaRip.Along, Vector3, Vector3, Vector3)> OpenKerfs()
	{
		return null;
	}

	public void EndKerf(int slot)
	{
	}

	public void EndKerfs()
	{
	}

	public int KerfOn(GoreSection section, GillaRip.Along along)
	{
		return 0;
	}

	public int FreeKerf(GoreSection section)
	{
		return 0;
	}

	private bool KerfCuts(SkinnedMeshRenderer s, GoreSection section)
	{
		return false;
	}

	internal static Mesh Unwounded(Mesh m)
	{
		return null;
	}

	private void KerfUniforms()
	{
	}

	private static void KerfBox(Material m, KerfCut k)
	{
	}

	private void KerfPump()
	{
	}

	private static bool Drawn(SkinnedMeshRenderer skin)
	{
		return false;
	}

	private SkinnedMeshRenderer SkinOf(Mesh source)
	{
		return null;
	}

	private static void Show(GameObject go, bool on)
	{
	}

	private void OnDisable()
	{
	}

	private static Material FleshOpen(Material lump, string name)
	{
		return null;
	}

	private static GameObject Skinned(string name, Mesh mesh, SkinnedMeshRenderer skin, Material mat)
	{
		return null;
	}

	private void Walls(KerfCut k)
	{
	}

	internal string SawBone(GoreSection section, Vector3 world)
	{
		return null;
	}

	internal string BodyBone(GoreSection section, Vector3 body)
	{
		return null;
	}

	internal bool HasBone(string name)
	{
		return false;
	}

	internal bool SawArm(ApePart part, GillaRip.Along along, Vector3 impulse, out GameObject piece, out Vector3 cutAt, out Vector3 outWay)
	{
		piece = null;
		cutAt = default;
		outWay = default;
		return false;
	}

	private GameObject SawArmPiece(ApePart part, GillaRip.Along along, Vector3 impulse, out Vector3 cutAt, out Vector3 outWay, out bool cut)
	{
		cutAt = default;
		outWay = default;
		cut = default;
		return null;
	}

	internal bool SawBodyPart(ApePart part, SkinnedMeshRenderer skin, GillaRip.Along along, Vector3 impulse, AudioClip[] dropSounds, Transform owner, out GameObject piece, out Vector3 cutAt, out Vector3 outWay)
	{
		piece = null;
		cutAt = default;
		outWay = default;
		return false;
	}

	internal IEnumerable<SkinnedMeshRenderer> SawnFleshSkins()
	{
		return null;
	}

	internal bool MadeBySaw(UnityEngine.Object o)
	{
		return false;
	}

	private GameObject SawPiece(ApePart part, SkinnedMeshRenderer skin, GillaRip.Along along, Vector3 impulse, bool throwIt, AudioClip[] dropSounds, float life, Transform owner, out Vector3 cutAt, out Vector3 outWay, out bool cut)
	{
		cutAt = default;
		outWay = default;
		cut = default;
		return null;
	}

	private static string BaseName(string name)
	{
		return null;
	}

	private bool Told(Material[] mats)
	{
		return false;
	}

	private List<Mesh> EarlierFlesh(ApePart part, SkinnedMeshRenderer skin, GillaRip.Along along, int keep)
	{
		return null;
	}

	private static Mesh FleshSide(Mesh m, GillaRip.Along along, int sign, string name)
	{
		return null;
	}

	private static Vector3? Crossing(GillaRip.Along along, Vector3 a, Vector3 b, out bool found)
	{
		found = default;
		return null;
	}

	private Material[] Ripped(Material[] mats, bool told)
	{
		return null;
	}

	public bool Has(GoreSection section, Vector3 point)
	{
		return false;
	}

	private void Had(GoreSection section, Vector3 point)
	{
	}

	public static GillaWounds On(Dismemberment copy)
	{
		return null;
	}

	public static GillaWounds On(GameObject monster, MonsterGore gore, SkinnedMeshRenderer skin, Mesh imported)
	{
		return null;
	}

	public static GillaWounds OnBody(GillaCorpse body, Vector4[] holes, Vector4[] ways, Vector4[] holeSides, int many)
	{
		return null;
	}

	internal static bool Knows(Mesh imported)
	{
		return false;
	}

	internal static void Know(Mesh imported, Mesh carried, Vector3[] at, Vector3[] faces, BoneWeight[] weights, int[] points, int[] tris, Bounds box)
	{
	}

	private static Bounds Box(Mesh m)
	{
		return default;
	}

	private static bool IsLimb(GoreSection s)
	{
		return false;
	}

	private void Find()
	{
	}

	private void OnDestroy()
	{
	}

	private void PartTorn(ApePart part, GameObject piece)
	{
	}

	private static void Off(GameObject go, GameObject piece)
	{
	}

	private Transform PartRoot(ApePart part)
	{
		return null;
	}

	private bool Gone(GoreSection s)
	{
		return false;
	}

	private bool Off(ApePart p)
	{
		return false;
	}

	private bool SawnOff(ApePart p)
	{
		return false;
	}

	private bool TornSkin(SkinnedMeshRenderer skin)
	{
		return false;
	}

	private void LateUpdate()
	{
	}

	public Vector3 World(string bone, Vector3 body)
	{
		return default;
	}

	public Vector3 OnBody(string bone, Vector3 world)
	{
		return default;
	}

	public Transform BoneAt(GoreSection section, Vector3 point, out Vector3 local)
	{
		local = default;
		return null;
	}

	private static float ToSegment(Vector3 at, Vector3 a, Vector3 b, out Vector3 nearest)
	{
		nearest = default;
		return 0f;
	}

	public bool Hit(Vector3 at, float reach, Vector3 speed, out GoreSection section, out Vector3 point)
	{
		section = default;
		point = default;
		return false;
	}

	public bool Surface(Vector3 at, float reach, out GoreSection section, out Vector3 world, out Vector3 body, out Vector3 normal, out float inside)
	{
		section = default;
		world = default;
		body = default;
		normal = default;
		inside = default;
		return false;
	}

	private bool DrawnSkin(GoreSection section, Vector3 at, out Vector3 surface, out Vector3 normal, out float d, out float far)
	{
		surface = default;
		normal = default;
		d = default;
		far = default;
		return false;
	}

	private static Posed PoseOf(SkinnedMeshRenderer skin, Mesh mesh, BoneWeight[] weights, int[] points)
	{
		return null;
	}

	public static void ForgetPoses()
	{
	}

	public Vector3 WorldOn(GoreSection section, Vector3 point)
	{
		return default;
	}

	private bool Shape(Vector3 at, float reach, out GoreSection section, out string on, out Vector3 surface, out Vector3 normal, out float best, List<(GoreSection, string)> all = null)
	{
		section = default;
		on = null;
		surface = default;
		normal = default;
		best = default;
		return false;
	}

	public void Shapes(List<(GoreSection, Vector3, Vector3, float)> into)
	{
	}

	private static string PartName(GoreSection section)
	{
		return null;
	}

	public Vector3 NearestSkin(GoreSection section, Vector3 point)
	{
		return default;
	}

	private static int[] SkinPoints(Mesh m, Material[] mats)
	{
		return null;
	}

	private static int[] SkinTriangles(Mesh m, Material[] mats)
	{
		return null;
	}

	private static Vector3[] Vertices(Mesh m)
	{
		return null;
	}

	private static Vector3[] Normals(Mesh m)
	{
		return null;
	}

	private static float RadiusOf(GoreSection s)
	{
		return 0f;
	}

	private static float LengthOf(GoreSection s)
	{
		return 0f;
	}

	public void Add(GoreSection section, Vector3 point, float radius = default(float))
	{
	}

	private int Land(GoreSection section, Vector3 point, ref float radius)
	{
		return 0;
	}

	private void Draw(int at, Vector4 wound, Vector4 axis, Vector4 side)
	{
	}

	private void Uniforms()
	{
	}

	public void AddSoon(GoreSection section, Vector3 point, bool burst = default(bool))
	{
	}

	private void AddNow(GoreSection section, Vector3 point, bool burst)
	{
	}

	private void AddTimed(GoreSection section, Vector3 point, bool burst)
	{
	}

	private void OnItsWay(Soon s, float radius)
	{
	}

	private int FreeSlot()
	{
		return 0;
	}

	private void FitToLimb(GoreSection section, Vector3 point, ref float radius, ref float length)
	{
	}

	private MonsterGore.Limb LimbNear(GoreSection section, Vector3 point)
	{
		return null;
	}

	public void ArmTorn(GoreSection section, Vector3 cut, Vector3 way, GameObject piece)
	{
	}

	public void Stump(GoreSection section, Vector3 cut, Vector3 inward, float radius)
	{
	}

	public Material[] PieceLook(int[] slots, Material flesh)
	{
		return null;
	}

	private static bool Waits(GillaWounds w)
	{
		return false;
	}

	private static void AddWaiting(bool budget, GillaWounds only = null)
	{
	}

	public static void ThenAll(Action then)
	{
	}

	public static void Later(Action then)
	{
	}

	public static void Pump()
	{
	}

	private static bool PutEnough(bool budget)
	{
		return false;
	}

	private static void Run(Action then)
	{
	}

	private static void Fresh()
	{
	}

	public void Finish()
	{
	}

	public static void FinishAll()
	{
	}

	private void Mark(int wound)
	{
	}

	private bool Step(bool budget)
	{
		return false;
	}

	private Vector4 Spot(int wound, int which)
	{
		return default;
	}

	public void Practice()
	{
	}

	private Vector3 Inward(GoreSection section, Vector3 point)
	{
		return default;
	}

	private Vector3 SkinNormal(GoreSection section, Vector3 point)
	{
		return default;
	}

	private void FitToBody(Vector3 point, Vector3 inward, ref float radius, ref float length)
	{
	}

	private float ToOutside(Vector3 from, Vector3 way)
	{
		return 0f;
	}

	private static Func<Vector3, float> UnderSkinAlong(Skin[] skin, Vector3 from, Vector3 axis, Vector3 side, Vector3 side2, float radius, float pocket)
	{
		return null;
	}

	private (Transform, Matrix4x4) BoneOf(GoreSection section, Vector3 middle)
	{
		return default;
	}

	private void Wall(int w, GoreSection section)
	{
	}

	private CraterIn Prep(int w, GoreSection section)
	{
		return null;
	}

	private static CraterOut Crater(CraterIn c)
	{
		return null;
	}

	private bool PutCrater(CraterIn c, CraterOut o)
	{
		return false;
	}

	private Transform BendsWith(GoreSection section, Vector3 at, float reach, ref Transform bone, ref Matrix4x4 bind, out Matrix4x4 otherBind, out List<(Vector3, float)> places)
	{
		otherBind = default;
		places = null;
		return null;
	}

	private static List<Vector2> Bends(List<(Vector3, float)> places, List<Vector3> verts)
	{
		return null;
	}

	private void KnockOutEyes(GoreSection section, int wound)
	{
	}

	private void Open()
	{
	}

	private Material MonsterCopy(Material from)
	{
		return null;
	}

	public Material Unwounded(Material m)
	{
		return null;
	}

	internal static Material WoundedCopy(Material from)
	{
		return null;
	}

	private static Mesh Carrying(Mesh m)
	{
		return null;
	}

	private void ShowInside(GoreSection section)
	{
	}

	private void BreakBones(int wound)
	{
	}

	private void Break(Broken b)
	{
	}

	private static BoneOut BreakMath(BoneShape s, Vector4[] wounds, Vector4[] axes, Vector4[] sides, int count, float gone, float thick, Vector4 cut)
	{
		return null;
	}

	private void BreakPut(Broken b, BoneOut o)
	{
	}

	public void HoleOf(int i, out Vector3 hole, out Vector3 wayOut, out float across)
	{
		hole = default;
		wayOut = default;
		across = default;
	}

	public int BoneLeftIn(float much)
	{
		return 0;
	}

	private float OutOf(Vector3 p, int i)
	{
		return 0f;
	}

	internal static float OutOf(Vector3 p, Vector4 wound, Vector4 way, Vector4 side)
	{
		return 0f;
	}

	public void Holes(out Vector4[] holes, out Vector4[] ways, out Vector4[] holeSides, out int many)
	{
		holes = null;
		ways = null;
		holeSides = null;
		many = default;
	}

	public Vector3 PlusX()
	{
		return default;
	}

	private static float WobbleOf(float round, float shape)
	{
		return 0f;
	}

	internal static float Jag(Vector3 p, float radius)
	{
		return 0f;
	}

	internal static float Lumps(Vector3 p)
	{
		return 0f;
	}

	internal static BoneShape ShapeOf(Mesh m)
	{
		return null;
	}

	internal static bool WillShape(Mesh m, out Vector3[] at, out Vector3[] faces, out int[] corners, out Bounds bounds)
	{
		at = null;
		faces = null;
		corners = null;
		bounds = default;
		return false;
	}

	internal static BoneShape Shaped(Mesh m, Vector3[] at, Vector3[] faces, int[] corners, Bounds bounds)
	{
		return null;
	}

	public void Burst(GoreSection section, Vector3 point)
	{
	}

	public static void Chunks(Vector3 at, Vector3 outward, Mesh looks, Material material, int many, float smallest, float biggest, float fast, float spread = default(float))
	{
	}

	public void Clear()
	{
	}

	internal static void <BeginSaw>g__BeginOn|28_0(SkinnedMeshRenderer s, ref <>c__DisplayClass28_0 P_1)
	{
	}

	private Vector3 <SawPiece>g__Bind|59_0(string bone, ref <>c__DisplayClass59_0 P_1)
	{
		return default;
	}

	private Mesh <SawPiece>g__Bake|59_1(Mesh m, ref <>c__DisplayClass59_0 P_1)
	{
		return null;
	}

	internal static int <FleshSide>g__Keep|63_0(int i, ref <>c__DisplayClass63_0 P_1)
	{
		return 0;
	}

	internal static int <FleshSide>g__Cross|63_1(int inside, int outside, ref <>c__DisplayClass63_0 P_2)
	{
		return 0;
	}

	internal static void <Shape>g__Try|187_0(GoreSection s, string bone, Vector3 a, Vector3 b, float radius, ref <>c__DisplayClass187_0 P_5)
	{
	}

	internal static float <Land>g__R|199_0(ref <>c__DisplayClass199_0 P_0)
	{
		return 0f;
	}

	internal static float <Stump>g__R|210_0(ref <>c__DisplayClass210_0 P_0)
	{
		return 0f;
	}

	internal static float <Spot>g__Frac|230_0(float x)
	{
		return 0f;
	}

	internal static void <BendsWith>g__Say|252_0(int b, float much, ref <>c__DisplayClass252_0 P_2, ref <>c__DisplayClass252_1 P_3)
	{
	}

	internal static float <BendsWith>g__Of|252_1(Transform t, ref <>c__DisplayClass252_2 P_1)
	{
		return 0f;
	}

	internal static float <BreakMath>g__OutOfWound|264_0(Vector3 p, int i, ref <>c__DisplayClass264_0 P_2)
	{
		return 0f;
	}

	internal static int <BreakMath>g__Put|264_1(Vector3 at, Vector3 face, int w, float isBreak, float byBreak, ref <>c__DisplayClass264_0 P_5)
	{
		return 0;
	}

	internal static float <Lumps>g__At|274_0(int i, int j, int k, ref <>c__DisplayClass274_0 P_3)
	{
		return 0f;
	}
}
public enum GoreSection : byte
{
	// error: enumerator has no value
	Head,
	// error: enumerator has no value
	Torso,
	// error: enumerator has no value
	ArmL,
	// error: enumerator has no value
	ArmR,
	// error: enumerator has no value
	LegL,
	// error: enumerator has no value
	LegR
}
public class HandFeedback : MonoBehaviour
{
	public AudioClip footstep;

	public float volume;

	public float pitchMin;

	public float pitchMax;

	public float hardHitSpeed;

	public float minInterval;

	public float minAirTime;

	public float minSpeed;

	public float hapticMin;

	public float hapticMax;

	public float hapticSeconds;

	private GorillaLocomotion.Player gt;

	private AudioSource[] sources;

	private int next;

	private bool wasL;

	private bool wasR;

	private Vector3 lastL;

	private Vector3 lastR;

	private float coolL;

	private float coolR;

	private float offL;

	private float offR;

	private float speedL;

	private float speedR;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}

	private void Step(Transform hand, bool touching, ref bool was, ref Vector3 last, ref float cool, ref float off, ref float lastSpeed, XRNode node, float dt)
	{
	}

	private void Play(Vector3 at, Collider surface, float loud)
	{
	}
}
public class HandPoser : MonoBehaviour
{
	private sealed class <SawnFleshSkins>d__57 : !0, !!0, !0, !!0, !0
	{
		private int <>1__state;

		private SkinnedMeshRenderer <>2__current;

		private int <>l__initialThreadId;

		public GillaWounds <>4__this;

		private Enumerator<, > <>7__wrap1;

		private SkinnedMeshRenderer System.Collections.Generic.IEnumerator<UnityEngine.SkinnedMeshRenderer>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <SawnFleshSkins>d__57(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<SkinnedMeshRenderer> System.Collections.Generic.IEnumerable<UnityEngine.SkinnedMeshRenderer>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	[Serializable]
	public class Finger
	{
		public Transform[] bones;
	}

	private class Curler
	{
		public Transform[] bones;

		public Quaternion[] rest;

		public Vector3[] axis;

		public float value;

		public float vel;
	}

	public XRNode node;

	public Transform hand;

	public Finger thumb;

	public Finger index;

	public Finger[] gripFingers;

	public float fingerCurl;

	public float thumbCurl;

	public float responsiveness;

	public float overshoot;

	public float knuckleWeight;

	public bool invertCurl;

	public Vector3 palmNormalLocal;

	public float[] fingerJointWeights;

	public float[] thumbJointWeights;

	public float gripOverride;

	public bool desktopFallback;

	public bool remote;

	public float trigger;

	public float grip;

	public float thumbPress;

	private Curler _thumb;

	private Curler _index;

	private Curler[] _grip;

	private Vector3 _palmCentre;

	private Vector3 _palmN;

	private Vector3 _palmFace;

	private bool _ready;

	private void Start()
	{
	}

	private Vector3 KnuckleAxis()
	{
		return default;
	}

	private Vector3 KnuckleCentre()
	{
		return default;
	}

	private Vector3 PalmCentre()
	{
		return default;
	}

	private Curler Build(Finger f, bool isThumb, Vector3 across)
	{
		return null;
	}

	private void LateUpdate()
	{
	}

	private void Apply(Curler c, float target, float degrees, float dt, float[] weights)
	{
	}

	public void ReadNow(out float trigger, out float grip, out float thumbPress)
	{
		trigger = default;
		grip = default;
		thumbPress = default;
	}

	private void ReadInput(out float trigger, out float grip, out float thumbPress)
	{
		trigger = default;
		grip = default;
		thumbPress = default;
	}

	internal static void <PalmCentre>g__Add|32_0(Finger f, ref KillCam.<>c__DisplayClass32_0 P_1)
	{
	}
}
public static class HeadHider
{
	public static readonly string[] HeadBones;

	public static Mesh BuildCapped(Mesh src, Transform[] bones, string[] cut, float threshold)
	{
		return null;
	}

	public static Mesh BuildHeadless(Mesh src, Transform[] bones, float threshold = default(float))
	{
		return null;
	}

	public static Mesh BuildHeadless(Mesh src, Transform[] bones, string[] cut, float threshold)
	{
		return null;
	}

	internal static long <BuildCapped>g__Key|1_0(int a, int b)
	{
		return 0L;
	}
}
public class KillCam : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass32_0
	{
		public Vector3 sum;

		public int n;
	}

	public static KillCam Local;

	public Transform head;

	public GorillaLocomotion.Player locomotion;

	public Rigidbody body;

	public DismemberGroup dismember;

	public float follow;

	public float holdAfterBite;

	public float fadeSeconds;

	public float blackSeconds;

	public float maxSeconds;

	public float faceTurnSeconds;

	public float heldEyesOver;

	private Vector3 heldEyes;

	public float thrownSpeed;

	public float slamSpeed;

	public float thrownSeconds;

	public float handsBackOver;

	public float launchGrace;

	public float heldEase;

	public int punchesToKill;

	public float downSeconds;

	public float shoveDownSeconds;

	public float downTip;

	public float downFall;

	public float downRise;

	public const float ThrowLimit = default(float);

	public const float NotHeldAfterBack = default(float);

	private int <Hits>k__BackingField;

	private Vector3 <DeathVelocity>k__BackingField;

	private bool <BlownApart>k__BackingField;

	private bool <Busy>k__BackingField;

	private bool <Knocked>k__BackingField;

	[NonSerialized]
	public Transform respawnAt;

	private Transform onceAt;

	private static Action m_Died;

	private static Action m_Dying;

	private MonsterBrain <Killer>k__BackingField;

	private bool <FellInPit>k__BackingField;

	private Transform <HeldBy>k__BackingField;

	private Transform heldFace;

	private bool heldBegun;

	private bool heldFaced;

	private bool dying;

	private Vector3 spawnPos;

	private Quaternion spawnRot;

	private float t;

	private float biteAt;

	private float fadeBack;

	private float backAt;

	private float blinkTill;

	private float twistLeft;

	private float twistRate;

	private Renderer fade;

	private Material fadeMat;

	private RigidbodyInterpolation interp;

	private bool restoreInterp;

	private float flying;

	private Vector3 flew;

	private float downLeft;

	private float tipped;

	private float eyesWere;

	private Vector3 downGoing;

	private Vector3 tipAxis;

	private const float EyesLying = default(float);

	private const float DownFriction = default(float);

	private const int Solid = default(int);

	private bool doorCut;

	private Vector3 doorCutNormal;

	private float doorCutOff;

	private byte doorCutBy;

	private const float GoreWait = default(float);

	private readonly List<Renderer> hiddenBody;

	public int Hits
	{
		get
		{
			return <Hits>k__BackingField;
		}
		private set
		{
			<Hits>k__BackingField = value;
		}
	}

	public Vector3 DeathVelocity
	{
		get
		{
			return <DeathVelocity>k__BackingField;
		}
		private set
		{
			<DeathVelocity>k__BackingField = value;
		}
	}

	public bool BlownApart
	{
		get
		{
			return <BlownApart>k__BackingField;
		}
		private set
		{
			<BlownApart>k__BackingField = value;
		}
	}

	public bool Busy
	{
		get
		{
			return <Busy>k__BackingField;
		}
		private set
		{
			<Busy>k__BackingField = value;
		}
	}

	public bool Knocked
	{
		get
		{
			return <Knocked>k__BackingField;
		}
		private set
		{
			<Knocked>k__BackingField = value;
		}
	}

	public MonsterBrain Killer
	{
		get
		{
			return <Killer>k__BackingField;
		}
		private set
		{
			<Killer>k__BackingField = value;
		}
	}

	public bool FellInPit
	{
		get
		{
			return <FellInPit>k__BackingField;
		}
		private set
		{
			<FellInPit>k__BackingField = value;
		}
	}

	public Transform HeldBy
	{
		get
		{
			return <HeldBy>k__BackingField;
		}
		private set
		{
			<HeldBy>k__BackingField = value;
		}
	}

	public bool IsDying => false;

	public static event Action Died
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action Dying
	{
		add
		{
		}
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public bool Begin(MonsterBrain killer, Transform backTo = null)
	{
		return false;
	}

	public bool BeginHeld(Transform hand, Transform face, Vector3? eyesFromHand = null)
	{
		return false;
	}

	public void EndHeld(Vector3 velocity)
	{
	}

	public void EndHeld(Vector3 eyesAt, Vector3 velocity)
	{
	}

	private void FixedUpdate()
	{
	}

	private bool HandNearFloor(float reach)
	{
		return false;
	}

	public void Slammed(Vector3 going)
	{
	}

	public bool KnockDown(Vector3 going, float downFor = default(float))
	{
		return false;
	}

	private float EyesOverFloor(Vector3 eyes)
	{
		return 0f;
	}

	private void Lying(float dt)
	{
	}

	private void Tip(float to)
	{
	}

	private void Tip(float to, Vector3 eyes)
	{
	}

	public void Punched()
	{
	}

	public void Finished()
	{
	}

	public void Blasted(Vector3 velocity, int hits, bool blownApart)
	{
	}

	public void CutByDoor(Vector3 normal, float off, byte door)
	{
	}

	public bool TakeDoorCut(out Vector3 normal, out float off, out byte door)
	{
		normal = default;
		off = default;
		door = default;
		return false;
	}

	public void Shoved(Vector3 velocity)
	{
	}

	public void Die(bool tearHead = default(bool))
	{
	}

	public void DieInPit()
	{
	}

	private void Freeze()
	{
	}

	public void Blink(float seconds)
	{
	}

	public void Twist(float degrees, float seconds)
	{
	}

	public void TearArm(ApePart part)
	{
	}

	public void Bite()
	{
	}

	public bool Fell()
	{
		return false;
	}

	public void FadeIn()
	{
	}

	private void LateUpdate()
	{
	}

	private void LookUpAt(Vector3 face, float k)
	{
	}

	private Vector3 Unblocked(Vector3 from, Vector3 target)
	{
		return default;
	}

	public void Heal()
	{
	}

	public void HideBody()
	{
	}

	private void Respawn()
	{
	}

	public void SendHome()
	{
	}

	private Transform Back()
	{
		return null;
	}

	public static Transform ModeLobby()
	{
		return null;
	}

	private void Home(Transform back)
	{
	}

	private void Release(Vector3 pos, Quaternion rot, Vector3 velocity)
	{
	}

	private void BuildFade()
	{
	}

	private void SetFade(float a)
	{
	}

	private static void Buzz(float amp, float seconds)
	{
	}
}
public class MicLevel : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Comparison<RaycastHit> <>9__132_0;

		internal int <Unblocked>b__132_0(RaycastHit x, RaycastHit y)
		{
			return 0;
		}
	}

	public float minDb;

	public float maxDb;

	public float attack;

	public float release;

	public int sampleWindow;

	public bool useKeyboardFallback;

	public KeyCode testKey;

	private float <Level>k__BackingField;

	private float <RawLevel>k__BackingField;

	private float <Db>k__BackingField;

	private ModMenu.MicState <State>k__BackingField;

	public float ExternalLevel;

	public bool externalOnly;

	public static bool TestDenied;

	private static int <Asks>k__BackingField;

	private static bool asked;

	private AudioClip clip;

	private string device;

	private float[] buffer;

	private int lastPos;

	private float posStuckFor;

	private float retryIn;

	private int rateIndex;

	private float zeroFor;

	private KeyCode mappedFrom;

	private Key mappedKey;

	public float Level
	{
		get
		{
			return <Level>k__BackingField;
		}
		private set
		{
			<Level>k__BackingField = value;
		}
	}

	public float RawLevel
	{
		get
		{
			return <RawLevel>k__BackingField;
		}
		private set
		{
			<RawLevel>k__BackingField = value;
		}
	}

	public float Db
	{
		get
		{
			return <Db>k__BackingField;
		}
		private set
		{
			<Db>k__BackingField = value;
		}
	}

	public ModMenu.MicState State
	{
		get
		{
			return <State>k__BackingField;
		}
		private set
		{
			<State>k__BackingField = value;
		}
	}

	public static bool Allowed => false;

	public static int Asks
	{
		get
		{
			return <Asks>k__BackingField;
		}
		private set
		{
			<Asks>k__BackingField = value;
		}
	}

	private Key TestKeyMapped => (Key)0;

	public static void AskOnce()
	{
	}

	private static void Forget()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	public void Restart()
	{
	}

	private void TryStartMic()
	{
	}

	private void StopMic()
	{
	}

	private void Update()
	{
	}

	private void OnDisable()
	{
	}

	private void OnApplicationFocus(bool focused)
	{
	}
}
public class MirrorSurface : MonoBehaviour
{
	public int textureSize;

	public int quest3TextureSize;

	public int quest2TextureSize;

	public int quest3FrameSkip;

	public int quest2FrameSkip;

	public int msaa;

	public int quest2Msaa;

	public float maxDistance;

	public LayerMask reflectionMask;

	public float farClip;

	public float clipOffset;

	public bool playersOnly;

	private static readonly int TexL;

	private static readonly int TexR;

	private static readonly int LookupL;

	private static readonly int LookupR;

	private static readonly List<XRDisplaySubsystem> displays;

	private static readonly List<Renderer> unseen;

	private static readonly List<Renderer> found;

	private static int solid;

	private Camera mirrorCam;

	private readonly RenderTexture[] targets;

	private readonly Matrix4x4[] views;

	private readonly Matrix4x4[] projections;

	private readonly Matrix4x4[] lookups;

	private readonly Plane[] planes;

	private MaterialPropertyBlock block;

	private Renderer glass;

	private int size;

	private int skip;

	private int frame;

	private int samples;

	private bool hooked;

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Init()
	{
	}

	private void BeforeRender()
	{
	}

	public void RenderFor(Camera viewer)
	{
	}

	private void HideUnseen(Vector3 normal)
	{
	}

	private void ShowUnseen()
	{
	}

	private bool Sees(Vector3 at, Vector3 normal)
	{
		return false;
	}

	private int Eyes(Camera viewer)
	{
		return 0;
	}

	private void Target(int e, Camera viewer)
	{
	}

	private static Matrix4x4 Reflection(Vector3 n, Vector3 point)
	{
		return default;
	}

	private static Vector4 CameraSpacePlane(Matrix4x4 view, Vector3 point, Vector3 normal)
	{
		return default;
	}

	private static Matrix4x4 Oblique(Matrix4x4 proj, Vector4 clipPlane)
	{
		return default;
	}

	public void Release()
	{
	}

	private static void Kill(UnityEngine.Object o)
	{
	}

	private void OnDestroy()
	{
	}
}
public class ModMenu : MonoBehaviour
{
	public enum MicState
	{
		// error: enumerator has no value
		Starting,
		// error: enumerator has no value
		NoPermission,
		// error: enumerator has no value
		NoDevice,
		// error: enumerator has no value
		StartFailed,
		// error: enumerator has no value
		Stalled,
		// error: enumerator has no value
		SilentInput,
		// error: enumerator has no value
		Running
	}

	private enum ModStep
	{
		// error: enumerator has no value
		Players,
		// error: enumerator has no value
		Action,
		// error: enumerator has no value
		Time,
		// error: enumerator has no value
		Reason,
		// error: enumerator has no value
		Confirm
	}

	public struct ModPlayer
	{
		public string name;

		public string account;

		public NetworkApe ape;
	}

	public enum Kind
	{
		// error: enumerator has no value
		Owner,
		// error: enumerator has no value
		Size,
		// error: enumerator has no value
		OP,
		// error: enumerator has no value
		SizeAndOP,
		// error: enumerator has no value
		Punch,
		// error: enumerator has no value
		Moderator
	}

	private class Item
	{
		public string label;

		public Func<bool> on;

		public Func<string> value;

		public Action press;

		public bool repeats;
	}

	private class Page
	{
		public string title;

		public readonly List<Item> items;
	}

	private class Hit
	{
		public RectTransform rt;

		public Image bg;

		public Text label;

		public Vector2 size;

		public Vector2 basePos;

		public Action act;

		public float pressT;

		public float hoverT;

		public bool hovered;
	}

	private class Row : Hit
	{
		public Item item;

		public Text value;

		public Text arrow;

		public Image track;

		public Image knob;

		public Image glow;

		public Image[] box;

		public Color offCol;

		public Color onCol;

		public float knobT;
	}

	private enum Place
	{
		// error: enumerator has no value
		Held,
		// error: enumerator has no value
		Palm,
		// error: enumerator has no value
		PalmFlipped,
		// error: enumerator has no value
		BackOfHand,
		// error: enumerator has no value
		BesideHand
	}

	private class Marker
	{
		public LineRenderer box;

		public TextMesh label;

		public CharacterController cc;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Comparison<ModPlayer> <>9__19_0;

		public static Action <>9__24_12;

		public static Action <>9__24_14;

		public static Action <>9__24_16;

		public static Action <>9__24_18;

		public static Func<bool> <>9__177_27;

		public static Func<bool> <>9__177_28;

		public static Action<bool> <>9__177_29;

		public static Func<bool> <>9__177_33;

		public static Func<bool> <>9__177_39;

		public static Action<bool> <>9__177_40;

		public static Func<string> <>9__177_41;

		public static Func<string> <>9__177_43;

		public static Func<string> <>9__177_45;

		public static Func<string> <>9__177_47;

		public static Func<string> <>9__177_49;

		public static Func<string> <>9__177_51;

		public static Func<string> <>9__177_53;

		public static Func<string> <>9__177_55;

		public static Func<bool> <>9__184_0;

		public static Action<bool> <>9__184_1;

		internal int <PlayersInRoom>b__19_0(ModPlayer x, ModPlayer y)
		{
			return 0;
		}

		internal void <ModGo>b__24_12()
		{
		}

		internal void <ModGo>b__24_14()
		{
		}

		internal void <ModGo>b__24_16()
		{
		}

		internal void <ModGo>b__24_18()
		{
		}

		internal bool <BuildPages>b__177_27()
		{
			return false;
		}

		internal bool <BuildPages>b__177_28()
		{
			return false;
		}

		internal void <BuildPages>b__177_29(bool on)
		{
		}

		internal bool <BuildPages>b__177_33()
		{
			return false;
		}

		internal bool <BuildPages>b__177_39()
		{
			return false;
		}

		internal void <BuildPages>b__177_40(bool on)
		{
		}

		internal string <BuildPages>b__177_41()
		{
			return null;
		}

		internal string <BuildPages>b__177_43()
		{
			return null;
		}

		internal string <BuildPages>b__177_45()
		{
			return null;
		}

		internal string <BuildPages>b__177_47()
		{
			return null;
		}

		internal string <BuildPages>b__177_49()
		{
			return null;
		}

		internal string <BuildPages>b__177_51()
		{
			return null;
		}

		internal string <BuildPages>b__177_53()
		{
			return null;
		}

		internal string <BuildPages>b__177_55()
		{
			return null;
		}

		internal bool <PunchItems>b__184_0()
		{
			return false;
		}

		internal void <PunchItems>b__184_1(bool on)
		{
		}
	}

	private sealed class <>c__DisplayClass177_0
	{
		public MonsterDirector.Entry entry;

		public ModMenu <>4__this;

		internal void <BuildPages>b__72()
		{
		}
	}

	private sealed class <>c__DisplayClass177_1
	{
		public int index;

		public MonsterDirector.Entry e;

		public ModMenu <>4__this;

		internal void <BuildPages>b__73()
		{
		}
	}

	private sealed class <>c__DisplayClass181_0
	{
		public ModMenu <>4__this;

		public bool sold;
	}

	private sealed class <>c__DisplayClass181_1
	{
		public float size;

		public string label;

		public <>c__DisplayClass181_0 CS$<>8__locals1;

		internal bool <SizeItems>b__0()
		{
			return false;
		}

		internal void <SizeItems>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass189_0
	{
		public Action<bool> set;

		public Func<bool> on;

		public string label;

		public ModMenu <>4__this;

		internal void <Toggle>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass211_0
	{
		public Row r;

		internal void <MakeSimpleRow>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass216_0
	{
		public Row r;

		internal void <MakeRow>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass24_0
	{
		public int per;

		public ModMenu <>4__this;

		internal void <ModGo>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass24_1
	{
		public ModPlayer who;

		public <>c__DisplayClass24_0 CS$<>8__locals1;

		internal void <ModGo>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass24_2
	{
		public int m;

		public ModMenu <>4__this;

		internal void <ModGo>b__7()
		{
		}
	}

	private sealed class <>c__DisplayClass24_3
	{
		public string r;

		public ModMenu <>4__this;

		internal void <ModGo>b__9()
		{
		}
	}

	private sealed class <>c__DisplayClass26_0
	{
		public ModMenu <>4__this;

		public string what;

		public ModPlayer who;

		public int minutes;

		internal void <ModSendNow>b__0(bool done, string said)
		{
		}
	}

	private sealed class <Fireworks>d__319 : !!0, !0, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public ModMenu <>4__this;

		private Vector3 <from>5__2;

		private int <i>5__3;

		private Vector3 <start>5__4;

		private Vector3 <top>5__5;

		private GameObject <trail>5__6;

		private float <t>5__7;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Fireworks>d__319(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public const string ModeratorsTitle = null;

	public static readonly (string, int)[] ModTimes;

	public const int ModBanMinutes = default(int);

	public static readonly string[] ModReasons;

	public static Func<List<ModPlayer>> ModPlayersNow;

	public static Action<string, string, int, string, string, Action<bool, string>> ModSend;

	private ModStep modStep;

	private ModPlayer modWho;

	private string modWhat;

	private string modWhy;

	private string modListed;

	private string modRoom;

	private string modRoomCode;

	private int modMinutes;

	private int modFrom;

	private bool modSending;

	private float modListAt;

	private static Kind making;

	private bool leaving;

	private bool wasOff;

	private NetworkBootstrap.Lobby? game;

	public Kind kind;

	public Transform stand;

	public float standWidth;

	public float standReach;

	public float fingerLength;

	public float pressReach;

	public float pressThrough;

	public float pressCooldown;

	public AudioClip click;

	public float boostMultiplier;

	public float boostMaxJump;

	public float superJump;

	public float superMaxJump;

	public float lowGravity;

	public float longArmReach;

	public float longArmStretch;

	public float platformSize;

	public float spawnMin;

	public float spawnMax;

	public Color fullbrightAmbient;

	public Color monsterColour;

	public Color playerColour;

	private const int PerPage = default(int);

	private const float BaseW = default(float);

	private const float Pad = default(float);

	private const float HeaderH = default(float);

	private const float TabsH = default(float);

	private const float DotsH = default(float);

	private const float RowH = default(float);

	private const float RowGap = default(float);

	private const float FootH = default(float);

	private float W;

	private static readonly float FullH;

	private float H;

	private const float SimpleTitleH = default(float);

	private const float SimpleWhereH = default(float);

	private const float SimpleRowH = default(float);

	private const float SimpleRowGap = default(float);

	private const float SimpleFootH = default(float);

	private const float OpW = default(float);

	private const float OpColGap = default(float);

	private static readonly Color OpLitBand;

	public const float OpPulse = default(float);

	public static readonly Color OpGlow;

	public static readonly Color OpGlow2;

	private static readonly Color SimpleOff;

	private static readonly Color SimpleOn;

	private static readonly Color SimpleBox;

	private static readonly Color SimpleBoxOn;

	private static readonly Color SimpleWhere;

	private ModMenu host;

	private bool extra;

	private static ModMenu makingHost;

	private readonly List<Item> simpleItems;

	private bool opLook;

	private bool showSize;

	private bool swapping;

	private Outline titleRim;

	private Image frameDots;

	private Image wash;

	private Sprite dotsSprite;

	private Hit swapKey;

	private Sprite backSprite;

	private Font titleFont;

	private Font bodyFont;

	private Sprite square;

	private Color Accent;

	private Color AccentHot;

	private static readonly Color KnobOff;

	private static readonly Color TextDim;

	private static readonly Color DotOff;

	private static readonly Quaternion AimFromGrip;

	private const int SpawnMask = default(int);

	private readonly List<Page> pages;

	private readonly List<Row> rows;

	private readonly List<Image> dots;

	private Hit prev;

	private Hit next;

	private int page;

	private Canvas canvas;

	private Transform root;

	private Text pageText;

	private Text countText;

	private Text footText;

	private Transform cursor;

	private Font font;

	private Sprite rounded;

	private Sprite circle;

	private Sprite soft;

	private Material unlitMat;

	private AudioSource sound;

	private bool shown;

	private bool closing;

	private float anim;

	private float closeAt;

	private float slide;

	private int slideDir;

	private Hit lastTouched;

	private float nextPress;

	private string toast;

	private float toastUntil;

	private Transform apeTip;

	private GorillaLocomotion.Player gt;

	private Rigidbody body;

	private Vector3 spawnPos;

	private Quaternion spawnRot;

	private static readonly string[] PlaceNames;

	private Place place;

	private float sizeM;

	private float upM;

	private float outM;

	private float turnDeg;

	private float flySpeed;

	private const string Prefs = null;

	private const float FitM = default(float);

	private const float OpFit = default(float);

	public static readonly float[] SoldSizes;

	private static readonly (string, float)[] OwnerSizes;

	private const float PunchW = default(float);

	private Renderer[] hiddenToy;

	public const float HeldOut = default(float);

	public const float HeldAlong = default(float);

	public const float HeldUp = default(float);

	private static readonly List<ModMenu> rowBoards;

	private const float RepeatAfter = default(float);

	private const float RepeatEvery = default(float);

	private float nextRepeat;

	private Hit clicked;

	private bool fly;

	private bool fastFly;

	private bool speed;

	private bool superJumpOn;

	private bool longArms;

	private bool hover;

	private bool noclip;

	private bool floating;

	private bool savedUseGravity;

	private float baseJump;

	private float baseMaxJump;

	private float savedArmLength;

	private Vector3 savedLeftOffset;

	private Vector3 savedRightOffset;

	private LayerMask savedLayers;

	private readonly List<Collider> offColliders;

	private bool hadLongArms;

	private bool hadNoclip;

	private const float CeilingFar = default(float);

	private int gravityMode;

	private int gravityNow;

	private Vector3 savedGravity;

	private Vector3? checkpoint;

	private int playerCursor;

	private bool platforms;

	private Material platformMat;

	private Transform platL;

	private Transform platR;

	private readonly List<GameObject> dropped;

	private const int ItemsAtMost = default(int);

	private readonly Dictionary<Animator, float> frozenAnims;

	private bool fullbright;

	private AmbientMode savedAmbientMode;

	private Color savedSky;

	private Color savedEquator;

	private Color savedGround;

	private bool savedFog;

	private Light savedSun;

	private Light lamp;

	private readonly List<GillaAtmosphere> stilled;

	private bool monsterEsp;

	private bool playerEsp;

	private bool tracers;

	private Material espMat;

	private readonly Dictionary<UnityEngine.Object, Marker> markers;

	private readonly Dictionary<UnityEngine.Object, LineRenderer> lines;

	private readonly List<UnityEngine.Object> gone;

	private readonly HashSet<UnityEngine.Object> seen;

	private readonly Vector3[] corners;

	private bool Simple => false;

	public bool IsExtraBoard => false;

	private bool OwnersSide => false;

	private float RigScale => 0f;

	private bool Free => false;

	private bool Owners => false;

	private static NetworkBootstrap Net => null;

	private static List<ModPlayer> PlayersInRoom()
	{
		return null;
	}

	private void ModeratorPage()
	{
	}

	private void ModOpened()
	{
	}

	private void ModTick()
	{
	}

	private static string Listed(List<ModPlayer> players)
	{
		return null;
	}

	private void ModGo(ModStep step)
	{
	}

	private void KickFromLobby()
	{
	}

	private void ModSendNow()
	{
	}

	private static string TimeLabel(int minutes)
	{
		return null;
	}

	private string ModFoot()
	{
		return null;
	}

	private static void Boot()
	{
	}

	private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	public static void AttachIfOwner()
	{
	}

	private void Leave()
	{
	}

	private static void NormalSize()
	{
	}

	private static Color Grey(int v)
	{
		return default;
	}

	private void LoadPlacement()
	{
	}

	private void SavePlacement()
	{
	}

	private void Awake()
	{
	}

	private void SetLook()
	{
	}

	private void Start()
	{
	}

	private static AudioClip BorrowClick()
	{
		return null;
	}

	private static Transform BorrowFingertip()
	{
		return null;
	}

	private void OnDisable()
	{
	}

	private void Hide()
	{
	}

	private void OnDestroy()
	{
	}

	private void BuildPages()
	{
	}

	private void SizePage()
	{
	}

	private Page SizeItems(bool sold)
	{
		return null;
	}

	private void OpPage()
	{
	}

	private Page OpItems()
	{
		return null;
	}

	private Page PunchItems()
	{
		return null;
	}

	private static string Label(MonsterDirector.Entry e)
	{
		return null;
	}

	private static string Cm(float m)
	{
		return null;
	}

	private static float Cycle(float v, float min, float max, float step)
	{
		return 0f;
	}

	private Page AddPage(string title)
	{
		return null;
	}

	private void Toggle(Page p, string label, Func<bool> on, Action<bool> set)
	{
	}

	private void Action(Page p, string label, Action press, Func<string> value = null)
	{
	}

	private void Held(Page p, string label, Action press)
	{
	}

	private static void Setting(Page p, string label, Func<string> value, Action press)
	{
	}

	private static string Clean(string label)
	{
		return null;
	}

	private void Toast(string text)
	{
	}

	private void BuildBoard()
	{
	}

	private void MakeCanvas()
	{
	}

	private void PointLetters(Font f)
	{
	}

	private void BuildSimpleBoard()
	{
	}

	private Text SimpleTop(string name, bool dots = default(bool))
	{
		return null;
	}

	private void BuildSizeBoard(List<Item> sizes)
	{
	}

	private void BuildPunchBoard(List<Item> items)
	{
	}

	private void BuildOpBoard(List<Item> mods)
	{
	}

	private void SimpleFoot()
	{
	}

	private static float OpPulseNow()
	{
		return 0f;
	}

	private static Color OpColourNow()
	{
		return default;
	}

	private static Sprite MakeSimpleBack(int w, int h, bool dots = default(bool))
	{
		return null;
	}

	private static Sprite MakeFrameDots(int w, int h)
	{
		return null;
	}

	private void HiddenParts(Row r)
	{
	}

	private Image[] Lines(string name, Vector2 at, Vector2 size, float t, float past, Color colour, Transform parent)
	{
		return null;
	}

	private Row MakeSimpleRow(int i, Vector2 at, Vector2 size, int words)
	{
		return null;
	}

	private Hit MakeSwapKey(string label)
	{
		return null;
	}

	private void SwapBoard()
	{
	}

	private void Rebuild()
	{
	}

	private void MakeCursor()
	{
	}

	private Row MakeRow(int i, Vector2 at)
	{
		return null;
	}

	private Hit MakeHit(string name, Vector2 at, Vector2 size, string label, Action act)
	{
		return null;
	}

	private Image Img(string name, Sprite sprite, Color colour, Vector2 at, Vector2 size, Image.Type type, Transform parent = null)
	{
		return null;
	}

	private Text Txt(string name, string text, Vector2 at, Vector2 size, int fontSize, Color colour, TextAnchor anchor, FontStyle style, Transform parent = null)
	{
		return null;
	}

	private static Sprite MakeRounded(int size, float radius, float feather, bool point = default(bool))
	{
		return null;
	}

	private void Turn(int dir)
	{
	}

	private void ShowPage()
	{
	}

	private void Update()
	{
	}

	private void HideToy(bool hide)
	{
	}

	private void LateUpdate()
	{
	}

	private bool Near()
	{
		return false;
	}

	private static bool MenuButton()
	{
		return false;
	}

	private static bool FlyButton()
	{
		return false;
	}

	private static float Grip(XRNode node)
	{
		return 0f;
	}

	private Transform Head()
	{
		return null;
	}

	private Vector3 LeftHand()
	{
		return default;
	}

	private Transform PalmHand()
	{
		return null;
	}

	private Vector3 RightHand()
	{
		return default;
	}

	private void Place3D()
	{
	}

	private float RowOffset(float rig)
	{
		return 0f;
	}

	private static int RowSpot(Kind k)
	{
		return 0;
	}

	private float WidthM()
	{
		return 0f;
	}

	private static float EaseOutBack(float x)
	{
		return 0f;
	}

	private void Animate()
	{
	}

	private static void Step(Hit h, Color baseCol, float dt)
	{
	}

	private Vector3 Fingertip()
	{
		return default;
	}

	private IEnumerable<Hit> Pressable()
	{
		return null;
	}

	private Hit Touching()
	{
		return null;
	}

	private void Presses()
	{
	}

	private void Repeats(Hit h)
	{
	}

	private void Press(Hit h, bool byHand)
	{
	}

	private void Mods(float dt)
	{
	}

	private void RigChanging()
	{
	}

	private void RigChanged()
	{
	}

	private void SetFloating(bool on)
	{
	}

	private void ApplyJump()
	{
	}

	private void SetLongArms(bool on)
	{
	}

	private void SetNoclip(bool on)
	{
	}

	private void SetGravity(int mode)
	{
	}

	private void ApplyGravity()
	{
	}

	private bool MoveBy(Vector3 delta)
	{
		return false;
	}

	private void TeleportToSpawn()
	{
	}

	private void TeleportForward()
	{
	}

	private void SetCheckpoint()
	{
	}

	private void GoToCheckpoint()
	{
	}

	private void TeleportToPlayer()
	{
	}

	private void SetPlatforms(bool on)
	{
	}

	private void Platforms()
	{
	}

	private void Hold(ref Transform plat, bool held, Vector3 hand)
	{
	}

	private static void KillPlatform(ref Transform plat)
	{
	}

	private void DropPlatform()
	{
	}

	private void ClearPlatforms()
	{
	}

	private GameObject Slab(string name, Vector3 at, Vector3 size)
	{
		return null;
	}

	private void Confetti()
	{
	}

	private void SpawnItem(GameObject thing, string says)
	{
	}

	private void SpawnDummy()
	{
	}

	public static GillaDummy PutDummy(Transform head, Vector3 otherwise, Action<string> say)
	{
		return null;
	}

	private void ClearDummies()
	{
	}

	private IEnumerator Fireworks()
	{
		return null;
	}

	private static Material ParticleMat()
	{
		return null;
	}

	private static void Burst(Vector3 at, int count, float speed, float size, float life, float gravity)
	{
	}

	private static GameObject Emitter(Vector3 at, float rate, float size, float life)
	{
		return null;
	}

	private void SetFreeze(bool on)
	{
	}

	private void FreezeAnimators()
	{
	}

	private void KillAllMonsters()
	{
	}

	private void SpawnMonster(MonsterDirector.Entry e)
	{
	}

	private bool Spot(GameObject prefab, out Vector3 feet, out Quaternion facing)
	{
		feet = default;
		facing = default;
		return false;
	}

	private void BecomeMonster(int index, string name)
	{
	}

	private void Give(int coins, int bolts, int xp)
	{
	}

	private void HealArms()
	{
	}

	private void Join(NetworkBootstrap.Lobby? kind, string code)
	{
	}

	private void Rejoin()
	{
	}

	private void OpenAllDoors()
	{
	}

	private void SetFullbright(bool on)
	{
	}

	private Material EspMat()
	{
		return null;
	}

	private void UpdateEsp()
	{
	}

	private void DrawMarker(Marker m, Bounds box, Transform head, string name)
	{
	}

	private Marker MakeMarker(string name, Color colour, CharacterController cc)
	{
		return null;
	}

	private static void DestroyMarker(Marker m)
	{
	}

	private void ClearMarkers(bool monsters)
	{
	}

	private void UpdateTracers()
	{
	}

	private void Line(UnityEngine.Object key, Vector3 from, Vector3 to, Color colour)
	{
	}

	private void ClearTracers()
	{
	}

	private void OpModsOff()
	{
	}

	private void AllMods(bool on)
	{
	}

	private void AllOff()
	{
	}

	private void <ModGo>b__24_2()
	{
	}

	private void <ModGo>b__24_3()
	{
	}

	private void <ModGo>b__24_4()
	{
	}

	private void <ModGo>b__24_5()
	{
	}

	private void <ModGo>b__24_6()
	{
	}

	private void <ModGo>b__24_8()
	{
	}

	private void <ModGo>b__24_10()
	{
	}

	private string <ModGo>b__24_11()
	{
		return null;
	}

	private string <ModGo>b__24_13()
	{
		return null;
	}

	private string <ModGo>b__24_15()
	{
		return null;
	}

	private string <ModGo>b__24_17()
	{
		return null;
	}

	private void <ModGo>b__24_19()
	{
	}

	private bool <BuildPages>b__177_0()
	{
		return false;
	}

	private void <BuildPages>b__177_1(bool on)
	{
	}

	private bool <BuildPages>b__177_2()
	{
		return false;
	}

	private void <BuildPages>b__177_3(bool on)
	{
	}

	private bool <BuildPages>b__177_4()
	{
		return false;
	}

	private void <BuildPages>b__177_5(bool on)
	{
	}

	private bool <BuildPages>b__177_6()
	{
		return false;
	}

	private void <BuildPages>b__177_7(bool on)
	{
	}

	private bool <BuildPages>b__177_8()
	{
		return false;
	}

	private bool <BuildPages>b__177_9()
	{
		return false;
	}

	private void <BuildPages>b__177_10(bool on)
	{
	}

	private bool <BuildPages>b__177_11()
	{
		return false;
	}

	private bool <BuildPages>b__177_12()
	{
		return false;
	}

	private void <BuildPages>b__177_13(bool on)
	{
	}

	private bool <BuildPages>b__177_14()
	{
		return false;
	}

	private void <BuildPages>b__177_15(bool on)
	{
	}

	private bool <BuildPages>b__177_16()
	{
		return false;
	}

	private void <BuildPages>b__177_17(bool on)
	{
	}

	private string <BuildPages>b__177_18()
	{
		return null;
	}

	private bool <BuildPages>b__177_19()
	{
		return false;
	}

	private string <BuildPages>b__177_20()
	{
		return null;
	}

	private void <BuildPages>b__177_21()
	{
	}

	private void <BuildPages>b__177_22()
	{
	}

	private void <BuildPages>b__177_23()
	{
	}

	private void <BuildPages>b__177_24()
	{
	}

	private void <BuildPages>b__177_25()
	{
	}

	private bool <BuildPages>b__177_26()
	{
		return false;
	}

	private bool <BuildPages>b__177_30()
	{
		return false;
	}

	private void <BuildPages>b__177_31(bool on)
	{
	}

	private void <BuildPages>b__177_32()
	{
	}

	private void <BuildPages>b__177_34(bool on)
	{
	}

	private bool <BuildPages>b__177_35()
	{
		return false;
	}

	private void <BuildPages>b__177_36(bool on)
	{
	}

	private bool <BuildPages>b__177_37()
	{
		return false;
	}

	private void <BuildPages>b__177_38(bool on)
	{
	}

	private void <BuildPages>b__177_42()
	{
	}

	private void <BuildPages>b__177_44()
	{
	}

	private void <BuildPages>b__177_46()
	{
	}

	private void <BuildPages>b__177_48()
	{
	}

	private void <BuildPages>b__177_50()
	{
	}

	private void <BuildPages>b__177_52()
	{
	}

	private void <BuildPages>b__177_54()
	{
	}

	private void <BuildPages>b__177_56()
	{
	}

	private void <BuildPages>b__177_57()
	{
	}

	private void <BuildPages>b__177_58()
	{
	}

	private string <BuildPages>b__177_59()
	{
		return null;
	}

	private void <BuildPages>b__177_60()
	{
	}

	private string <BuildPages>b__177_61()
	{
		return null;
	}

	private void <BuildPages>b__177_62()
	{
	}

	private string <BuildPages>b__177_63()
	{
		return null;
	}

	private void <BuildPages>b__177_64()
	{
	}

	private string <BuildPages>b__177_65()
	{
		return null;
	}

	private void <BuildPages>b__177_66()
	{
	}

	private string <BuildPages>b__177_67()
	{
		return null;
	}

	private void <BuildPages>b__177_68()
	{
	}

	private string <BuildPages>b__177_69()
	{
		return null;
	}

	private void <BuildPages>b__177_70()
	{
	}

	private void <BuildPages>b__177_71()
	{
	}

	private bool <OpItems>b__183_0()
	{
		return false;
	}

	private void <OpItems>b__183_1(bool on)
	{
	}

	private bool <OpItems>b__183_2()
	{
		return false;
	}

	private void <OpItems>b__183_3(bool on)
	{
	}

	private bool <OpItems>b__183_4()
	{
		return false;
	}

	private void <OpItems>b__183_5(bool on)
	{
	}

	private bool <OpItems>b__183_6()
	{
		return false;
	}

	private void <OpItems>b__183_7(bool on)
	{
	}

	private bool <OpItems>b__183_8()
	{
		return false;
	}

	private bool <OpItems>b__183_9()
	{
		return false;
	}

	private bool <OpItems>b__183_10()
	{
		return false;
	}

	private void <OpItems>b__183_11(bool on)
	{
	}

	private bool <OpItems>b__183_12()
	{
		return false;
	}

	private void <OpItems>b__183_13(bool on)
	{
	}

	private bool <OpItems>b__183_14()
	{
		return false;
	}

	private void <OpItems>b__183_15(bool on)
	{
	}

	private bool <OpItems>b__183_16()
	{
		return false;
	}

	private void <OpItems>b__183_17(bool on)
	{
	}

	private void <BuildBoard>b__195_0()
	{
	}

	private void <BuildBoard>b__195_1()
	{
	}

	private void <MakeSwapKey>b__212_0()
	{
	}
}
public static class ModMenuAccess
{
	public const string Item = null;

	public const string SizeItem = null;

	public const string OpItem = null;

	public const string PunchItem = null;

	public const string ModeratorItem = null;

	public static readonly string[] OwnerNames;

	private static string <MetaUserName>k__BackingField;

	private static bool <Granted>k__BackingField;

	private static bool <HasSize>k__BackingField;

	private static bool <HasOp>k__BackingField;

	private static bool <HasPunch>k__BackingField;

	private static bool <HasModerator>k__BackingField;

	private static string hand;

	private const string OwnerEquipKey = null;

	private const string EquipKey = null;

	public static string MetaUserName
	{
		get
		{
			return <MetaUserName>k__BackingField;
		}
		set
		{
			<MetaUserName>k__BackingField = value;
		}
	}

	public static bool Granted
	{
		get
		{
			return <Granted>k__BackingField;
		}
		private set
		{
			<Granted>k__BackingField = value;
		}
	}

	public static bool HasSize
	{
		get
		{
			return <HasSize>k__BackingField;
		}
		private set
		{
			<HasSize>k__BackingField = value;
		}
	}

	public static bool HasOp
	{
		get
		{
			return <HasOp>k__BackingField;
		}
		private set
		{
			<HasOp>k__BackingField = value;
		}
	}

	public static bool HasPunch
	{
		get
		{
			return <HasPunch>k__BackingField;
		}
		private set
		{
			<HasPunch>k__BackingField = value;
		}
	}

	public static bool HasModerator
	{
		get
		{
			return <HasModerator>k__BackingField;
		}
		private set
		{
			<HasModerator>k__BackingField = value;
		}
	}

	public static bool IsModerator => false;

	public static bool IsOwner => false;

	public static bool IsRealOwner => false;

	public static ModMenu.Kind? Menu => null;

	private static bool OwnerHere => false;

	private static bool SizeHere => false;

	private static bool OpHere => false;

	private static bool PunchHere => false;

	private static bool ModeratorHere => false;

	public static bool HasOwnerMenu => false;

	public static bool OwnerHasOp => false;

	public static bool OwnerHasSize => false;

	public static bool OwnerHasPunch => false;

	public static bool MenuWorksHere => false;

	public static ModMenu.Kind? KindOf(string item)
	{
		return null;
	}

	public static string ItemOf(string sku)
	{
		return null;
	}

	private static string BoughtOn()
	{
		return null;
	}

	public static bool SideBoard(ModMenu.Kind kind)
	{
		return false;
	}

	public static string ItemFor(ModMenu.Kind kind)
	{
		return null;
	}

	private static bool Here(string item)
	{
		return false;
	}

	public static bool OwnerEquipped(string item)
	{
		return false;
	}

	public static void SetOwnerEquipped(string item, bool on)
	{
	}

	public static bool OwnerHas(ModMenu.Kind kind)
	{
		return false;
	}

	public static bool Worn(string item)
	{
		return false;
	}

	public static void SetWorn(string item, bool on)
	{
	}

	public static bool Equipped(string item)
	{
		return false;
	}

	public static void SetEquipped(string item, bool on)
	{
	}

	public static bool OffHere(ModMenu.Kind kind)
	{
		return false;
	}

	public static bool Owns(string item)
	{
		return false;
	}

	public static void Adopt(string[] owned)
	{
	}

	private static bool Has(string[] owned, string item)
	{
		return false;
	}

	private static bool IsOwnerName(string name)
	{
		return false;
	}

	private static void Forget()
	{
	}

	private static void Report()
	{
	}
}
public class BecomeMonsterButton : MonoBehaviour
{
	public int monster;

	public Transform[] hands;

	public float radius;

	private float cooldown;

	private Vector3 baseScale;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Click()
	{
	}

	private void Press()
	{
	}
}
public class GillaSplashMonster : NetworkBehaviour
{
	public const byte Prowl = default(byte);

	public const byte Hear = default(byte);

	public const byte Rush = default(byte);

	public const byte Search = default(byte);

	public const byte Kill = default(byte);

	public MonsterBrain brain;

	public float prowlSpeed;

	public float rushSpeed;

	public float accel;

	public float fasterEachRound;

	public float hearSeconds;

	public float searchSeconds;

	public float switchShare;

	public float switchNear;

	public float lostAfter;

	public float reach;

	public float prowlBack;

	public Transform prowlMark;

	public float rushSink;

	public AudioClip[] hearSounds;

	public AudioClip[] surgeSounds;

	private byte _NetState;

	private float _NetSpeed;

	private float _NetPace;

	private float _NetSink;

	private Vector3 _NetLook;

	private float _NetLookWeight;

	private int _NetKills;

	private PlayerRef _NetVictim;

	private byte _NetPool;

	public static readonly List<GillaSplashMonster> All;

	private byte state;

	private int poolIndex;

	private int kills;

	private int seenKills;

	private PlayerRef victim;

	private float stateT;

	private float speed;

	private float animSpeed;

	private float pace;

	private float sink;

	private float lookWeight;

	private float wait;

	private float yawVel;

	private float repathAt;

	private float nextWake;

	private float surgeAt;

	private Vector3 target;

	private Vector3 look;

	private PlayerRef quarry;

	private float quarryHeard;

	private float followAt;

	private float heardTime;

	private Vector3 heardAt;

	private PlayerRef heardFrom;

	private readonly List<Vector3> path;

	private GillaSplashPool pool;

	private Transform model;

	private Vector3 modelRest;

	private Vector3 lastPos;

	private float killSeconds;

	private const float SplashBudget = default(float);

	private const float SplashReach = default(float);

	private byte NetState
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private float NetSpeed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float NetPace
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float NetSink
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private Vector3 NetLook
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float NetLookWeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private int NetKills
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private PlayerRef NetVictim
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public byte NetPool
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool Live => false;

	private bool Authority => false;

	public byte State => 0;

	public int PoolIndex
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool Hunting => false;

	public Vector3 Mouth => default;

	public Vector3 Mark => default;

	public float RoundPace => 0f;

	private GillaSplashPool Pool => null;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public override void Spawned()
	{
	}

	public void Splash(Vector3 at, float strength, bool loud)
	{
	}

	private void RPC_Splash(Vector3 at, float strength, NetworkBool loud, RpcInfo info = default(RpcInfo))
	{
	}

	private bool Believable(PlayerRef from, Vector3 at, ref float strength)
	{
		return false;
	}

	private void Splashed(Vector3 at, float strength, bool loud, PlayerRef from)
	{
	}

	private void Heard(Vector3 at, PlayerRef from, bool loud)
	{
	}

	private void After(Vector3 at, PlayerRef from)
	{
	}

	private bool QuarryAt(GillaSplashPool p, out Vector3 at)
	{
		at = default;
		return false;
	}

	public void Catch()
	{
	}

	private static Transform Sent()
	{
		return null;
	}

	private void RPC_Caught(RpcInfo info = default(RpcInfo))
	{
	}

	private void StartKill(PlayerRef who)
	{
	}

	private void Begin(byte s)
	{
	}

	private void Update()
	{
	}

	private void Think(float dt)
	{
	}

	private void Face(Vector3 at, float dt)
	{
	}

	private Vector3 Floor(Vector3 p)
	{
		return default;
	}

	private static Vector3 Flat(Vector3 v)
	{
		return default;
	}

	private void Screech()
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	public override void Render()
	{
	}

	private void Show(float dt)
	{
	}

	private bool <get_Pool>b__110_0(GillaSplashPool p)
	{
		return false;
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Splash@Invoker3783123414([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Caught@Invoker3532389391([In] ref RpcInvokeContext context)
	{
	}
}
public class MonsterAnimEvents : MonoBehaviour
{
	public MonsterBrain brain;

	public AudioClip[] footsteps;

	public float footstepVolume;

	public float footstepPitch;

	public float stepPitchLow;

	public float stepPitchHigh;

	public float footstepRange;

	public AudioClip[] grabSounds;

	public AudioClip[] jumpscareSounds;

	public float jumpscareVolume;

	public bool screamOnCue;

	public AudioClip[] biteSounds;

	public AudioClip[] stabSounds;

	public AudioClip[] landSounds;

	public AudioClip[] clawSounds;

	public AudioClip[] bangSounds;

	public AudioClip[] tearSounds;

	[NonSerialized]
	public bool stepsByHand;

	private float lastStep;

	private float lastStepPitch;

	private static AnimationCurve farFall;

	private static AnimationCurve farWet;

	private static AudioListener ears;

	internal const int Walls = default(int);

	public const float ScreamVolume = default(float);

	private bool KillingYou => false;

	public void Footstep(AnimationEvent e)
	{
	}

	public void Stomp(Vector3 at, float hard)
	{
	}

	private void Step(Vector3 at, float volume)
	{
	}

	private bool Muffled(Vector3 at)
	{
		return false;
	}

	public void KillGrab()
	{
	}

	public void KillScream()
	{
	}

	public void KillBite()
	{
	}

	public void KillBlink()
	{
	}

	public void KillGrind()
	{
	}

	public void KillTwist()
	{
	}

	public void KillNip()
	{
	}

	public void KillStab()
	{
	}

	public void KillTear()
	{
	}

	public void KillThrow()
	{
	}

	public void KillLand()
	{
	}

	public void PryScrape()
	{
	}

	public void PryBang()
	{
	}

	private AudioSource Play(AudioClip[] clips, float volume, float pitch, float range)
	{
		return null;
	}

	private void Buzz(XRNode node, float amp, float seconds)
	{
	}
}
public class MonsterAvatar : MonoBehaviour
{
	private sealed class <Pressable>d__249 : !!1, !!0, !!1, !!0, !!1
	{
		private int <>1__state;

		private ModMenu.Hit <>2__current;

		private int <>l__initialThreadId;

		public ModMenu <>4__this;

		private Enumerator<, > <>7__wrap1;

		private ModMenu.Hit System.Collections.Generic.IEnumerator<ModMenu.Hit>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Pressable>d__249(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}

		private IEnumerator<ModMenu.Hit> System.Collections.Generic.IEnumerable<ModMenu.Hit>.GetEnumerator()
		{
			return null;
		}

		private IEnumerator System.Collections.IEnumerable.GetEnumerator()
		{
			return null;
		}
	}

	internal sealed class Swing
	{
		public float round;

		public bool known;
	}

	public Transform head;

	public Transform leftHand;

	public Transform rightHand;

	public Transform leftAim;

	public Transform rightAim;

	public HandPoser fingerSourceL;

	public HandPoser fingerSourceR;

	public MonsterDirector.Entry entry;

	public bool firstPerson;

	public float sizeBy;

	private float <EyeHeightNow>k__BackingField;

	private string <HeadStands>k__BackingField;

	private Animator anim;

	private MonsterAnimEvents events;

	private readonly bool[] onFloor;

	private readonly Vector3[] handWas;

	private readonly float[] handSpeed;

	private readonly float[] offFloor;

	private readonly float[] stompIn;

	private bool handsKnown;

	private Transform model;

	private Transform root;

	private Transform skull;

	private Transform neck;

	private Transform upL;

	private Transform loL;

	private Transform endL;

	private Transform upR;

	private Transform loR;

	private Transform endR;

	private Transform i1L;

	private Transform p1L;

	private Transform i1R;

	private Transform p1R;

	private Transform eyeL;

	private Transform eyeR;

	private Transform gripL;

	private Transform gripR;

	private float risen;

	private float risenSpeed;

	private float floorWas;

	private float floorShift;

	private float floorShiftSpeed;

	private bool floorKnown;

	private bool floorWasHit;

	private HandPoser posL;

	private HandPoser posR;

	private Vector3 lastHead;

	private Vector3 alignLocal;

	private Vector3 restUpL;

	private Vector3 restLoL;

	private Vector3 restUpR;

	private Vector3 restLoR;

	private int axisUpL;

	private int axisLoL;

	private int axisUpR;

	private int axisLoR;

	private bool hinge;

	private bool polesKnown;

	private Vector3 alongUpL;

	private Vector3 hingeUpL;

	private Vector3 alongLoL;

	private Vector3 alongUpR;

	private Vector3 hingeUpR;

	private Vector3 alongLoR;

	private Vector3 poleL;

	private Vector3 poleR;

	private float straightL;

	private float straightR;

	private Quaternion restRelL;

	private Quaternion restRelR;

	private Quaternion handAtRestL;

	private Quaternion handAtRestR;

	private readonly Swing swingL;

	private readonly Swing swingR;

	private Transform twistL;

	private Transform twistR;

	private Quaternion twistRestL;

	private Quaternion twistRestR;

	private Quaternion handRestL;

	private Quaternion handRestR;

	private Vector3 twistAxisL;

	private Vector3 twistAxisR;

	private float twistAngleL;

	private float twistAngleR;

	private bool twistsKnown;

	private float speed;

	private float yaw;

	private float pace;

	private float running;

	private bool placed;

	private bool aligned;

	private Transform chest;

	private Quaternion[] neckBase;

	private Quaternion[] skullBase;

	private Quaternion neckShare;

	private Quaternion skullOnFace;

	private bool looking;

	private bool baseLater;

	private bool faceKnown;

	private bool mirrored;

	private bool turnedForMirror;

	private Quaternion neckUnturned;

	private Quaternion skullUnturned;

	private Quaternion neckTurned;

	private Quaternion skullTurned;

	private int lookFrames;

	private static readonly int SpeedId;

	private static readonly int PaceId;

	private const int Floor = default(int);

	private const float GripOut = default(float);

	private const float RiseTime = default(float);

	private const float RiseFastest = default(float);

	private const float FloorStep = default(float);

	private const float FloorTime = default(float);

	private const float FloorShiftMost = default(float);

	private const float TeleportFar = default(float);

	private const float FloorLooksFar = default(float);

	private const float StumpOverRoot = default(float);

	private const float NeckShare = default(float);

	private const float NeckEase = default(float);

	public static Action Stomped;

	private const float ElbowFollowsHand = default(float);

	private const float PoleEase = default(float);

	private const float MostBend = default(float);

	private const float LegsMostStretch = default(float);

	private const float StraightFrom = default(float);

	private const float StraightTo = default(float);

	private const float TwistShare = default(float);

	public float EyeHeightNow
	{
		get
		{
			return <EyeHeightNow>k__BackingField;
		}
		private set
		{
			<EyeHeightNow>k__BackingField = value;
		}
	}

	public string HeadStands
	{
		get
		{
			return <HeadStands>k__BackingField;
		}
		private set
		{
			<HeadStands>k__BackingField = value;
		}
	}

	public static MonsterAvatar Create(MonsterDirector.Entry entry, Transform parent, Transform head, Transform l, Transform r, bool firstPerson)
	{
		return null;
	}

	public Transform Grip(bool right)
	{
		return null;
	}

	public void CloseFingers(bool right, float k)
	{
	}

	public Vector3 FistFromHand(bool right)
	{
		return default;
	}

	public bool Hand(bool right, out Vector3 wrist, out Vector3 palm, out Vector3 knuckles)
	{
		wrist = default;
		palm = default;
		knuckles = default;
		return false;
	}

	private Transform GripOf(Transform hand, Transform index1, Transform pinkie1, Vector3 palm)
	{
		return null;
	}

	private Transform Bone(string n)
	{
		return null;
	}

	private HandPoser Poser(string side, XRNode node, Vector3 palm, bool remote)
	{
		return null;
	}

	private void LateUpdate()
	{
	}

	private float Propped(float wanted, float above, float floorY, float dt)
	{
		return 0f;
	}

	private float FloorEased(float floorY, bool hit, bool teleported, float dt)
	{
		return 0f;
	}

	private void Look(float dt)
	{
	}

	private void Mirrored(float dt)
	{
	}

	private void Face()
	{
	}

	private void Bases()
	{
	}

	private void Stomps(float dt)
	{
	}

	private void Steps(float walk, float run, float dt)
	{
	}

	private static void Copy(HandPoser from, HandPoser to)
	{
	}

	private static bool Turns(Transform index1, Transform pinkie1, Vector3 palmLocal)
	{
		return false;
	}

	private static Quaternion Turned(Transform hand, Transform index1, Transform pinkie1, Vector3 palmLocal, Quaternion aim, float palmSide)
	{
		return default;
	}

	private static Vector3 WristFor(Vector3 at, Transform hand, Transform index1, Transform pinkie1, Quaternion turned)
	{
		return default;
	}

	private static int Along(Transform bone, Transform child)
	{
		return 0;
	}

	private static Vector3 ScaleAlong(Vector3 scale, int axis, float s)
	{
		return default;
	}

	private static void Stretch(Transform up, Transform lo, Transform end, Vector3 target, Vector3 restUp, Vector3 restLo, int axisUp, int axisLo, float w, float straight = default(float), float most = default(float))
	{
	}

	private static bool TwistRest(Transform model, Transform lo, Transform twist, Transform end, out Quaternion twistRest, out Quaternion handRest, out Vector3 axis)
	{
		twistRest = default;
		handRest = default;
		axis = default;
		return false;
	}

	private static void Twist(Transform twist, Transform lo, Transform end, Quaternion twistRest, Quaternion handRest, Vector3 axis, ref float angle, bool known, float w)
	{
	}

	private void HingeRest()
	{
	}

	internal static bool HingeRestOf(Transform model, Transform body, Transform up, Transform lo, Transform end, out Vector3 alongUp, out Vector3 hingeUp, out Vector3 alongLo, out Quaternion restRel, out float straight, out Quaternion handRest)
	{
		alongUp = default;
		hingeUp = default;
		alongLo = default;
		restRel = default;
		straight = default;
		handRest = default;
		return false;
	}

	private static Vector3 ElbowPole(Vector3 side, Vector3 back, Quaternion aim)
	{
		return default;
	}

	internal static void HingeReach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 alongUp, Vector3 hingeUp, Vector3 alongLo, Quaternion restRel, Vector3 pole, float w, Quaternion handTo = default(Quaternion), Quaternion handRest = default(Quaternion), bool handTurns = default(bool), Swing swing = null)
	{
	}

	internal static void Reach(Transform up, Transform lo, Transform end, Vector3 target, Vector3 side, Vector3 back, float w)
	{
	}

	private HandPoser.Finger <Poser>g__Chain|125_0(string f, ref MonsterBrain.<>c__DisplayClass125_0 P_1)
	{
		return null;
	}

	internal static void <Bases>g__Add|142_0(ref Vector4 sum, Quaternion q)
	{
	}

	internal static Quaternion <Bases>g__Mean|142_1(Vector4 sum)
	{
		return default;
	}
}
public class MonsterBrain : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass125_0
	{
		public MonsterAvatar <>4__this;

		public string side;
	}

	public enum State
	{
		// error: enumerator has no value
		Wander,
		// error: enumerator has no value
		Notice,
		// error: enumerator has no value
		Chase,
		// error: enumerator has no value
		Search,
		// error: enumerator has no value
		Kill,
		// error: enumerator has no value
		Recover,
		// error: enumerator has no value
		Pry,
		// error: enumerator has no value
		Break
	}

	public Animator animator;

	public Transform grabSocket;

	public Transform face;

	public float clipWalkSpeed;

	public float clipRunSpeed;

	public float killSeconds;

	public MonsterNet net;

	public float walkSpeed;

	public float runSpeed;

	public float turnSpeed;

	public float gravity;

	public float sightRange;

	public float sightAngle;

	public float senseRange;

	public float loseRange;

	public float hearRange;

	public float hearThreshold;

	public float hearThroughWalls;

	public float trailSpacing;

	public float grabRange;

	private const float OnTopOf = default(float);

	private const float WaitForClaim = default(float);

	private const float ClaimSlack = default(float);

	private float reachedFor;

	public float reachBelow;

	public float reachAbove;

	public float wanderRadius;

	public float giveUpSeconds;

	public float walkAwaySeconds;

	public float recoverSeconds;

	public float killHoldAfterBite;

	public bool despawnAfterKill;

	public bool killLooksUp;

	public AudioClip chaseLoop;

	public float chaseLoopVolume;

	public float health;

	public float staggerSeconds;

	public float deadSeconds;

	public bool pries;

	public bool breaksDoors;

	public float breakSeconds;

	public float breakStand;

	public float pryStand;

	public float pryLiftSeconds;

	public float pryDoneSeconds;

	public float climbSpeed;

	public float climbPitch;

	public bool wallCrawler;

	public float lurkEvery;

	public float lurkHeight;

	public bool weeping;

	public float gazeAngle;

	public float gazeRange;

	private State <state>k__BackingField;

	private float <Health>k__BackingField;

	private bool <Dead>k__BackingField;

	private MonsterWounds <Hurt>k__BackingField;

	private float <SnareLeft>k__BackingField;

	private float <ClimbPitch>k__BackingField;

	private GillaDoor <PryDoor>k__BackingField;

	private bool <Prying>k__BackingField;

	private bool <Puppet>k__BackingField;

	private float <AnimSpeed>k__BackingField;

	private float <AnimPace>k__BackingField;

	private Vector3 <LookPoint>k__BackingField;

	private float <LookWeight>k__BackingField;

	public static readonly List<MonsterBrain> All;

	public static bool Frozen;

	public static bool IgnoreLocal;

	public static float TestVoice;

	private CharacterController cc;

	private Transform headBone;

	private Vector3 home;

	private Vector3 wanderTarget;

	private Vector3 stuckAt;

	private Vector3 pathGoal;

	private Vector3 lookWant;

	private Vector3 lastSeen;

	private readonly List<Vector3> trail;

	private readonly List<MonsterCatalog.Target> targets;

	private readonly Dictionary<PlayerRef, float> killedAt;

	private MonsterCatalog.Target prey;

	private bool hasPrey;

	private bool killLocal;

	private bool pathOk;

	private bool pathEnds;

	private float wait;

	private float vy;

	private float speed;

	private float stateT;

	private float unreachT;

	private float ignoreT;

	private float stuckT;

	private float repathAt;

	private float yawVel;

	private float gait;

	private float nextGlance;

	private float lookWeightWant;

	private NavMeshPath path;

	private NavMeshPath scratch;

	private int corner;

	private const int Solid = default(int);

	private static readonly int SpeedId;

	private static readonly int PaceId;

	private static readonly int KillId;

	private static readonly int PryId;

	private bool hasPry;

	private State pryFrom;

	private float pryT;

	private float doorCheckAt;

	private bool pryLifted;

	private Vector3 prySpot;

	private Vector3 pryToward;

	private MonsterClimb climb;

	private bool lurking;

	private int lurkPhase;

	private float lurkT;

	private float lurkHold;

	private float nextLurk;

	private Vector3 lurkFoot;

	private Vector3 lurkInto;

	private Vector3 lurkFrom;

	private Vector3 lurkLand;

	private int climbPhase;

	private float climbT;

	private Vector3 climbFoot;

	private Vector3 climbFrom;

	private Transform model;

	private Quaternion modelRest;

	private AudioSource voice;

	private static AudioListener ears;

	private static float earsLookedAt;

	private bool <Chasing>k__BackingField;

	public bool livesBelow;

	private bool asleep;

	private Renderer[] drawn;

	private readonly List<Renderer> drawnOn;

	private Vector3 shove;

	private Vector3 fallAxis;

	private float staggerT;

	private float deadT;

	private float snareT;

	private float stumbleAt;

	private Quaternion deadFrom;

	private Vector3 deadAt;

	private const float StumblesPast = default(float);

	private float noticeFor;

	private readonly Dictionary<(int, int), float> marked;

	private readonly List<(int, int)> unmark;

	private readonly Vector3[] parts;

	private const float FreeAfter = default(float);

	private static MicLevel localMic;

	private bool listening;

	private float listeningSince;

	private float stoodT;

	private Vector3 stoodAt;

	private const float ListenMost = default(float);

	private const float ListenAgain = default(float);

	private const float StoodMost = default(float);

	private float hearAt;

	private float searchFor;

	private readonly Dictionary<Transform, (float, bool, float)> ways;

	private float easiestAt;

	private const float EasiestEvery = default(float);

	private const float EasiestBy = default(float);

	private float breakT;

	public State state
	{
		get
		{
			return <state>k__BackingField;
		}
		private set
		{
			<state>k__BackingField = value;
		}
	}

	public float Health
	{
		get
		{
			return <Health>k__BackingField;
		}
		private set
		{
			<Health>k__BackingField = value;
		}
	}

	public bool Dead
	{
		get
		{
			return <Dead>k__BackingField;
		}
		private set
		{
			<Dead>k__BackingField = value;
		}
	}

	public MonsterWounds Hurt
	{
		get
		{
			return <Hurt>k__BackingField;
		}
		private set
		{
			<Hurt>k__BackingField = value;
		}
	}

	public float SnareLeft
	{
		get
		{
			return <SnareLeft>k__BackingField;
		}
		private set
		{
			<SnareLeft>k__BackingField = value;
		}
	}

	public Vector3 Middle => default;

	public bool Climbing => false;

	public float ClimbPitch
	{
		get
		{
			return <ClimbPitch>k__BackingField;
		}
		private set
		{
			<ClimbPitch>k__BackingField = value;
		}
	}

	public GillaDoor PryDoor
	{
		get
		{
			return <PryDoor>k__BackingField;
		}
		private set
		{
			<PryDoor>k__BackingField = value;
		}
	}

	public bool Prying
	{
		get
		{
			return <Prying>k__BackingField;
		}
		private set
		{
			<Prying>k__BackingField = value;
		}
	}

	public bool Puppet
	{
		get
		{
			return <Puppet>k__BackingField;
		}
		set
		{
			<Puppet>k__BackingField = value;
		}
	}

	public float AnimSpeed
	{
		get
		{
			return <AnimSpeed>k__BackingField;
		}
		private set
		{
			<AnimSpeed>k__BackingField = value;
		}
	}

	public float AnimPace
	{
		get
		{
			return <AnimPace>k__BackingField;
		}
		private set
		{
			<AnimPace>k__BackingField = value;
		}
	}

	public Vector3 LookPoint
	{
		get
		{
			return <LookPoint>k__BackingField;
		}
		private set
		{
			<LookPoint>k__BackingField = value;
		}
	}

	public float LookWeight
	{
		get
		{
			return <LookWeight>k__BackingField;
		}
		private set
		{
			<LookWeight>k__BackingField = value;
		}
	}

	public Transform PreyHead => null;

	public bool Chasing
	{
		get
		{
			return <Chasing>k__BackingField;
		}
		private set
		{
			<Chasing>k__BackingField = value;
		}
	}

	public bool MarkedYou => false;

	public PlayerRef PreyPlayer => default;

	private bool ThroughDoors => false;

	private float NeedGap => 0f;

	private void Awake()
	{
	}

	private static void FreshEars()
	{
	}

	private static bool InSpawnFromPast(Vector3 at)
	{
		return false;
	}

	public void ShowChasing(bool on)
	{
	}

	private void ChaseVoice(float dt)
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private bool Asleep()
	{
		return false;
	}

	private void Update()
	{
	}

	private void LateUpdate()
	{
	}

	public void Blasted(float damage, Vector3 push, Vector3 at, float near)
	{
	}

	public void Stabbed(float damage, GoreSection section, Vector3 point)
	{
	}

	private void Stagger(float dt)
	{
	}

	public void Snared(float seconds, Vector3 at)
	{
	}

	private void Snare(float dt)
	{
	}

	public void ShowSnare(float left)
	{
	}

	public void HeardHealth(float left)
	{
	}

	private void Die()
	{
	}

	public void ShowDeath()
	{
	}

	private void Lie(float dt)
	{
	}

	private void StartClimb(MonsterClimb wall)
	{
	}

	private void Climb(float dt)
	{
	}

	private void PoseClimb()
	{
	}

	public void ShowClimb(float pitch)
	{
	}

	private bool StartLurk()
	{
		return false;
	}

	private void Lurk(float dt)
	{
	}

	private void Drop()
	{
	}

	private void EndLurk(bool chase)
	{
	}

	public void ShowPuppet(float animSpeed, float pace, Vector3 look, float lookWeight)
	{
	}

	public void ShowPry(bool on)
	{
	}

	public void PlayKill()
	{
	}

	private void Begin(State s, float notice = default(float))
	{
	}

	private static (int, int) Key(MonsterCatalog.Target t)
	{
		return default;
	}

	private bool Watched()
	{
		return false;
	}

	private bool LooksAtMe(Transform head)
	{
		return false;
	}

	private bool Unblocked(Vector3 a, Vector3 b)
	{
		return false;
	}

	private void Hold(float dt)
	{
	}

	private Vector3 Weep(float dt, bool preyOk, ref float want)
	{
		return default;
	}

	private bool NearestMarked(out MonsterCatalog.Target best)
	{
		best = default;
		return false;
	}

	private void GatherTargets()
	{
	}

	private bool Hear(out MonsterCatalog.Target heard)
	{
		heard = default;
		return false;
	}

	private void Investigate(MonsterCatalog.Target t)
	{
	}

	private bool Find(MonsterCatalog.Target was, out MonsterCatalog.Target t)
	{
		t = default;
		return false;
	}

	private bool Spot(out MonsterCatalog.Target seen)
	{
		seen = default;
		return false;
	}

	private bool GoForEasiest(bool haveOne)
	{
		return false;
	}

	private void StartKill(MonsterCatalog.Target t)
	{
	}

	public void OnBite()
	{
	}

	public void OnTear()
	{
	}

	private void Look(Vector3 at, float weight)
	{
	}

	private void Glance(float dt, float weight = default(float))
	{
	}

	private Vector3 Hunt(Transform head, bool sees)
	{
		return default;
	}

	private Vector3 Steer(Vector3 goal)
	{
		return default;
	}

	private bool StoodTooLong(float dt)
	{
		return false;
	}

	private bool Reachable(Transform head)
	{
		return false;
	}

	private bool Way(Transform head, out float length)
	{
		length = default;
		return false;
	}

	private void WalkAway(Vector3 you)
	{
	}

	private bool CanSee(Transform head)
	{
		return false;
	}

	private static bool Clear(Vector3 a, Vector3 b)
	{
		return false;
	}

	private bool InReach(Transform head)
	{
		return false;
	}

	private bool Grabbable(Transform head)
	{
		return false;
	}

	private bool WaitsForClaim(MonsterCatalog.Target t)
	{
		return false;
	}

	public bool HasYouHere()
	{
		return false;
	}

	public void Claimed(PlayerRef who)
	{
	}

	private void PickWander()
	{
	}

	private void PickWander(Vector3? from)
	{
	}

	private GillaDoor DoorInWay(Vector3 goal, float ahead)
	{
		return null;
	}

	private bool ShutDoorOn(Vector3[] corners)
	{
		return false;
	}

	private static bool Crosses(GillaDoor d, Vector3 a, Vector3 b, out float t)
	{
		t = default;
		return false;
	}

	private void BeginPry(GillaDoor door)
	{
	}

	private Vector3 PryStep(float dt, ref float want)
	{
		return default;
	}

	private void EndPry()
	{
	}

	private void BeginBreak(GillaDoor door)
	{
	}

	private Vector3 BreakStep(float dt, ref float want)
	{
		return default;
	}

	private bool Stuck(float dt)
	{
		return false;
	}

	private static Vector3 Flat(Vector3 v)
	{
		return default;
	}
}
public class MonsterCatalog : ScriptableObject
{
	private struct Target
	{
		public Transform head;

		public PlayerRef player;

		public bool local;

		public float voice;

		public GillaDummy dummy;
	}

	public MonsterDirector.Entry[] monsters;

	private static MonsterCatalog loaded;

	public static MonsterCatalog Get()
	{
		return null;
	}

	public static MonsterDirector.Entry Of(int monster)
	{
		return null;
	}
}
public static class MonsterChoice
{
	public const string Key = null;

	public const string Default = null;

	private static readonly Dictionary<string, string> Needs;

	private static readonly Dictionary<string, string> Skus;

	private static readonly (string, int)[] AtLevel;

	private static readonly HashSet<string> Soon;

	public const string Usd = null;

	public const int Coins = default(int);

	private static readonly Dictionary<string, string[]> Abilities;

	private static readonly HashSet<string> given;

	public static string TestPick;

	public static bool TestAsPlayer;

	public static IEnumerable<string> AllSkus => null;

	public static IReadOnlyList<(string, int)> LevelRewards => null;

	public static string Picked => null;

	public static bool ComingSoon(string name)
	{
		return false;
	}

	public static string[] AbilitiesOf(string name)
	{
		return null;
	}

	public static string SkuFor(string name)
	{
		return null;
	}

	public static string ForSku(string sku)
	{
		return null;
	}

	public static bool Given(string name)
	{
		return false;
	}

	public static void EditorGiven(string name)
	{
	}

	public static int LevelFor(string name)
	{
		return 0;
	}

	private static void ResetStatics()
	{
	}

	public static void Adopt(string[] owned)
	{
	}

	public static string ItemFor(string name)
	{
		return null;
	}

	public static bool MayPlay(string name)
	{
		return false;
	}

	public static string LockLabel(int number)
	{
		return null;
	}

	public static string NameOr(string fallback)
	{
		return null;
	}

	public static int NumberOr(string fallback)
	{
		return 0;
	}

	public static int NumberOf(string name)
	{
		return 0;
	}

	public static bool IsChoosable(string name)
	{
		return false;
	}

	private static bool IsShown(string name)
	{
		return false;
	}

	public static List<int> Choices()
	{
		return null;
	}

	public static bool Locked(int number)
	{
		return false;
	}

	public static void Pick(string name)
	{
	}
}
public class MonsterClimb : MonoBehaviour
{
	public Vector3 bottom;

	public Vector3 rim;

	public Vector3 top;

	public float width;

	private NavMeshLinkInstance link;

	public static readonly List<MonsterClimb> All;

	public Vector3 Into => default;

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	public static MonsterClimb Up(Vector3 at, Vector3 next, float near = default(float))
	{
		return null;
	}

	private void OnDrawGizmosSelected()
	{
	}
}
public class MonsterClimbDebris : MonoBehaviour
{
	public float chipsPerMetre;

	public float dustPerMetre;

	private MonsterBrain brain;

	private Debris debris;

	private float lastY;

	private float chipDue;

	private float dustDue;

	private float reach;

	private bool onWall;

	private void Start()
	{
	}

	private void LateUpdate()
	{
	}
}
public class MonsterDirector : MonoBehaviour
{
	[Serializable]
	public class Entry
	{
		public string name;

		public string label;

		public GameObject prefab;

		public float eyeHeight;

		public float reach;

		public float walkSpeed;

		public float runSpeed;

		public bool legs;

		public bool grabs;

		public Mesh firstPersonMesh;

		public Vector3 palmL;

		public Vector3 palmR;

		public bool hangs;

		public bool onArms;

		public float playedSize;

		public bool choosable;

		public bool hingeArms;
	}

	public MonsterDisplay.Spawn[] spawns;

	public float backAfter;

	private const float CheckEvery = default(float);

	private const float Margin = default(float);

	private const float FallBelow = default(float);

	private const int MostEach = default(int);

	public static float LostAfter;

	public static float DeadTooLong;

	public static float FallbackAfter;

	public static float FallbackStagger;

	private static readonly Dictionary<string, float> deadTill;

	private readonly List<GameObject> local;

	private readonly Dictionary<string, int> inRoom;

	private readonly Dictionary<MonsterNet, float> lostSince;

	private readonly Dictionary<MonsterNet, float> deadSince;

	private readonly HashSet<string> takenOut;

	private readonly Dictionary<int, float> missingSince;

	private float offlineFor;

	private float nextCheck;

	private float joinedAt;

	private float fallbackQuietTill;

	private NetworkRunner joinedRunner;

	private bool toldNoMaster;

	private bool lookedForArea;

	private bool haveArea;

	private bool toldCrowded;

	private Bounds baseArea;

	private void Update()
	{
	}

	private static bool Master(NetworkRunner runner)
	{
		return false;
	}

	private void ClearLocal()
	{
	}

	private static bool AnyLive()
	{
		return false;
	}

	private static string Kind(MonsterNet m)
	{
		return null;
	}

	public static void Killed(string name)
	{
	}

	private static void Forget()
	{
	}

	private void MakeMissing(NetworkRunner runner)
	{
	}

	private bool SpawnOne(NetworkRunner runner, MonsterDisplay.Spawn s)
	{
		return false;
	}

	private void TakeOutLost(NetworkRunner runner)
	{
	}

	private static void Prune(Dictionary<MonsterNet, float> since)
	{
	}

	private string LostWhy(MonsterNet m, float now)
	{
		return null;
	}

	private static bool Finite(float f)
	{
		return false;
	}

	private bool Area(out Bounds area)
	{
		area = default;
		return false;
	}

	private float LowestSpot()
	{
		return 0f;
	}

	private void Fallback(NetworkRunner runner)
	{
	}

	private static int Rank(NetworkRunner runner)
	{
		return 0;
	}
}
public class MonsterDisplay : MonoBehaviour
{
	[Serializable]
	public class Spawn
	{
		public GameObject prefab;

		public Vector3 position;

		public float yaw;
	}

	public MonsterDirector.Entry entry;

	public bool showOff;

	private Transform up;

	private Transform lo;

	private Transform end;

	private Transform i1;

	private Transform p1;

	private bool hinge;

	private Vector3 alongUp;

	private Vector3 hingeUp;

	private Vector3 alongLo;

	private Quaternion restRel;

	public static MonsterDisplay Make(MonsterDirector.Entry e, bool showOff)
	{
		return null;
	}

	public static Bounds Posed(GameObject go)
	{
		return default;
	}

	private void LateUpdate()
	{
	}

	private void HoldUp()
	{
	}

	internal static Transform <Make>g__B|12_0(string n, ref MonsterGore.<>c__DisplayClass12_0 P_1)
	{
		return null;
	}
}
public class MonsterDread : MonoBehaviour
{
	public float far;

	public float near;

	public float position;

	public float rotation;

	public float frequency;

	public float overlayFar;

	private Vector3 offPos;

	private Quaternion offRot;

	private float dread;

	private float border;

	private Renderer overlay;

	private Material overlayMat;

	private Volume post;

	private static readonly int DensityId;

	private UniversalAdditionalCameraData camData;

	private bool camLooked;

	public static bool ShutOut(Vector3 you, Vector3 monster)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void PostProcessing(bool on)
	{
	}

	private void Shake()
	{
	}

	private void Undo()
	{
	}
}
public class MonsterGore : ScriptableObject
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass12_0
	{
		public GameObject m;
	}

	[Serializable]
	public class Limb
	{
		public GoreSection section;

		public string bone;

		public Vector3 from;

		public Vector3 to;

		public float radius;
	}

	public Mesh mesh;

	public float units;

	public byte[] sectionOf;

	public Limb[] limbs;

	public MonsterNavMesh.Arm[] arms;

	public GillaHands.Piece[] pieces;

	public Material wound;

	public Material flesh;

	public bool legs;
}
public class MonsterNavMesh : MonoBehaviour
{
	[Serializable]
	public class Arm
	{
		public GoreSection section;

		public string upper;

		public string lower;

		public string hand;

		public Vector3 cut;

		public Vector3 way;

		public float radius;

		public float clear;

		public Mesh piece;

		public int[] slots;
	}

	public NavMeshData data;

	private NavMeshDataInstance instance;

	private static int live;

	private static BoxCollider[] barriers;

	private const float Below = default(float);

	public static bool Ready => false;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static bool Barred(Vector3 at)
	{
		return false;
	}
}
public class MonsterNet : NetworkBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Func<BoxCollider, bool> <>9__8_0;

		internal bool <Barred>b__8_0(BoxCollider b)
		{
			return false;
		}
	}

	public MonsterBrain brain;

	private float _Speed;

	private float _Pace;

	private Vector3 _Look;

	private float _LookWeight;

	private PlayerRef _Victim;

	private int _Kills;

	private NetworkBool _Chasing;

	private NetworkBool _Prying;

	private float _Climb;

	private NetworkBool _Dead;

	private float _HealthLeft;

	private float _SnareLeft;

	private int _HurtsMade;

	private PlayerRef _Prey;

	private Vector4[] _Hurts;

	private const int MostHurts = default(int);

	private int seenKills;

	private int seenHurts;

	private int quietUpTo;

	private float nextClaim;

	private float claimedAt;

	private const float ClaimFor = default(float);

	private static readonly List<MonsterNet> spawned;

	private const int MostEach = default(int);

	private bool counted;

	public static readonly NetworkRunner.OnBeforeSpawned FromGame;

	private bool fromGame;

	private float Speed
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float Pace
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private Vector3 Look
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float LookWeight
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private PlayerRef Victim
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private int Kills
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkBool Chasing
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkBool Prying
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float Climb
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private NetworkBool Dead
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private float HealthLeft
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private float SnareLeft
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private int HurtsMade
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private PlayerRef Prey
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkArray<Vector4> Hurts => default;

	public bool CanSay => false;

	public bool Live => false;

	public bool IsAuthority => false;

	private static void ForgetSpawned()
	{
	}

	public void RPC_Caught(RpcInfo info = default(RpcInfo))
	{
	}

	public void Say(Vector4 said)
	{
	}

	public override void Spawned()
	{
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
	}

	private bool Counted()
	{
		return false;
	}

	public void KillStarted(PlayerRef victim)
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	private void CatchUp()
	{
	}

	public override void Render()
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Caught@Invoker1553443366([In] ref RpcInvokeContext context)
	{
	}
}
public class MonsterOnShow : MonoBehaviour
{
	private const string SoonDots = null;

	private static readonly Color Soon;

	private static readonly int BaseColor;

	private static readonly int ColorId;

	private void Awake()
	{
	}

	private void Dotted()
	{
	}

	private Material NearestDots()
	{
		return null;
	}

	private static void Redden(Renderer r)
	{
	}
}
public class MonsterPlayer : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<MonsterNet> <>9__80_0;

		public static Func<MonsterNet, bool> <>9__82_0;

		internal bool <Spawned>b__80_0(MonsterNet m)
		{
			return false;
		}

		internal bool <Counted>b__82_0(MonsterNet m)
		{
			return false;
		}

		internal void <.cctor>b__88_0(NetworkRunner runner, NetworkObject o)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass20_0
	{
		public bool inHand;

		public Matrix4x4 back;

		public float dt;

		public Rigidbody rb;

		public Collider box;

		public MonsterPlayer <>4__this;
	}

	private sealed class <>c__DisplayClass249_0
	{
		public MonsterPlayer <>4__this;

		public Vector3 velocity;

		internal void <DropBoth>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass255_0
	{
		public MonsterPlayer <>4__this;

		public bool right;

		public float reach;

		internal void <TakeSecond>b__0()
		{
		}
	}

	public float squashSpeed;

	public float squashReach;

	public float maxDoorThrow;

	private GillaDoor slabDoor;

	private bool slabRight;

	private Matrix4x4 slabWas;

	private bool slabWasSet;

	private GillaDoor slabThrown;

	private float slabThrownTill;

	private readonly Dictionary<int, float> squashed;

	private const float FistTouch = default(float);

	private const float MostFistStep = default(float);

	private static MonsterPlayer <Local>k__BackingField;

	private static int <Current>k__BackingField;

	private static float <ApeSize>k__BackingField;

	private static Action m_RigChanging;

	private static Action m_RigChanged;

	public static bool OwnerPunches;

	public static bool MenuPunches;

	public const float MenuShoveEvery = default(float);

	public GorillaLocomotion.Player locomotion;

	public Rigidbody body;

	public Transform head;

	public Transform leftTarget;

	public Transform rightTarget;

	public Transform leftFollower;

	public Transform rightFollower;

	public GameObject[] apeBodies;

	public float apeEyeHeight;

	public float apeReach;

	public float grabRadius;

	public float skinTouch;

	public float bodyTouch;

	public float graspFor;

	public float pullApart;

	public int punchesBeforeRip;

	public float hardestThrow;

	public float slamSwing;

	public float heldReach;

	public float smashSwing;

	public float smashMeet;

	public float punchSwing;

	public float punchSwingLasts;

	public float punchReach;

	public float punchEvery;

	public float freePunchSwing;

	public float punchShoveLeast;

	public float punchShoveMost;

	public float punchShoveLimit;

	public float punchAfterThrow;

	public float heldDeadFor;

	public float neverHeldAfter;

	public float maxBodyThrow;

	public float backHold;

	public float faster;

	private MonsterDirector.Entry entry;

	private bool locomotionWasOn;

	private MonsterAvatar worn;

	private CharacterController walker;

	private Vector3 planar;

	private float vy;

	private float backT;

	private float killCooldown;

	private float standHeight;

	private float wornFor;

	private float standEyes;

	private float crawlSize;

	private bool fitted;

	private Vector3 floatBy;

	private bool floatThrough;

	private int floatFrame;

	private RigidbodyInterpolation interp;

	private float maxArm;

	private float unstick;

	private float minCast;

	private float velLimit;

	private float maxJump;

	private float jumpBy;

	private Vector3 offL;

	private Vector3 offR;

	private bool crawling;

	private bool gripL;

	private bool gripR;

	private bool wasGripL;

	private bool wasGripR;

	private bool ripping;

	private bool ripWhole;

	private Vector3 lastL;

	private Vector3 lastR;

	private Vector3 velL;

	private Vector3 velR;

	private Vector3 throwL;

	private Vector3 throwR;

	private Vector3 lastRealL;

	private Vector3 lastRealR;

	private Vector3 realVelL;

	private Vector3 realVelR;

	private float punchIn;

	private float swungFor;

	private Vector3 swung;

	private readonly Vector3[] armWas;

	private readonly Vector3[] armSwung;

	private readonly float[] armSwungAt;

	private readonly float[] armLostAt;

	private readonly int[] deadBody;

	private readonly float[] deadSince;

	private NetworkApe held;

	private GillaDummy heldDummy;

	private bool heldRight;

	private float heldSince;

	private NetworkApe second;

	private GillaDummy secondDummy;

	private bool secondRight;

	private float secondSince;

	private ApePart ripPart;

	private float ripStart;

	private float ripStartReal;

	private readonly int[] bodyOf;

	private readonly int[] bodyPart;

	private readonly GillaPieceId[] pieceIn;

	private int ripBody;

	private int ripBodyPart;

	private bool ripBodyRight;

	private float ripBodyStart;

	private float ripBodyStartReal;

	private int awaitBody;

	private int awaitPart;

	private bool awaitRight;

	private float awaitUntil;

	private float nextAtRest;

	public static int TestGrips;

	public static Vector2? TestStick;

	public const float MoveDeadzone = default(float);

	public static Action TestEachFrame;

	private const float PunchNear = default(float);

	private const int Floor = default(int);

	private float snaredTill;

	private float struggleBuzz;

	private Vector3 snaredAt;

	private Vector3 snaredHead;

	private bool wasSnared;

	private int fistsFrame;

	private bool spawnRoomTold;

	private const float SpawnRoomTellEvery = default(float);

	private float <SpawnRoomToldAt>k__BackingField;

	private const float SlamFastest = default(float);

	public static bool TestAnyHandPunches;

	private const float OnSomeoneFrom = default(float);

	private readonly List<Vector3> touching;

	private float closedL;

	private float closedR;

	public static MonsterPlayer Local
	{
		get
		{
			return <Local>k__BackingField;
		}
		private set
		{
			<Local>k__BackingField = value;
		}
	}

	public static int Current
	{
		get
		{
			return <Current>k__BackingField;
		}
		private set
		{
			<Current>k__BackingField = value;
		}
	}

	public static bool IsMonster => false;

	public static float ApeSize
	{
		get
		{
			return <ApeSize>k__BackingField;
		}
		private set
		{
			<ApeSize>k__BackingField = value;
		}
	}

	private static bool MenuShoves => false;

	public static bool ApePunchesOffHere => false;

	public static bool FistsOffInSpawn => false;

	private bool SpawnRoomHolds => false;

	private bool WantsBack => false;

	public bool OnLegs => false;

	public float SpawnRoomToldAt
	{
		get
		{
			return <SpawnRoomToldAt>k__BackingField;
		}
		private set
		{
			<SpawnRoomToldAt>k__BackingField = value;
		}
	}

	private float ReallyApart => 0f;

	public float PunchReadyIn => 0f;

	public float ArmSwungLately => 0f;

	private bool HasSecond => false;

	private static PlayerRef You => default;

	private float BodyTouch => 0f;

	public bool Ripping => false;

	public bool RippingWhole => false;

	public static event Action RigChanging
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action RigChanged
	{
		add
		{
		}
		remove
		{
		}
	}

	private bool SlabIn(bool right)
	{
		return false;
	}

	private bool PunchDoor(Vector3 from, Vector3 fist, Vector3 swing, float size)
	{
		return false;
	}

	private static bool Touches(Collider box, Vector3 from, Vector3 to, Vector3 swing, float touch, out Vector3 on)
	{
		on = default;
		return false;
	}

	private bool SomeoneByFist(Vector3 fist, float size)
	{
		return false;
	}

	private void TakeSlabs(float reach)
	{
	}

	private static GillaDoor NearestLoose(Vector3 at, float reach)
	{
		return null;
	}

	private void SlabInHand()
	{
	}

	private void LetGoSlab(Vector3 velocity)
	{
	}

	private void Squashing(GillaDoor d, bool inHand)
	{
	}

	private void TellSlabsAtRest(NetworkApe you)
	{
	}

	public static bool InSpawnRoom(Vector3 at)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	public void Become(int monster)
	{
	}

	private void Turn(int monster)
	{
	}

	private static void PrepareRips()
	{
	}

	private void Walk(MonsterDirector.Entry e)
	{
	}

	private void Size(float eyeHeight)
	{
	}

	private void Crawl(MonsterDirector.Entry e)
	{
	}

	private void BackToApe()
	{
	}

	private void Freeze(bool on)
	{
	}

	public bool SetApeSize(float s, bool needsRoom = default(bool))
	{
		return false;
	}

	private bool Resize(float s, bool needsRoom)
	{
		return false;
	}

	private bool HeadAtSize(float k, out Vector3 at)
	{
		at = default;
		return false;
	}

	private void ScaleAboutHead(float s)
	{
	}

	private void Settle(float eyeY)
	{
	}

	private void Update()
	{
	}

	public void Snared(float seconds)
	{
	}

	private void LateUpdate()
	{
	}

	public void CloseFingers(bool right, float k)
	{
	}

	public void Float(Vector3 velocity, bool through)
	{
	}

	private void WalkOn(float dt)
	{
	}

	private void Hands(float dt)
	{
	}

	private void FollowHands(float dt)
	{
	}

	private void ApePunches()
	{
	}

	private void MenuFists()
	{
	}

	private void SaySpawnRoom(bool off)
	{
	}

	private bool HandTaken(int i)
	{
		return false;
	}

	private void ApeLetGo()
	{
	}

	private Vector3 RealHand(bool right)
	{
		return default;
	}

	private bool PulledApart(float drawnFrom, float reallyFrom)
	{
		return false;
	}

	private void Grabbing(float reach)
	{
	}

	private void ShowPull()
	{
	}

	private bool SlamHit(Vector3 middle, Vector3 eyes, out RaycastHit hit, out Vector3 swing)
	{
		hit = default;
		swing = default;
		return false;
	}

	private bool Slamming()
	{
		return false;
	}

	private bool SlammingDummy(GillaDummy d)
	{
		return false;
	}

	private bool Punching()
	{
		return false;
	}

	private void FreePunching()
	{
	}

	private bool PunchCorpse(Vector3 fist, Vector3 swing, float size)
	{
		return false;
	}

	public bool MenuShove(NetworkApe who, Vector3 going)
	{
		return false;
	}

	private bool Fist(bool right)
	{
		return false;
	}

	private void ArmSwing(int i, Vector3 real, float dt)
	{
	}

	public static bool LandsOn(NetworkApe a)
	{
		return false;
	}

	private NetworkApe Punchable(Vector3 real, Vector3 drawn, float reach, Vector3 swing, out GoreSection section, out Vector3 point)
	{
		section = default;
		point = default;
		return null;
	}

	private Vector3 Shove(NetworkApe who, Vector3 swing, float size)
	{
		return default;
	}

	public Vector3 Swung(Vector3 swing, float dt)
	{
		return default;
	}

	private void HeldDied()
	{
	}

	public void ExpectBody(int id, bool right)
	{
	}

	private void AwaitBody()
	{
	}

	private void RipHeld()
	{
	}

	private void HalvesInHands(int id, bool plusInRight)
	{
	}

	private void RipBody(GillaCorpse body)
	{
	}

	private Transform Holding(bool right)
	{
		return null;
	}

	private void PickUp(bool right, float reach)
	{
	}

	private void Drop(Vector3 velocity)
	{
	}

	private void DropBoth(Vector3 velocity)
	{
	}

	public PlayerRef HeldIn(bool right)
	{
		return default;
	}

	private void Swap()
	{
	}

	private void AsSecond(Action act)
	{
	}

	private bool TakeSecond(bool right, float reach)
	{
		return false;
	}

	private void Both(float reach)
	{
	}

	private bool Smashing()
	{
		return false;
	}

	private void SmashOne(Vector3 at, Vector3 faces)
	{
	}

	private static Vector3 MiddleOf(NetworkApe who, GillaDummy d, Transform hand)
	{
		return default;
	}

	private void InThisHand()
	{
	}

	public Transform HoldPoint(bool right)
	{
		return null;
	}

	private void TakeDummy(bool right, List<Vector3> touching, float reach)
	{
	}

	private void HoldingDummy(float reach)
	{
	}

	private bool PunchingDummy(GillaDummy d)
	{
		return false;
	}

	private void DummyDied(GillaDummy d)
	{
	}

	private void RipDummy(GillaDummy d)
	{
	}

	private void DropDummy(Vector3 velocity)
	{
	}

	private void Bodies(float reach, bool grab)
	{
	}

	public void Await(int body, int part, bool right)
	{
	}

	private void AwaitTorn()
	{
	}

	private void TellAtRest()
	{
	}

	private (Vector3, Quaternion) InHand(bool right, Transform thing, bool byMiddle = default(bool))
	{
		return default;
	}

	private void HoldBody(GillaCorpse c, int part, bool right, bool byMiddle = default(bool))
	{
	}

	private void HoldPiece(GillaPieceId p, bool right)
	{
	}

	private void LetGoPiece(bool right, Vector3 velocity)
	{
	}

	public GillaPieceId PieceIn(bool right)
	{
		return null;
	}

	public bool FistNow(bool right)
	{
		return false;
	}

	private void LetGoBody(bool right, Vector3 velocity)
	{
	}

	public (int, int) BodyIn(bool right)
	{
		return default;
	}

	private void Killing(float reach, float dt)
	{
	}

	private static NetworkApe Nearest(Vector3 at, float reach)
	{
		return null;
	}

	private static bool CanTouch(NetworkApe a)
	{
		return false;
	}

	private static NetworkApe OnSomeone(List<Vector3> touching, float touch)
	{
		return null;
	}

	private static bool OnBody(Dismemberment body, Transform left, Transform right, List<Vector3> touching, float touch)
	{
		return false;
	}

	private void HandPoints(bool right, List<Vector3> into)
	{
	}

	public float TouchFrom(Component body, bool right)
	{
		return 0f;
	}

	public bool WouldTakeHold(Dismemberment body, Transform left, Transform right, bool rightHand)
	{
		return false;
	}

	private static NetworkApe NearestBody(Vector3 at, float reach)
	{
		return null;
	}

	private static bool Walled(Vector3 from, Vector3 to)
	{
		return false;
	}

	public static float RigOf(NetworkApe who)
	{
		return 0f;
	}

	public static bool Part(NetworkApe who, Vector3 hand, float reach, out ApePart part, out float away)
	{
		part = default;
		away = default;
		return false;
	}

	private static Vector3 FloorUnder(Vector3 from)
	{
		return default;
	}

	private static bool Grip(XRNode node)
	{
		return false;
	}

	private static bool Tracked(XRNode node)
	{
		return false;
	}

	private static bool Button(XRNode node, InputFeatureUsage<bool> usage)
	{
		return false;
	}

	private static Vector2 Stick(XRNode node)
	{
		return default;
	}

	private static void Buzz(XRNode node, float amp, float seconds)
	{
	}

	private Vector3 <Squashing>g__Going|20_0(Vector3 on, ref <>c__DisplayClass20_0 P_1)
	{
		return default;
	}

	private bool <Squashing>g__Meets|20_1(Vector3 p, out Vector3 way, ref <>c__DisplayClass20_0 P_2)
	{
		way = default;
		return false;
	}
}
public class MonsterSpawnButton : MonoBehaviour
{
	public GameObject prefab;

	public Transform[] hands;

	public Transform head;

	public float radius;

	public float minDistance;

	public float maxDistance;

	private static readonly List<GameObject> Spawned;

	private const int Mask = default(int);

	private float cooldown;

	private Vector3 baseScale;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Click()
	{
	}

	private void Press()
	{
	}

	private void Spawn()
	{
	}

	private static void Clear()
	{
	}
}
public class MonsterStoop : MonoBehaviour
{
	public Transform root;

	public Transform neck;

	public Transform head;

	public Transform upL;

	public Transform loL;

	public Transform endL;

	public Transform upR;

	public Transform loR;

	public Transform endR;

	public float topOverHead;

	public float clearance;

	public float lookAhead;

	public float mostDown;

	public float mostLean;

	private float <Down>k__BackingField;

	private float ceiling;

	private float nextLook;

	private Animator anim;

	private const int Solid = default(int);

	private const float LookEvery = default(float);

	private const float Speed = default(float);

	public float Down
	{
		get
		{
			return <Down>k__BackingField;
		}
		private set
		{
			<Down>k__BackingField = value;
		}
	}

	private void Awake()
	{
	}

	private void Look()
	{
	}

	private void LateUpdate()
	{
	}

	private void Leg(Transform up, Transform lo, Transform end, Vector3 hock, Quaternion turn, Vector3 side)
	{
	}
}
public class MonsterWounds : MonoBehaviour
{
	private sealed class <>c__DisplayClass257_0
	{
		public MonsterPlayer <>4__this;

		public Vector3 at;

		public Vector3 way;

		internal void <Smashing>b__0()
		{
		}
	}

	private class Chain
	{
		public Transform upper;

		public Transform lower;

		public Transform end;

		public Vector3 at;

		public Vector3 hip;

		public Quaternion turn;

		public float low;
	}

	private class Thrown : MonoBehaviour
	{
		private Mesh mesh;

		private float wait;

		private float over;

		private float t;

		private Vector3 size;

		public void Begin(Mesh baked, float after, float seconds)
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}
	}

	private sealed class <>c__DisplayClass101_0
	{
		public MonsterWounds <>4__this;

		public MonsterNavMesh.Arm a;

		internal void <ArmOff>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass87_0
	{
		public Vector3[] at;

		public float units;

		public int[][] lists;

		public int[] tris;

		public int[] points;

		internal void <Prepare>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass87_1
	{
		public Vector3[] pa;

		public Vector3[] pf;

		public int[] pc;

		public Bounds pb;

		public Mesh mesh;

		internal GillaWounds.BoneShape <Prepare>b__1()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass89_0
	{
		public MonsterWounds <>4__this;

		public Vector3 at;

		public float near;

		internal void <Blast>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass90_0
	{
		public MonsterWounds <>4__this;

		public Vector3 at;

		internal void <Trapped>b__0()
		{
		}
	}

	private sealed class <Load>d__83 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public MonsterWounds <>4__this;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Load>d__83(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private const int SaysWound = default(int);

	private const int SaysArmOff = default(int);

	private const int SaysTrapped = default(int);

	public float tearReach;

	public float tearAgainReach;

	public float slowest;

	public float pieceLife;

	public float pieceShrink;

	public float throwSpeed;

	public float bleedSeconds;

	public int bleedPulses;

	public int gushDroplets;

	private float <Pace>k__BackingField;

	private float <Wreck>k__BackingField;

	private float <Side>k__BackingField;

	[NonSerialized]
	public bool Quiet;

	private MonsterBrain brain;

	private SkinnedMeshRenderer skin;

	private SkinnedMeshRenderer poser;

	private MonsterGore gore;

	private GillaWounds wounds;

	private ResourceRequest loading;

	private bool ready;

	private bool started;

	private float perUnit;

	private float height;

	private float seed;

	private readonly Dictionary<string, Transform> named;

	private readonly List<(Vector4, bool)> waiting;

	private readonly List<Action> waitingCalls;

	private readonly List<MonsterGore.Limb> pickFrom;

	private readonly List<float> pickWeights;

	private readonly int[] armState;

	private readonly bool[] hangs;

	private readonly int[] legHits;

	private int headHits;

	private int torsoHits;

	private int brokeFirst;

	private int trappedSide;

	private float torsoSide;

	private float limp;

	private float armWeight;

	private Transform pelvis;

	private Transform spine;

	private Transform chest;

	private Transform head;

	private readonly Chain[] arms;

	private readonly Chain[] legs;

	private readonly Transform[] spiderLegs;

	private int spiderCount;

	private readonly float[] hanging;

	private readonly Vector3[] elbow;

	private readonly Vector3[] elbowWas;

	private readonly Vector3[] wrist;

	private readonly Vector3[] wristWas;

	private readonly bool[] swinging;

	private readonly float[] armClear;

	private float clock;

	private float thrash;

	private float lurch;

	private Vector3 trapAt;

	private bool trapHeld;

	private static Mesh warmMesh;

	public float Pace
	{
		get
		{
			return <Pace>k__BackingField;
		}
		private set
		{
			<Pace>k__BackingField = value;
		}
	}

	public float Wreck
	{
		get
		{
			return <Wreck>k__BackingField;
		}
		private set
		{
			<Wreck>k__BackingField = value;
		}
	}

	public float Side
	{
		get
		{
			return <Side>k__BackingField;
		}
		private set
		{
			<Side>k__BackingField = value;
		}
	}

	public bool Ready => false;

	public GillaWounds Wounds => null;

	public MonsterGore Gore => null;

	private static float Saying(int says, GoreSection section)
	{
		return 0f;
	}

	public bool ArmIsOff(int side)
	{
		return false;
	}

	public bool ArmHangs(int side)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private IEnumerator Load()
	{
		return null;
	}

	private void Begin()
	{
	}

	private Transform Bone(string name)
	{
		return null;
	}

	private Chain ChainOf(string upper, string lower, string end)
	{
		return null;
	}

	private IEnumerator Prepare(MonsterGore baked)
	{
		return null;
	}

	public void PrepareNow(MonsterGore baked)
	{
	}

	public void Blast(Vector3 at, float near)
	{
	}

	public void Trapped(Vector3 at)
	{
	}

	public void Stabbed(GoreSection section, Vector3 point)
	{
	}

	public bool Hit(Vector3 at, float reach, out GoreSection section, out Vector3 point)
	{
		section = default;
		point = default;
		return false;
	}

	private bool Pick(Vector3 at, bool low, out MonsterGore.Limb limb, out Vector3 point)
	{
		limb = null;
		point = default;
		return false;
	}

	private static float ToSegment(Vector3 at, Vector3 a, Vector3 b, out Vector3 nearest)
	{
		nearest = default;
		return 0f;
	}

	private void Say(int says, GoreSection section, Vector3 point)
	{
	}

	public void Take(Vector4 said, bool loud)
	{
	}

	private void Note(GoreSection section, Vector3 point)
	{
	}

	private void Recount()
	{
	}

	private float ArmWeight(int side, bool onLegs)
	{
		return 0f;
	}

	private float LegWeight(int side)
	{
		return 0f;
	}

	private void ArmOff(MonsterNavMesh.Arm a, bool loud)
	{
	}

	private void ArmComesOff(MonsterNavMesh.Arm a, bool loud)
	{
	}

	private static Dismemberment Tearing()
	{
		return null;
	}

	private GameObject Throw(MonsterNavMesh.Arm a)
	{
		return null;
	}

	public void Died()
	{
	}

	public float StepLoud()
	{
		return 0f;
	}

	private void LateUpdate()
	{
	}

	public void Show(float dt)
	{
	}

	private static void Tilt(Transform bone, Vector3 over)
	{
	}

	private Vector3 Across()
	{
		return default;
	}

	private static void Keep(Chain c)
	{
	}

	private float Stance(Chain c, float floor, float dt)
	{
		return 0f;
	}

	private float Wave(float one, float other, float from)
	{
		return 0f;
	}

	private void Arms(float dt, float floor)
	{
	}

	private static void Aim(Transform bone, Vector3 tipNow, Vector3 tipWanted, float much)
	{
	}

	private void Flail(Vector3 ahead, Vector3 across, float env)
	{
	}

	private static void Solve(Chain c, Vector3 target, float much)
	{
	}

	public static void WarmUp(Transform under)
	{
	}

	private void <Died>b__105_0()
	{
	}
}
public class RobotSaw : MonoBehaviour
{
	private sealed class <Prepare>d__87 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public MonsterWounds <>4__this;

		public MonsterGore baked;

		private MonsterWounds.<>c__DisplayClass87_0 <>8__1;

		private Mesh <imported>5__2;

		private Mesh <m>5__3;

		private Vector3[] <faces>5__4;

		private BoneWeight[] <weights>5__5;

		private Material[] <mats>5__6;

		private Task <sums>5__7;

		private int <s>5__8;

		private GillaHands.Piece[] <>7__wrap8;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Prepare>d__87(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public enum Phase
	{
		// error: enumerator has no value
		Rest,
		// error: enumerator has no value
		Deploy,
		// error: enumerator has no value
		Spin,
		// error: enumerator has no value
		Retract
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass63_0
	{
		public Transform at;

		public RobotSaw <>4__this;

		public int made;
	}

	public AudioClip deploySound;

	public AudioClip retractSound;

	public AudioClip motorRun;

	public AudioClip motorCut;

	public float motorAt;

	public float spinUp;

	public float brakeSeconds;

	public float brakePitch;

	public float mechVolume;

	public float motorVolume;

	public float range;

	public float demoVolume;

	public float demoRange;

	private const float BiteHolds = default(float);

	private AudioSource[] mech;

	private AudioSource run;

	private AudioSource cut;

	private AudioLowPassFilter[] lows;

	private readonly float[] mechGain;

	private readonly float[] mechWant;

	private int mechNow;

	private int way;

	private float motorGain;

	private float brakeFrom;

	private float cutMix;

	private float bitUntil;

	private float nextHear;

	private float heard;

	private float heardTo;

	private float muffle;

	private float muffleTo;

	private bool motorOn;

	private bool braking;

	private bool voicesForDemo;

	private AudioClip mechLater;

	private float mechLaterFrom;

	private float mechLaterAt;

	private GillaSawHits hits;

	private static AnimationCurve fall;

	private static AnimationCurve wet;

	private static AudioListener ears;

	public const string LayerName = null;

	public const string TimeParam = null;

	public static readonly string[] States;

	public Animator animator;

	public float deploySeconds;

	public float spinSeconds;

	public float retractSeconds;

	public float foldBackSpeed;

	public float foldStarts;

	public float foldSeconds;

	public float foldFrom;

	public float deployFrames;

	public float takeOverAt;

	public bool demo;

	public float fingerCurl;

	public float thumbCurl;

	public float tipMore;

	public static float TestTrigger;

	private const float DemoRest = default(float);

	private const float DemoHeld = default(float);

	private const float DemoRound = default(float);

	private const float PressAt = default(float);

	private const float LetGoAt = default(float);

	private Phase phase;

	private float t;

	private bool held;

	private int layer;

	private int playing;

	private HandPoser hand;

	private Transform[] curled;

	private Vector3[] hinge;

	private Quaternion[] animated;

	private Quaternion[] wrote;

	private float grip;

	private float gripVel;

	private float thumb;

	private float thumbVel;

	private float atRest;

	private bool curlReady;

	private int startFrame;

	private static readonly int TimeId;

	private static readonly int[] StateIds;

	public AudioClip MechPlaying => null;

	public float MechTime => 0f;

	public bool MotorRunning => false;

	public float MotorLevel => 0f;

	public bool Braking => false;

	public bool MotorHeard => false;

	public float CutShare => 0f;

	public Phase Now => (Phase)0;

	public float Into => 0f;

	public float FingersCurled => 0f;

	public void Bit()
	{
	}

	private void OnDisable()
	{
	}

	private void Sounds(Phase was, float dt)
	{
	}

	private void FoldingBack(float from)
	{
	}

	private void Mech(AudioClip clip, float from, float delay)
	{
	}

	private void MotorOn()
	{
	}

	private void MotorOff()
	{
	}

	private void Hush()
	{
	}

	private void MakeVoices()
	{
	}

	private void Reach()
	{
	}

	private void Hear()
	{
	}

	private static void ResetStatics()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private float Trigger()
	{
		return 0f;
	}

	private void Update()
	{
	}

	private float FoldFrame(float s)
	{
		return 0f;
	}

	private void Go(Phase p, float at)
	{
	}

	private void LateUpdate()
	{
	}

	private void BuildCurl()
	{
	}

	private static void Spring(ref float v, ref float vel, float target, float dt)
	{
	}

	private void Show()
	{
	}

	private AudioSource <MakeVoices>g__Voice|63_0(string name, bool loop, int priority, ref <>c__DisplayClass63_0 P_3)
	{
		return null;
	}

	internal static bool <Hear>g__Blocked|65_0(Vector3 a, Vector3 b, ref NameTitles.<>c__DisplayClass65_0 P_2)
	{
		return false;
	}

	private Transform <BuildCurl>g__Bone|121_0(string n)
	{
		return null;
	}

	internal static Vector3 <BuildCurl>g__Past|121_1(Transform a, Transform b)
	{
		return default;
	}
}
public class MovementFeel : MonoBehaviour
{
	public float gravity;

	public float launchMultiplier;

	public float maxLaunchSpeed;

	public float wallPushOut;

	private void Awake()
	{
	}

	private void OnValidate()
	{
	}

	private void Apply()
	{
	}
}
public class NameTag : MonoBehaviour
{
	private const int W = default(int);

	private const int H = default(int);

	private const int Line = default(int);

	private const float TitleEvery = default(float);

	private static readonly int BaseMap;

	private static readonly int TagColour;

	private static readonly int TagLight;

	private static readonly List<NameTag> live;

	public Transform head;

	public float above;

	public float width;

	public CosmeticWearer wearer;

	private const float OverWorn = default(float);

	private Texture2D tex;

	private Color32[] px;

	private Renderer quad;

	private MaterialPropertyBlock block;

	private string shown;

	private int title;

	private bool visible;

	private bool backwards;

	private bool mine;

	private GameObject body;

	private Dismemberment parts;

	private string nameFor;

	private float titleAt;

	private static bool nameChanged;

	private static NameTag <Yours>k__BackingField;

	private static NetworkBootstrap yoursFor;

	public Color32[] Pixels => null;

	public string Text => null;

	public int TitleId => 0;

	public bool Showing => false;

	public static NameTag Yours
	{
		get
		{
			return <Yours>k__BackingField;
		}
		private set
		{
			<Yours>k__BackingField = value;
		}
	}

	public static NameTag Create(Transform parent, Transform head, Material material, int layer = default(int))
	{
		return null;
	}

	public void SetName(string name)
	{
	}

	public void SetTitle(int id)
	{
	}

	public void SetVisible(bool show)
	{
	}

	private void Draw(string name, int titleId)
	{
	}

	private void Edged(string s, int y, Color32 colour, bool edged = default(bool))
	{
	}

	public static void FaceMirror(Vector3 reflectedEye)
	{
	}

	public static void FaceViewer(Vector3 eye)
	{
	}

	private void Face(Vector3 eye, bool mirror)
	{
	}

	private void Flip(bool reversed)
	{
	}

	public static void MakeYours()
	{
	}

	private static void NameChanged()
	{
	}

	private static CosmeticWearer HatsOn(NetworkBootstrap rig)
	{
		return null;
	}

	private void KeepYours()
	{
	}

	private void LateUpdate()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private static void Forget()
	{
	}
}
public static class NameTitles
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass65_0
	{
		public Transform self;
	}

	public const int None = default(int);

	public const int Owner = default(int);

	public const int Creator = default(int);

	public const int Beta = default(int);

	public const int Vip = default(int);

	public const int Dev = default(int);

	public const int Moderator = default(int);

	public static readonly string[] Items;

	private static readonly bool[] given;

	public static bool TestAsPlayer;

	public static readonly (string, Color32)[] All;

	public static readonly string[] Creators;

	private const string Key = null;

	private static int worn;

	public const string VipKey = null;

	public const string ModeratorKey = null;

	public static int Count => 0;

	public static int Worn => 0;

	public static int Shown => 0;

	public static bool OwnsVip => false;

	public static void Adopt(string[] owned)
	{
	}

	public static bool Given(int id)
	{
		return false;
	}

	public static string Label(int id)
	{
		return null;
	}

	public static Color32 Colour(int id)
	{
		return default;
	}

	public static Color32 Light(int id)
	{
		return default;
	}

	public static void Wear(int id)
	{
	}

	public static bool MayWear(int id)
	{
		return false;
	}

	public static void GiveVip()
	{
	}

	public static void GiveModerator()
	{
	}

	private static void WatchForVip()
	{
	}

	private static void Forget()
	{
	}
}
public class NetworkApe : NetworkBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly NetworkApe.<>c <>9;

		public static Predicate<string> <>9__26_0;

		internal bool <MayWear>b__26_0(string n)
		{
			return false;
		}
	}

	private struct RigPose
	{
		public float t;

		public Vector3 head;

		public Vector3 left;

		public Vector3 right;

		public Quaternion headRot;

		public Quaternion leftRot;

		public Quaternion rightRot;
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly NetworkApe.<>c <>9;

		public static Action <>9__406_3;

		internal void <RPC_SawThrough>b__406_3()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass366_0
	{
		public Vector3 me;

		public float most;

		public NetworkApe by;

		public float armMost;
	}

	private sealed class <>c__DisplayClass403_0
	{
		public NetworkApe <>4__this;

		public byte part;

		public NetworkBootstrap rig;

		internal void <RPC_Tear>b__0()
		{
		}

		internal void <RPC_Tear>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass406_0
	{
		public ApePart part;

		public GillaRip.Along along;

		public NetworkApe <>4__this;

		public Action <>9__6;

		internal void <RPC_SawThrough>b__5()
		{
		}

		internal void <RPC_SawThrough>b__6()
		{
		}
	}

	private sealed class <>c__DisplayClass406_1
	{
		public NetworkBootstrap rig;

		public <>c__DisplayClass406_0 CS$<>8__locals1;

		public Action <>9__2;

		internal bool <RPC_SawThrough>b__0()
		{
			return false;
		}

		internal void <RPC_SawThrough>b__1()
		{
		}

		internal void <RPC_SawThrough>b__2()
		{
		}
	}

	private sealed class <>c__DisplayClass406_2
	{
		public Dismemberment copy;

		public <>c__DisplayClass406_1 CS$<>8__locals2;

		internal bool <RPC_SawThrough>b__4()
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass407_0
	{
		public NetworkApe <>4__this;

		public byte torn;

		public GillaRip.Along along;

		internal void <SawnDeadHere>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass448_0
	{
		public Vector3 at;

		public Vector3 way;

		public Dismemberment body;

		internal void <CrushGore>b__0()
		{
		}

		internal void <CrushGore>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass449_0
	{
		public ApePart part;

		public NetworkBootstrap rig;

		internal void <TearYou>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass460_0
	{
		public NetworkApe <>4__this;

		public byte torn;

		public Vector3 velocity;

		internal void <RPC_Corpse>b__0()
		{
		}
	}

	private sealed class <>c__DisplayClass462_0
	{
		public NetworkApe <>4__this;

		public byte torn;

		public Vector3 velocity;

		public byte seed;

		internal void <RPC_BlownApart>b__0()
		{
		}

		internal void <RPC_BlownApart>b__1()
		{
		}
	}

	private sealed class <>c__DisplayClass463_0
	{
		public NetworkApe <>4__this;

		public byte torn;

		public byte seed;

		public Vector3 normal;

		public float off;

		public byte door;

		internal void <RPC_DoorCut>b__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass472_0
	{
		public Vector3 at;

		public float most;
	}

	private sealed class <>c__DisplayClass547_0
	{
		public bool valid;

		internal void <VerifyProof>b__0(bool ok)
		{
		}
	}

	public Transform head;

	public Transform leftHand;

	public Transform rightHand;

	public GameObject ape;

	public ApeColor color;

	public ApeFace face;

	public HandPoser fingersL;

	public HandPoser fingersR;

	public Dismemberment tearing;

	public Material tagMaterial;

	private NetworkString<_32> _Nick;

	private int _FurRgb;

	private float _Voice;

	private int _FingersL;

	private int _FingersR;

	private byte _Torn;

	private byte _SawnParts;

	private Vector4 _SawHead;

	private Vector4 _SawArmL;

	private Vector4 _SawArmR;

	private int _Doors;

	private int _DoorsVersion;

	private int _DoorsBy;

	private int _ModeShut;

	private int _ModeBroken;

	private int _ModeDoorsVersion;

	private int _ModeDoorsBy;

	private byte _Monster;

	private NetworkBool _Caught;

	private PlayerRef _Holder;

	private NetworkBool _HolderRight;

	private Vector3 _HolderEyes;

	private PlayerRef _HoldsLeft;

	private PlayerRef _HoldsRight;

	private byte _Hits;

	private NetworkBool _Down;

	private byte _CosHead;

	private byte _CosFace;

	private byte _CosEyes;

	private byte _CosBody;

	private byte _CosHands;

	private byte _CosBack;

	private NetworkString<_32> _CloudId;

	private ushort _LevelNow;

	private byte _CosSkin;

	private byte _CosToy;

	private byte _Title;

	private float _Size;

	private byte _ToyHeld;

	private NetworkString<_32> _AuthPlayer;

	private NetworkString<_64> _AuthSession;

	private NetworkString<_128> _AuthSig;

	private int _WoundsMade;

	private int _WoundsCleared;

	private Vector4[] _Wounds;

	private const int MostWounds = default(int);

	private int _SplashesMade;

	private Vector4[] _Splashes;

	private const int MostSplashes = default(int);

	private NetworkBool _NoPunches;

	private byte _LivCam;

	private Vector3 _LivCamAt;

	private Quaternion _LivCamTurn;

	private const float ProofPoll = default(float);

	private const float ProofDelay = default(float);

	private const float ProofAgain = default(float);

	private const int RefusalsToHide = default(int);

	private float nextProofPoll;

	private float lastProofAt;

	private float askAgainAt;

	private int refusals;

	private bool checkingProof;

	private string lastProof;

	private string verifiedProof;

	private string sentAuthSig;

	private const float TornHereFor = default(float);

	private int appliedRgb;

	private int appliedTorn;

	private byte tornHere;

	private float tornHereAt;

	private GillaHeldApe drawn;

	private GillaLimp limp;

	private int appliedMonster;

	private long appliedCos;

	private CosmeticWearer wearer;

	private readonly byte[] cos;

	private readonly byte[] said;

	private long weighedCos;

	private int weighedOwned;

	private bool weighedTrusted;

	private bool someHidden;

	private float recheckAt;

	private const float OwnedRecheck = default(float);

	private string provenProof;

	private bool proofProven;

	private bool started;

	private bool extra;

	private int owner;

	private PlayerRef ownerRef;

	private MonsterAvatar monsterBody;

	private ApeAvatarDriver driver;

	private int punches;

	private int seenHits;

	private float hiddenTill;

	private const float HiddenAtMost = default(float);

	private float bodyLeftAt;

	private float rippedAt;

	private float bodyHereAt;

	private Dismemberment tornFrom;

	private VoicePitch pitch;

	private NameTag nameTag;

	private string sentName;

	private string sentId;

	private NetworkString<_32> shownNick;

	private NetworkString<_32> knownId;

	private string accountId;

	private AudioSource voiceOut;

	private bool mutedHere;

	private bool mutedByUs;

	private static NetworkApe <Local>k__BackingField;

	public static readonly List<NetworkApe> All;

	private VoiceNetworkObject voiceIn;

	private const float HarmSlack = default(float);

	private const float HandReach = default(float);

	private const float DoorReach = default(float);

	private const float PickReach = default(float);

	private const float FistReach = default(float);

	private const float HeldRecently = default(float);

	private const float MostShove = default(float);

	private const float MostBodySpeed = default(float);

	private const float LeastSize = default(float);

	private const float MostSize = default(float);

	private PlayerRef lastHolder;

	private float lastHeldAt;

	private const bool SelfForTests = default(bool);

	private const float ArmReach = default(float);

	private const float MostReachSize = default(float);

	private const float JumpFrame = default(float);

	private const float JumpSpan = default(float);

	private const float JumpWindow = default(float);

	private const float JumpGrace = default(float);

	private Vector3 lastHeadAt;

	private Vector3 spanFrom;

	private float spanAt;

	private float jumpedAt;

	private bool headSeen;

	private const float MeshBudget = default(float);

	private const float MeshBurst = default(float);

	private static readonly Dictionary<PlayerRef, Vector2> meshBudgets;

	private const float HarmBudget = default(float);

	private const float HarmBurst = default(float);

	private const float OwnBudget = default(float);

	private const float OwnBurst = default(float);

	private static readonly Dictionary<PlayerRef, Vector2> harmBudgets;

	private static readonly Dictionary<PlayerRef, Vector2> ownBudgets;

	private float moderatedAt;

	private const float ModeratedEvery = default(float);

	private const float SawReach = default(float);

	private const float SliceReach = default(float);

	private static GillaGoreAssets gore;

	private int splashesSeen;

	private float splashLookAt;

	private Dismemberment healedFrom;

	private Dismemberment[] oneCopy;

	private int woundsSeen;

	private int clearsSeen;

	private float reconcileAt;

	private float squashedAt;

	private static byte tearsComing;

	private const float RipEvery = default(float);

	private const float BodyEvery = default(float);

	private float bodySaidAt;

	private const float BodyReach = default(float);

	private const float HoldLostAfter = default(float);

	private float holdLostFor;

	public static bool PoseAtTickTime;

	public static Action<NetworkApe> AfterLocalTick;

	public static Action BeforeRigPose;

	private readonly RigPose[] rigPoses;

	private int rigPoseCount;

	private int rigPoseLast;

	private int tickInFrame;

	private float anchorTime;

	private float anchorAlpha;

	private float lookBack;

	private bool anchorKnown;

	private const float TeleportJump = default(float);

	private const float TornEvery = default(float);

	private const float MonsterEvery = default(float);

	private const float WeighEvery = default(float);

	private const float HealEvery = default(float);

	private const float TitleEvery = default(float);

	private float tornShownAt;

	private float monsterShownAt;

	private float nextWeigh;

	private float healedHereAt;

	private float clearedHereAt;

	private float nickShownAt;

	private float titleShownAt;

	private int shownTitle;

	private string photonUser;

	private bool proofFake;

	private float accountSince;

	private const float AccountSettle = default(float);

	public const string UidKey = null;

	private static readonly HashSet<string> proofsYes;

	private static readonly HashSet<string> proofsNo;

	private const float ProofChecksSpan = default(float);

	private const int ProofChecks = default(int);

	private float proofChecksFrom;

	private int proofChecksMade;

	private GillaLivCameraRemote livCam;

	private NetworkString<_32> livCamNick;

	private string livCamName;

	private const float YankEvery = default(float);

	private const float YankReach = default(float);

	private float yankedAt;

	private readonly float[] sawnHereAt;

	private NetworkString<_32> Nick
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private int FurRgb
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private float Voice
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private int FingersL
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int FingersR
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte Torn
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte SawnParts
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private Vector4 SawHead
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private Vector4 SawArmL
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private Vector4 SawArmR
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private int Doors
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int DoorsVersion
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int DoorsBy
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int ModeShut
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int ModeBroken
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int ModeDoorsVersion
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int ModeDoorsBy
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte Monster
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkBool Caught
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private PlayerRef Holder
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkBool HolderRight
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private Vector3 HolderEyes
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private PlayerRef HoldsLeft
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private PlayerRef HoldsRight
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private byte Hits
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkBool Down
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private byte CosHead
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosFace
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosEyes
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosBody
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosHands
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosBack
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkString<_32> CloudId
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private ushort LevelNow
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosSkin
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte CosToy
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private byte Title
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private float Size
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	private byte ToyHeld
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkString<_32> AuthPlayer
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkString<_64> AuthSession
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private NetworkString<_128> AuthSig
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private int WoundsMade
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private int WoundsCleared
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkArray<Vector4> Wounds => default;

	private int SplashesMade
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private NetworkArray<Vector4> Splashes => default;

	private NetworkBool NoPunches
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private byte LivCam
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	private Vector3 LivCamAt
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	private Quaternion LivCamTurn
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public static NetworkApe Local
	{
		get
		{
			return <Local>k__BackingField;
		}
		private set
		{
			<Local>k__BackingField = value;
		}
	}

	public bool IsLocal => false;

	public PlayerRef Owner => default;

	public bool IsMonster => false;

	public MonsterAvatar MonsterBody => null;

	public CosmeticWearer Wearer => null;

	public bool Busy => false;

	public GillaHeldApe Drawn => null;

	public GillaLimp Limp => null;

	public bool DownSaid => false;

	public bool DownHere => false;

	public bool LetGoHere => false;

	public Transform HolderHand => null;

	public Vector3 EyesFromHolder => default;

	public float VoiceLevel => 0f;

	public int Punches => 0;

	public bool SaysNoToPunches => false;

	public Vector3 MiddleFromEyes => default;

	private ApeAvatarDriver Driver => null;

	public ApeAvatarDriver AvatarDriver => null;

	public int PlayerId => 0;

	public string PlayerName => null;

	public string AccountId => null;

	public int PlayerLevel => 0;

	public Color32 FurColour => default;

	public AudioSource VoiceOut => null;

	public bool MutedHere => false;

	public bool MutedByModerators => false;

	public float SizeNow => 0f;

	private static bool InGameMode => false;

	public bool Jumped => false;

	private static GillaGoreAssets Gore => null;

	public bool IdentityProven => false;

	public string PhotonUser => null;

	public bool AccountBound => false;

	private bool Trusted => false;

	private int TitleShown => 0;

	public string ModerationId => null;

	public bool ProofFake => false;

	public int TitleShownNow => 0;

	public bool HarmsInBase => false;

	private static bool ProofsLookBroken => false;

	public byte LivCamSent => 0;

	public bool IsTorn(ApePart part)
	{
		return false;
	}

	public Transform HandOf(bool right)
	{
		return null;
	}

	private bool VoiceTheirs()
	{
		return false;
	}

	public override void Spawned()
	{
	}

	public override void Despawned(NetworkRunner runner, bool hasState)
	{
	}

	private static float SaneSize(float s)
	{
		return 0f;
	}

	private static bool Real(float f)
	{
		return false;
	}

	private static bool Real(Vector3 v)
	{
		return false;
	}

	private static bool Real(Quaternion q)
	{
		return false;
	}

	private static bool OnBody(byte section, Vector3 point)
	{
		return false;
	}

	private static bool IsPart(byte part)
	{
		return false;
	}

	public static bool InBudget(PlayerRef from)
	{
		return false;
	}

	public static bool Sane(Vector3 v)
	{
		return false;
	}

	public static bool Sane(Quaternion q)
	{
		return false;
	}

	public static bool SaneWound(byte section, Vector3 point)
	{
		return false;
	}

	private bool Harms(PlayerRef from, float reach)
	{
		return false;
	}

	private bool BaseHarm(NetworkApe by)
	{
		return false;
	}

	private bool Near(PlayerRef from, float reach)
	{
		return false;
	}

	private bool Near(PlayerRef from, float reach, out NetworkApe by)
	{
		by = null;
		return false;
	}

	private bool Holds(PlayerRef from)
	{
		return false;
	}

	private void NoteHolder()
	{
	}

	private bool NearEnough(NetworkApe by, float reach)
	{
		return false;
	}

	private void WatchJumps()
	{
	}

	private static bool MeshWithin(PlayerRef from)
	{
		return false;
	}

	private static bool WithinBudget(PlayerRef from)
	{
		return false;
	}

	private static bool Spend(Dictionary<PlayerRef, Vector2> budgets, PlayerRef from, float rate, float burst)
	{
		return false;
	}

	private static void ForgetBudgets()
	{
	}

	private bool FromOwner(RpcInfo info)
	{
		return false;
	}

	private bool FromOwner(RpcInfo info, Vector3 a)
	{
		return false;
	}

	private bool FromOwner(RpcInfo info, Vector3 a, Vector3 b)
	{
		return false;
	}

	public void RPC_Moderated()
	{
	}

	public void RPC_Grab(PlayerRef holder, NetworkBool rightHand, Vector3 eyesFromHand, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Release(Vector3 at, Vector3 velocity, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Finished(RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Tear(byte part, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_SawBite(byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_SawThrough(byte section, Vector3 normal, float off, RpcInfo info = default(RpcInfo))
	{
	}

	private void SawnDeadHere(GillaRip.Along along)
	{
	}

	internal static void SawBogs(PlayerRef from)
	{
	}

	private static void SawBogs(NetworkApe robot)
	{
	}

	public void RPC_SawCorpse(int corpse, byte section, byte slot, Vector3 normal, float off, Vector3 middle, Vector3 way, Vector3 half, NetworkBool through, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_SawSlice(byte kind, int id, byte part, int path, byte frame, Vector3 point, Vector3 normal, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_PunchCorpse(int corpse, byte section, Vector3 point, RpcInfo info = default(RpcInfo))
	{
	}

	private void TearHere(ApePart part)
	{
	}

	public void RPC_Punch(byte section, Vector3 point, RpcInfo info = default(RpcInfo))
	{
	}

	private static bool Shoves(NetworkApe by)
	{
		return false;
	}

	private bool NoPunchesFrom(PlayerRef from)
	{
		return false;
	}

	public void RPC_PunchDown(byte section, Vector3 point, Vector3 going, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Shove(Vector3 going, RpcInfo info = default(RpcInfo))
	{
	}

	private void PunchLanded(byte section, Vector3 point)
	{
	}

	public void RPC_Stab(byte section, Vector3 point, float radius, byte does, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Wound(byte section, Vector3 point, RpcInfo info = default(RpcInfo))
	{
	}

	private static void WoundHere(GoreSection s, Vector3 point)
	{
	}

	private void Record(GoreSection s, Vector3 point, float radius)
	{
	}

	private void Healed()
	{
	}

	public static void SplashedYou(Vector4 v)
	{
	}

	private void Splashed()
	{
	}

	private void Reconcile()
	{
	}

	public static void WoundYou(GoreSection s, Vector3 point)
	{
	}

	public static void Crushed(Vector3 at, Vector3 way)
	{
	}

	public void RPC_Crushed(Vector3 at, Vector3 way, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_DoorPunch(byte door, byte hit, Vector3 at, Vector3 way, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_HoldDoor(byte door, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_LetGoDoor(byte door, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_PlaceDoor(byte door, Vector3 at, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Squished(Vector3 at, Vector3 way, RpcInfo info = default(RpcInfo))
	{
	}

	private static void CrushGore(Vector3 at, Vector3 way)
	{
	}

	public static void TearYou(ApePart part)
	{
	}

	public void RPC_Kill(RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Rip(PlayerRef by, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_Slam(Vector3 at, Vector3 normal, Vector3 going, RpcInfo info = default(RpcInfo))
	{
	}

	private void DeadHere(Vector3 going)
	{
	}

	public void LeaveBody()
	{
	}

	private bool BodyNotTooSoon(RpcInfo info)
	{
		return false;
	}

	public void RPC_Corpse(byte torn, Vector3 velocity, RpcInfo info = default(RpcInfo))
	{
	}

	private void BodyNow(byte torn, Vector3 velocity)
	{
	}

	public void RPC_BlownApart(byte torn, Vector3 velocity, byte seed, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_DoorCut(byte torn, byte seed, Vector3 normal, float off, byte door, RpcInfo info = default(RpcInfo))
	{
	}

	private GillaCorpse BodyHere(byte torn, Vector3 velocity, bool quiet)
	{
		return null;
	}

	private Dismemberment PartsThrownBy()
	{
		return null;
	}

	private void OnPartTorn(ApePart part, GameObject piece)
	{
	}

	public void RPC_PlaceCorpse(int corpse, byte part, Vector3 at, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_HoldCorpse(int corpse, byte part, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_TearCorpse(int corpse, byte part, NetworkBool right, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_RipCorpse(int corpse, byte seed, NetworkBool plusInRight, Quaternion rotRight, Quaternion rotLeft, RpcInfo info = default(RpcInfo))
	{
	}

	private bool MayHandleBody(int corpse)
	{
		return false;
	}

	public void RPC_LetGoCorpse(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_HoldPiece(byte kind, int id, byte part, int path, NetworkBool right, Vector3 pos, Quaternion rot, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_LetGoPiece(NetworkBool right, Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin, RpcInfo info = default(RpcInfo))
	{
	}

	public static NetworkApe Find(PlayerRef player)
	{
		return null;
	}

	public void RPC_BreakGlass(int pane, Vector3 at, Vector3 push, RpcInfo info = default(RpcInfo))
	{
	}

	private void Start()
	{
	}

	public override void FixedUpdateNetwork()
	{
	}

	private void HeldWatch(float dt)
	{
	}

	private void LateUpdate()
	{
	}

	private bool RigAt(float t, out RigPose at)
	{
		at = default;
		return false;
	}

	public override void Render()
	{
	}

	private static bool ProofsBound(NetworkRunner runner)
	{
		return false;
	}

	public static bool ProofsBoundHere(NetworkRunner runner)
	{
		return false;
	}

	private static void ForgetProofs()
	{
	}

	private void PollProof()
	{
	}

	private IEnumerator VerifyProof(string player, string session, string sig, string account, string nick, string room)
	{
		return null;
	}

	private void ShowMonster(byte monster)
	{
	}

	public NameTag MakeNameTag()
	{
		return null;
	}

	public void ShowColour(int rgb)
	{
	}

	private void CopyLocalRig()
	{
	}

	private void ShowLivCam()
	{
	}

	public void RPC_SoulYank(PlayerRef target, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_BlackHoleThrow(Vector3 from, Vector3 velocity, float size, RpcInfo info = default(RpcInfo))
	{
	}

	public void RPC_BlackHoleOpen(Vector3 at, RpcInfo info = default(RpcInfo))
	{
	}

	private static byte Byte(float v)
	{
		return 0;
	}

	public static int PackFingers(HandPoser p)
	{
		return 0;
	}

	private static int SentFingers(HandPoser p)
	{
		return 0;
	}

	public static byte TornBit(ApePart part)
	{
		return 0;
	}

	public static byte TornMask(Dismemberment d)
	{
		return 0;
	}

	public void ShowFingers(int left, int right)
	{
	}

	public void ShowTorn(byte mask)
	{
	}

	private void OffHere(ApePart part)
	{
	}

	public static void PartOff(Dismemberment tearing, ApePart part, bool sawn, Vector4 plane, Vector3 fling)
	{
	}

	private Vector4 SawPlaneOf(ApePart part)
	{
		return default;
	}

	public static bool SawPlane(Vector4 p, out GillaRip.Along along)
	{
		along = default;
		return false;
	}

	private void SawnHere()
	{
	}

	private void SendSawn(Dismemberment[] copies)
	{
	}

	private bool SawnAlong(ApePart part, out GillaRip.Along along)
	{
		along = default;
		return false;
	}

	private Vector3 Fling(ApePart part)
	{
		return default;
	}

	private bool <Spawned>b__331_0()
	{
		return false;
	}

	internal static bool <NearEnough>g__Close|366_0(Transform t, ref <>c__DisplayClass366_0 P_1)
	{
		return false;
	}

	internal static bool <NearEnough>g__Hand|366_1(bool right, ref <>c__DisplayClass366_0 P_1)
	{
		return false;
	}

	internal static bool <MayHandleBody>g__Close|472_0(Transform t, ref <>c__DisplayClass472_0 P_1)
	{
		return false;
	}

	private Transform <ShowLivCam>b__557_0(bool right)
	{
		return null;
	}

	internal static void <ShowFingers>g__Unpack|569_0(int packed, HandPoser p)
	{
	}

	public override void CopyBackingFieldsToState(bool P_0)
	{
	}

	public override void CopyStateToBackingFields()
	{
	}

	protected static void RPC_Moderated@Invoker3517674563([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Grab@Invoker873923814([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Release@Invoker1293602194([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Finished@Invoker2798545005([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Tear@Invoker2247373746([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawBite@Invoker4200720257([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawThrough@Invoker3620776848([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawCorpse@Invoker1289134156([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SawSlice@Invoker4096729179([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_PunchCorpse@Invoker3110109832([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Punch@Invoker3329399439([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_PunchDown@Invoker3379591832([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Shove@Invoker1764216093([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Stab@Invoker763878695([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Wound@Invoker2606995166([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Crushed@Invoker4183930993([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_DoorPunch@Invoker2682537105([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_HoldDoor@Invoker1434383487([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_LetGoDoor@Invoker1151865083([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_PlaceDoor@Invoker2781664257([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Squished@Invoker2088896971([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Kill@Invoker901276393([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Rip@Invoker2266979699([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Slam@Invoker2902877805([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_Corpse@Invoker432844439([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_BlownApart@Invoker113523396([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_DoorCut@Invoker2943449636([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_PlaceCorpse@Invoker1054713328([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_HoldCorpse@Invoker955573880([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_TearCorpse@Invoker3495895456([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_RipCorpse@Invoker3513595786([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_LetGoCorpse@Invoker2198320892([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_HoldPiece@Invoker207817630([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_LetGoPiece@Invoker3057776978([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_BreakGlass@Invoker2009087263([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_SoulYank@Invoker1445121291([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_BlackHoleThrow@Invoker3164731185([In] ref RpcInvokeContext context)
	{
	}

	protected static void RPC_BlackHoleOpen@Invoker2067100931([In] ref RpcInvokeContext context)
	{
	}
}
public class NetworkBootstrap : MonoBehaviour
{
	private sealed class <VerifyProof>d__547 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public string player;

		public string session;

		public string sig;

		public NetworkApe <>4__this;

		public string account;

		private NetworkApe.<>c__DisplayClass547_0 <>8__1;

		public string nick;

		public string room;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <VerifyProof>d__547(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public enum Lobby
	{
		// error: enumerator has no value
		Regular,
		// error: enumerator has no value
		Monster,
		// error: enumerator has no value
		Splash
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Dismemberment.Part> <>9__142_0;

		internal bool <Start>b__142_0(Dismemberment.Part p)
		{
			return false;
		}
	}

	private sealed class <>c__DisplayClass148_0
	{
		public TaskCompletionSource<string> ticket;

		internal void <FetchTicket>b__0(bool ok, string fresh)
		{
		}
	}

	private sealed class <>c__DisplayClass185_0
	{
		public string prefix;

		internal string <JoinCore>b__0()
		{
			return null;
		}
	}

	private sealed class <CloseWhenMaster>d__140 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public NetworkBootstrap <>4__this;

		public string room;

		private float <until>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <CloseWhenMaster>d__140(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <Disconnect>d__182 : !!0
	{
		public int <>1__state;

		public AsyncVoidMethodBuilder <>t__builder;

		public NetworkBootstrap <>4__this;

		private int <mine>5__2;

		private TaskAwaiter <>u__1;

		private void MoveNext()
		{
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	private sealed class <FetchTicket>d__148 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public TaskCompletionSource<string> ticket;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <FetchTicket>d__148(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <Join>d__184 : !!0
	{
		public int <>1__state;

		public AsyncVoidMethodBuilder <>t__builder;

		public string code;

		public NetworkBootstrap <>4__this;

		public Lobby kind;

		public bool probe;

		private int <turnBefore>5__2;

		private TaskAwaiter <>u__1;

		private void MoveNext()
		{
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	private sealed class <JoinAfterAuth>d__144 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public NetworkBootstrap <>4__this;

		private float <nextLogin>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <JoinAfterAuth>d__144(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	private struct <JoinCore>d__185 : !!0
	{
		public int <>1__state;

		public AsyncTaskMethodBuilder <>t__builder;

		public NetworkBootstrap <>4__this;

		public string code;

		public Lobby kind;

		public bool probe;

		private <>c__DisplayClass185_0 <>8__1;

		private bool <ownRoom>5__2;

		private int <mine>5__3;

		private string <cameFrom>5__4;

		private bool <goingPublic>5__5;

		private string <kindCode>5__6;

		private Dictionary<string, SessionProperty> <properties>5__7;

		private bool <voiced>5__8;

		private StartGameResult <result>5__9;

		private string <failure>5__10;

		private NetworkRunner <mineRunner>5__11;

		private int <startWait>5__12;

		private TaskAwaiter <>u__1;

		private TaskCompletionSource<string> <ticket>5__13;

		private TaskAwaiter<Task> <>u__2;

		private Task<StartGameResult> <starting>5__14;

		private void MoveNext()
		{
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	private sealed class <JoinOnceCleared>d__143 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public NetworkBootstrap <>4__this;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <JoinOnceCleared>d__143(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public NetworkObject apePrefab;

	public string roomName;

	public const int NetVersion = default(int);

	public const int PublicCodeLength = default(int);

	private const float StrangeRoomFor = default(float);

	public const string CodeChars = null;

	public static int TestRoomSize;

	public static int FullRoomsMet;

	public const string PlayTestRooms = null;

	public Transform head;

	public Transform leftHand;

	public Transform rightHand;

	public ApeColor localColor;

	public MicLevel mic;

	public HandPoser fingersL;

	public HandPoser fingersR;

	public DismemberGroup tearing;

	public Recorder voice;

	private static NetworkBootstrap <Instance>k__BackingField;

	private string <RoomLabel>k__BackingField;

	private static string signInSaid;

	private static string signInWhy;

	private static string loginWhy;

	private static string <LoginDetail>k__BackingField;

	private string <JoinDetail>k__BackingField;

	private string joinWhy;

	public static FusionAppSettings TestAppSettings;

	private Lobby <Kind>k__BackingField;

	private string <WaitingCode>k__BackingField;

	private Lobby <WaitingKind>k__BackingField;

	private const string KindProperty = null;

	private const string HomeProperty = null;

	private bool <Joining>k__BackingField;

	public const float SettleSeconds = default(float);

	private float joinedAt;

	private const string PlayerIdKey = null;

	private static string playerId;

	private NetworkRunner runner;

	private string joining;

	private string queued;

	private Lobby queuedKind;

	private bool waitingOnAuth;

	private string pendingCode;

	private string carrying;

	private Lobby carryingHome;

	private string probeBack;

	private int fullTries;

	private bool freshPublic;

	private const int MostFullTries = default(int);

	private static readonly System.Random pick;

	private bool micAllowed;

	private float micLookAt;

	private const float CloseWaits = default(float);

	private bool <RoomClosedForTest>k__BackingField;

	private const float ReloginFirst = default(float);

	private const float ReloginEvery = default(float);

	private bool wasIn;

	private bool rejoining;

	private Lobby rejoinKind;

	private string rejoinCode;

	private float rejoinAt;

	private float rejoinWait;

	private bool quitting;

	private const float RejoinFirst = default(float);

	private const float RejoinMost = default(float);

	private const int ShutdownWait = default(int);

	private const int TicketWait = default(int);

	private const int StartWait = default(int);

	public static int TestStartWait;

	public static bool TestJoinThrows;

	private const float IdleRetry = default(float);

	private const float JoiningMost = default(float);

	private float idleSince;

	private float joiningSince;

	private bool authWas;

	private int joinTurn;

	public static bool ShiftAuthNeeded => false;

	public static string RoomTag => null;

	private static bool InPlayTest => false;

	public static NetworkBootstrap Instance
	{
		get
		{
			return <Instance>k__BackingField;
		}
		private set
		{
			<Instance>k__BackingField = value;
		}
	}

	public string RoomLabel
	{
		get
		{
			return <RoomLabel>k__BackingField;
		}
		private set
		{
			<RoomLabel>k__BackingField = value;
		}
	}

	public string OfflineWhy => null;

	public static string LoginDetail
	{
		get
		{
			return <LoginDetail>k__BackingField;
		}
		private set
		{
			<LoginDetail>k__BackingField = value;
		}
	}

	public string JoinDetail
	{
		get
		{
			return <JoinDetail>k__BackingField;
		}
		private set
		{
			<JoinDetail>k__BackingField = value;
		}
	}

	public bool IsPublicRoom => false;

	public string RoomName => null;

	public Lobby Kind
	{
		get
		{
			return <Kind>k__BackingField;
		}
		private set
		{
			<Kind>k__BackingField = value;
		}
	}

	public string KindLabel => null;

	public Lobby Going => (Lobby)0;

	public string WaitingCode
	{
		get
		{
			return <WaitingCode>k__BackingField;
		}
		private set
		{
			<WaitingCode>k__BackingField = value;
		}
	}

	public Lobby WaitingKind
	{
		get
		{
			return <WaitingKind>k__BackingField;
		}
		private set
		{
			<WaitingKind>k__BackingField = value;
		}
	}

	public string RoomCode => null;

	private string Prefix => null;

	public bool Joining
	{
		get
		{
			return <Joining>k__BackingField;
		}
		private set
		{
			<Joining>k__BackingField = value;
		}
	}

	public NetworkRunner Runner => null;

	public int PlayerCount => 0;

	public bool Settled => false;

	public static string PlayerId => null;

	public bool RoomClosedForTest
	{
		get
		{
			return <RoomClosedForTest>k__BackingField;
		}
		private set
		{
			<RoomClosedForTest>k__BackingField = value;
		}
	}

	public bool Rejoining => false;

	public bool RejoinsByCode => false;

	public static string KindCode(Lobby kind)
	{
		return null;
	}

	private static string Carried(Lobby kind)
	{
		return null;
	}

	private static Lobby? CarriedKind(string code)
	{
		return null;
	}

	public static string Shown(string code)
	{
		return null;
	}

	public static Lobby KindOf(string code)
	{
		return (Lobby)0;
	}

	public static string NewPublicCode()
	{
		return null;
	}

	public static bool IsGamesPublicRoom(string session)
	{
		return false;
	}

	private static string SigningInWhy()
	{
		return null;
	}

	public static string BanSaid()
	{
		return null;
	}

	private static string KickSaid()
	{
		return null;
	}

	public static string SignInWhy(string problem)
	{
		return null;
	}

	private static string ReachWhy(string p)
	{
		return null;
	}

	private static void ForgetWhy()
	{
	}

	public static void NoteLogin(ShiftAuth.Outcome outcome)
	{
	}

	public static string LoginWhy(ShiftAuth.FailKind kind, string error, long httpCode = default(long), string httpError = null)
	{
		return null;
	}

	private static string LoginReachWhy(long code, string error)
	{
		return null;
	}

	private static string Words(string said, int most)
	{
		return null;
	}

	public static string JoinWhy(ShutdownReason reason, string message)
	{
		return null;
	}

	private static bool Has(string text, string word)
	{
		return false;
	}

	public static string LabelOf(Lobby kind)
	{
		return null;
	}

	public string CarriedTo(Lobby kind)
	{
		return null;
	}

	public string TakeWaiting(Lobby kind)
	{
		return null;
	}

	private Lobby RoomKind(Lobby otherwise)
	{
		return (Lobby)0;
	}

	private Lobby HomeOf(Lobby otherwise)
	{
		return (Lobby)0;
	}

	public static void SetPlayerId(string id)
	{
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnAuthLost()
	{
	}

	public void Kick()
	{
	}

	public void CloseRoom(string room)
	{
	}

	private IEnumerator CloseWhenMaster(string room)
	{
		return null;
	}

	public void KickFromRoom()
	{
	}

	private void Start()
	{
	}

	private IEnumerator JoinOnceCleared()
	{
		return null;
	}

	private IEnumerator JoinAfterAuth()
	{
		return null;
	}

	private static void Relogin()
	{
	}

	private IEnumerator FetchTicket(TaskCompletionSource<string> ticket)
	{
		return null;
	}

	public static AuthenticationValues TicketAuth(string ticket)
	{
		return null;
	}

	private void VoiceToMic()
	{
	}

	private void Update()
	{
	}

	private void RetryLater(Lobby kind, string code)
	{
	}

	public void RejoinPublicInstead()
	{
	}

	private void OnApplicationQuit()
	{
	}

	private void WatchForDrop()
	{
	}

	private static Task Leave(NetworkRunner r, string what)
	{
		return null;
	}

	public void JoinRoom(string code)
	{
	}

	public void Disconnect()
	{
	}

	public void JoinLobby(Lobby kind, string code)
	{
	}

	private void Join(Lobby kind, string code, bool probe = default(bool))
	{
	}

	private Task JoinCore(Lobby kind, string code, bool probe)
	{
		return null;
	}
}
public static class PixelFont
{
	public const int W = default(int);

	public const int H = default(int);

	public const string AtlasChars = null;

	public const int AtlasCell = default(int);

	public const int AtlasCols = default(int);

	private static readonly Dictionary<char, byte[]> glyphs;

	public static bool Lit(char c, int x, int y)
	{
		return false;
	}

	public static int Measure(string text, int scale = default(int))
	{
		return 0;
	}

	public static void Draw(Color32[] px, int w, int h, int x, int y, string text, Color32 top, Color32 bottom)
	{
	}

	public static void Draw(Color32[] px, int w, int h, int x, int y, string text, Color32 colour, int scale = default(int))
	{
	}

	public static void Fill(Color32[] px, int w, int h, int x, int y, int rw, int rh, Color32 colour)
	{
	}

	public static Color32[] AtlasPixels(out int w, out int h)
	{
		w = default;
		h = default;
		return null;
	}

	public static Rect AtlasRect(char c, int atlasW, int atlasH)
	{
		return default;
	}
}
public class PixelLabel : MonoBehaviour
{
	public string text;

	public int width;

	public int height;

	public int scale;

	public Color32 colour;

	public Color32 accent;

	public Color32 background;

	public bool repeat;

	private static readonly int BaseMap;

	private Texture2D tex;

	private MaterialPropertyBlock block;

	private void OnEnable()
	{
	}

	public void Redraw()
	{
	}

	private void OnDestroy()
	{
	}

	private static void Kill(UnityEngine.Object o)
	{
	}
}
public class PocketBlackHole : MonoBehaviour, !!1
{
	public Transform orb;

	public Transform ring;

	public GameObject field;

	public float throwSpeed;

	public AudioClip[] throws;

	public AudioClip[] opens;

	public AudioClip[] bursts;

	public AudioClip hum;

	private bool live;

	private Vector3 orbRest;

	private float phase;

	private static PocketBlackHole prefab;

	private static readonly List<BlackHoleFlight> flying;

	public void Live()
	{
	}

	public void Taken(int h)
	{
	}

	public bool LetGo(Vector3 velocity)
	{
		return false;
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private static PocketBlackHole Prefab()
	{
		return null;
	}

	public static void ShowThrow(NetworkApe by, Vector3 from, Vector3 velocity, float size)
	{
	}

	public static void Open(NetworkApe by, Vector3 at)
	{
	}

	private static void Launch(PocketBlackHole look, Vector3 from, Vector3 velocity, NetworkApe by, float size)
	{
	}

	private static CosmeticCatalog.Entry Entry(PocketBlackHole look)
	{
		return null;
	}
}
public class BlackHoleFlight : MonoBehaviour
{
	private const float Flies = default(float);

	private const float Waits = default(float);

	private int <Owner>k__BackingField;

	private Vector3 velocity;

	private float t;

	private bool mine;

	private bool stopped;

	private Transform model;

	private Transform ring;

	private int mask;

	public int Owner
	{
		get
		{
			return <Owner>k__BackingField;
		}
		private set
		{
			<Owner>k__BackingField = value;
		}
	}

	public void Begin(PocketBlackHole look, GameObject display, Vector3 v, NetworkApe by)
	{
	}

	private static string Path(Transform root, Transform t)
	{
		return null;
	}

	private void Update()
	{
	}

	private void Stop()
	{
	}
}
public class BlackHoleField : MonoBehaviour
{
	private const float Grow = default(float);

	private const float Pull = default(float);

	private const float Shut = default(float);

	private const float Radius = default(float);

	private float t;

	private bool mine;

	private bool burst;

	private PocketBlackHole look;

	private Transform horizon;

	private Transform disc;

	private ParticleSystem swirl;

	private Light glow;

	private AudioSource hum;

	private float glowMax;

	private readonly List<Rigidbody> caught;

	private readonly HashSet<Rigidbody> gravityOff;

	public void Begin(PocketBlackHole p, bool yours)
	{
	}

	private void Update()
	{
	}

	private void FixedUpdate()
	{
	}

	private void Burst()
	{
	}

	private void OnDestroy()
	{
	}
}
public class PressKey : MonoBehaviour
{
	public string id;

	public Transform[] fingertips;

	public float fingerRadius;

	public float hover;

	public float travel;

	public Renderer[] caps;

	public Material pressedMaterial;

	private Action<PressKey> m_Pressed;

	public Func<PressKey, int, bool> Allow;

	private const float MinDownTime = default(float);

	private const float Release = default(float);

	private const float DepthBelow = default(float);

	private const float NearEnough = default(float);

	private static AudioClip click;

	private static AudioSource voice;

	private static int lastPress;

	private static Transform[] shared;

	private Vector3 rest;

	private BoxCollider box;

	private Material[][] upMaterials;

	private Material[][] downMaterials;

	private bool touching;

	private bool shownDown;

	private float depth;

	private float heldUntil;

	private float nextBorrow;

	public bool IsDown => false;

	public event Action<PressKey> Pressed
	{
		add
		{
		}
		remove
		{
		}
	}

	private static void ForgetShared()
	{
	}

	private void Awake()
	{
	}

	private void Update()
	{
	}

	private bool FingerNear()
	{
		return false;
	}

	private bool Borrow()
	{
		return false;
	}

	private static bool Pointing(Transform[] tips)
	{
		return false;
	}

	private int TouchingHand(float slack)
	{
		return 0;
	}

	public void Click()
	{
	}

	private void Press(int hand)
	{
	}

	private void ShowDown(bool down)
	{
	}

	private static void Sound(Vector3 at)
	{
	}

	private static AudioClip ClickSound()
	{
		return null;
	}
}
public class RipButton : MonoBehaviour
{
	[StructLayout((LayoutKind)3)]
	private struct <Leave>d__180 : !!0
	{
		public int <>1__state;

		public AsyncTaskMethodBuilder <>t__builder;

		public NetworkRunner r;

		public string what;

		private Task <done>5__2;

		private TaskAwaiter<Task> <>u__1;

		private void MoveNext()
		{
		}

		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}
	}

	public ScreenFont.Action action;

	public DismemberGroup group;

	public Transform[] hands;

	public float radius;

	private float cooldown;

	private Vector3 baseScale;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Click()
	{
	}

	private void Press()
	{
	}
}
public sealed class ScreenFont
{
	public enum Action
	{
		// error: enumerator has no value
		TearLeftArm,
		// error: enumerator has no value
		TearRightArm,
		// error: enumerator has no value
		TearHead,
		// error: enumerator has no value
		ResetAll
	}

	private struct Glyph
	{
		public int advance;

		public int x;

		public int y;

		public int w;

		public int h;

		public int[] rows;
	}

	public readonly int size;

	public readonly int ascent;

	public readonly int descent;

	public readonly int cap;

	private readonly Dictionary<char, Glyph> glyphs;

	private readonly Glyph space;

	public ScreenFont(string baked)
	{
	}

	private Glyph Find(char c)
	{
		return default;
	}

	public int Measure(string text, int scale = default(int))
	{
		return 0;
	}

	public int Draw(Color32[] px, int w, int h, int x, int y, string text, [In] ref ShiftAuth.Style s)
	{
		return 0;
	}

	public int DrawCentred(Color32[] px, int w, int h, int cx, int y, string text, [In] ref ShiftAuth.Style s)
	{
		return 0;
	}

	private void Pass(Color32[] px, int w, int h, int x, int y, string text, [In] ref ShiftAuth.Style s, int scale, int width, int offset, Color32 solid)
	{
	}

	public static Color32 Gradient(Color32[] stops, float t)
	{
		return default;
	}
}
public static class ShiftAuth
{
	public struct Style
	{
		public int scale;

		public float slant;

		public bool bold;

		public Color32[] colours;

		public bool along;

		public Color32 shadow;
	}

	public enum FailKind
	{
		// error: enumerator has no value
		None,
		// error: enumerator has no value
		Network,
		// error: enumerator has no value
		VersionMismatch,
		// error: enumerator has no value
		SecurityViolation,
		// error: enumerator has no value
		Banned,
		// error: enumerator has no value
		AlreadyIn,
		// error: enumerator has no value
		Slow
	}

	public struct Outcome
	{
		public bool Success;

		public string Error;

		public FailKind Kind;
	}

	private sealed class PeerNote
	{
		public string sid;

		public string sig;

		public bool good;

		public float until;

		public float askedAt;
	}

	[Serializable]
	private class NonceBody
	{
		public string appId;
	}

	[Serializable]
	private class NonceReply
	{
		public bool ok;

		public string reason;

		public string category;

		public string nonce;
	}

	[Serializable]
	private class ChallengeBody
	{
		public string appId;

		public string build;

		public string version;

		public string manifestHash;

		public string nonce;

		public string devKey;
	}

	[Serializable]
	private class ChallengeReply
	{
		public bool ok;

		public string reason;

		public string category;
	}

	[Serializable]
	private class LoginBody
	{
		public string appId;

		public string clientId;

		public string metaUserId;

		public string displayName;

		public string build;

		public string platform;

		public string version;

		public string nonce;

		public string attestationToken;

		public string nativeFlags;

		public string attestError;

		public string teePub;

		public string teeSig;

		public string teeKeyId;

		public string teeHwSig;

		public string pfSessionTicket;

		public string devKey;
	}

	[Serializable]
	private class LoginReply
	{
		public bool ok;

		public string reason;

		public string category;

		public string token;

		public string sessionId;

		public string sessionSecret;

		public string challenge;

		public string playFabId;

		public string username;

		public string photonTicket;

		public string metaSig;

		public string assetKey;

		public bool hwReenroll;
	}

	[Serializable]
	private class HwEnrollBody
	{
		public string appId;

		public string nonce;

		public string metaUserId;

		public string[] chain;
	}

	[Serializable]
	private class HwEnrollReply
	{
		public bool ok;

		public string reason;

		public string keyId;

		public int securityLevel;
	}

	[Serializable]
	private class SessionBody
	{
		public string appId;

		public string token;
	}

	[Serializable]
	private class HeartbeatReply
	{
		public bool ok;

		public string reason;

		public string category;

		public string banReason;

		public bool alive;

		public bool rotated;

		public string token;

		public string sessionSecret;

		public string challenge;

		public bool requiresReAttestation;
	}

	[Serializable]
	private class TicketReply
	{
		public bool ok;

		public string reason;

		public string photonTicket;

		public string sessionId;
	}

	[Serializable]
	private class VerifyBody
	{
		public string appId;

		public string token;

		public string pfid;

		public string sid;

		public string sig;
	}

	[Serializable]
	private class VerifyReply
	{
		public bool ok;

		public bool valid;
	}

	[Serializable]
	private class ReportBody
	{
		public string appId;

		public string token;

		public string kind;

		public string reason;

		public string details;

		public string targetPlayFabId;

		public string targetName;

		public string roomName;
	}

	private sealed class Driver : MonoBehaviour
	{
	}

	private enum Beat
	{
		// error: enumerator has no value
		Transient,
		// error: enumerator has no value
		GoneSoft,
		// error: enumerator has no value
		GoneHard,
		// error: enumerator has no value
		Banned,
		// error: enumerator has no value
		UpdateRequired,
		// error: enumerator has no value
		Revoked
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Action<bool, string> <>9__138_3;

		public static Action<bool, string> <>9__159_0;

		internal void <AuthenticateOnce>b__138_3(bool ok, string body)
		{
		}

		internal void <ReportKick>b__159_0(bool ok, string body)
		{
		}
	}

	private sealed class <>c__DisplayClass133_0
	{
		public string userId;

		public string userName;

		internal void <Startup>b__0(string id)
		{
		}

		internal void <Startup>b__1(string name)
		{
		}
	}

	private sealed class <>c__DisplayClass134_0
	{
		public Action<string> setId;

		public Action<string> setName;

		public bool finished;

		public Callback <>9__2;

		internal void <FetchMetaUser>b__0()
		{
		}

		internal void <FetchMetaUser>b__2(Message<User> msg)
		{
		}
	}

	private sealed class <>c__DisplayClass134_1
	{
		public Action getUser;

		public <>c__DisplayClass134_0 CS$<>8__locals1;

		internal void <FetchMetaUser>b__1(Message<PlatformInitialize> init)
		{
		}
	}

	private sealed class <>c__DisplayClass135_0
	{
		public Outcome result;

		internal void <Connect>b__0(Outcome o)
		{
		}
	}

	private sealed class <>c__DisplayClass136_0
	{
		public Outcome res;

		internal void <Authenticate>b__0(Outcome o)
		{
		}
	}

	private sealed class <>c__DisplayClass138_0
	{
		public string error;

		public string category;

		public string nonce;

		public string attestation;

		public string attestError;

		public bool attested;

		public LoginReply login;

		internal void <AuthenticateOnce>b__0(bool ok, string body)
		{
		}

		internal void <AuthenticateOnce>b__1(bool ok, string body)
		{
		}

		internal void <AuthenticateOnce>b__2(Message<string> msg)
		{
		}

		internal void <AuthenticateOnce>b__4(bool ok, string body)
		{
		}
	}

	private sealed class <>c__DisplayClass146_0
	{
		public int mine;
	}

	private sealed class <>c__DisplayClass146_1
	{
		public long status;

		public float serverWait;

		public string reason;

		public string category;

		public string banReason;

		public bool alive;

		public bool reattest;

		public int epoch;

		public <>c__DisplayClass146_0 CS$<>8__locals1;

		internal void <HeartbeatLoop>b__0(bool ok, string body)
		{
		}
	}

	private sealed class <>c__DisplayClass146_2
	{
		public Outcome renew;

		internal void <HeartbeatLoop>b__1(Outcome o)
		{
		}
	}

	private sealed class <>c__DisplayClass158_0
	{
		public float serverWait;

		public bool got;

		public string fresh;

		internal void <RefreshPhotonTicket>b__0(bool ok, string body)
		{
		}
	}

	private sealed class <>c__DisplayClass160_0
	{
		public PeerNote mine;

		public Action<bool> done;

		internal void <VerifyPeer>b__0(bool ok, string body)
		{
		}
	}

	private sealed class <>c__DisplayClass172_0
	{
		public string apkPath;

		public string fallback;

		internal string <Init>b__0()
		{
			return null;
		}
	}

	private sealed class <>c__DisplayClass178_0
	{
		public string hwNonce;

		public string enrolled;

		internal void <EnsureHwKey>b__0(bool ok, string body)
		{
		}

		internal void <EnsureHwKey>b__1(bool ok, string body)
		{
		}
	}

	private sealed class <Authenticate>d__136 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public Action<Outcome> done;

		public string metaUserId;

		public string displayName;

		private <>c__DisplayClass136_0 <>8__1;

		private long <now>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Authenticate>d__136(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <AuthenticateOnce>d__138 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public Action<Outcome> done;

		public string metaUserId;

		public string displayName;

		private <>c__DisplayClass138_0 <>8__1;

		private float <t>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <AuthenticateOnce>d__138(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <CloseRoutine>d__131 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public float grace;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <CloseRoutine>d__131(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <Connect>d__135 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public string metaUserId;

		public string displayName;

		public Action<Outcome> done;

		private <>c__DisplayClass135_0 <>8__1;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Connect>d__135(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <EnsureHwKey>d__178 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		private <>c__DisplayClass178_0 <>8__1;

		public string metaUserId;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <EnsureHwKey>d__178(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <FetchMetaUser>d__134 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public Action<string> setId;

		public Action<string> setName;

		private <>c__DisplayClass134_0 <>8__1;

		private float <t>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <FetchMetaUser>d__134(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <HeartbeatLoop>d__146 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		private <>c__DisplayClass146_0 <>8__1;

		private <>c__DisplayClass146_1 <>8__2;

		private <>c__DisplayClass146_2 <>8__3;

		private int <refusals>5__2;

		private int <misses>5__3;

		private float <lastBeatEnd>5__4;

		private float <notBefore>5__5;

		private float <nextBeatAt>5__6;

		private bool <photonSaidNo>5__7;

		private float <until>5__8;

		private int <tries>5__9;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <HeartbeatLoop>d__146(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <PlainPost>d__188 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public string path;

		public string body;

		public Action<bool, string> done;

		private UnityWebRequest <request>5__2;

		private float <began>5__3;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <PlainPost>d__188(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <RefreshPhotonTicket>d__158 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public Action<bool, string> done;

		private <>c__DisplayClass158_0 <>8__1;

		private string <forSession>5__2;

		private int <epoch>5__3;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <RefreshPhotonTicket>d__158(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <ReportKick>d__159 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		public string targetPlayFabId;

		public string targetName;

		public string reason;

		public string details;

		public string roomName;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <ReportKick>d__159(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <SignedPost>d__191 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public Action<bool, string> done;

		public string body;

		public string path;

		public bool verifyReply;

		private string <tokenAsked>5__2;

		private string <requestNonce>5__3;

		private string <signingSecret>5__4;

		private UnityWebRequest <request>5__5;

		private float <began>5__6;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <SignedPost>d__191(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void <>m__Finally1()
		{
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <Startup>d__133 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		private <>c__DisplayClass133_0 <>8__1;

		public Action<Outcome> done;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <Startup>d__133(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <VerifyPeer>d__160 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public Action<bool> done;

		public string pfid;

		public string sid;

		public string sig;

		private <>c__DisplayClass160_0 <>8__1;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <VerifyPeer>d__160(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private sealed class <WaitForBuildHash>d__173 : !!1, !!0, !!1
	{
		private int <>1__state;

		private object <>2__current;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <WaitForBuildHash>d__173(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	public const string AppId = null;

	public const string Build = null;

	private const int LockoutSeconds = default(int);

	private const string LockKey = null;

	public static bool IsLoggedIn;

	public static bool IsOffline;

	public static string PlayerId;

	public static string Username;

	public static string MetaUserId;

	public static string SessionId;

	public static string PhotonTicket;

	public static string MetaSig;

	public static string AssetKey;

	public static string PlayFabTicket;

	public static Func<bool, IEnumerator> FreshTicket;

	private static bool ticketTurnedDown;

	public static string LastHttp;

	public static long LastHttpCode;

	public static string LastHttpError;

	public const string DevKeyPref = null;

	private static Action m_OnReady;

	private static Action m_OnSessionLost;

	public static FailKind LostKind;

	public static string LostReason;

	private static readonly byte[] cipherKey;

	private static readonly byte[] hostCipher;

	private static readonly byte[] hostFingerprint;

	private static string baseUrl;

	private static bool hostBad;

	private static bool started;

	private static int heartbeats;

	private static int trustState;

	private static string token;

	private static string secret;

	private static string challenge;

	private static string deviceId;

	private static string deviceHash;

	private static string buildHash;

	private static string lastDisplayName;

	private static long sequence;

	private static long nextTry;

	private static bool authBusy;

	private static int failStreak;

	private static FailKind waitKind;

	private static bool sending;

	private static Task<string> buildHashJob;

	private static MonoBehaviour driver;

	private static float sendingSince;

	private static long lastStatus;

	private static float retryAfter;

	private static int sessionEpoch;

	private static readonly Dictionary<string, PeerNote> peerOk;

	private static float peerHoldUntil;

	private static float peerNextSlot;

	private static readonly Dictionary<string, float> reportSeen;

	private static float reportNextSlot;

	private static long ticketAt;

	private static float ticketNextTry;

	private static float ticketLastAsk;

	private static float ticketBusySince;

	private static int ticketUses;

	private static int ticketFailures;

	private static bool ticketBusy;

	private static string ticketFor;

	private static float hwRetryAt;

	private const float HeartbeatMinGap = default(float);

	private const float AskNowGap = default(float);

	private const float HeartbeatJitter = default(float);

	private const float RetryBase = default(float);

	private const float HeartbeatRetryCap = default(float);

	private const float RetryAfterMost = default(float);

	private const float LoginRetryAfterMost = default(float);

	private const float TicketFreshFor = default(float);

	private const int TicketUsesMost = default(int);

	private const float TicketMinGap = default(float);

	private const float TicketRetryBase = default(float);

	private const float TicketRetryCap = default(float);

	private const float PeerGoodFor = default(float);

	private const float PeerBadFor = default(float);

	private const float PeerMinGap = default(float);

	private const float PeerSpacing = default(float);

	private const float PeerQueueMost = default(float);

	private const float PeerHoldMin = default(float);

	private const float PeerHoldSpread = default(float);

	private const int PeerCacheMost = default(int);

	private const float ReportSpacing = default(float);

	private const float ReportQueueMost = default(float);

	private const float ReportDuplicateFor = default(float);

	private const int ReportSeenMost = default(int);

	private const float HwRetryEvery = default(float);

	private static float lastTried;

	private static float attemptSince;

	private const float AttemptMost = default(float);

	private const float StaleSeconds = default(float);

	private const float RenewSpread = default(float);

	private const float RenewFirst = default(float);

	private const float RenewMost = default(float);

	private const float TrustEvery = default(float);

	private const int HeartbeatTicks = default(int);

	public const string NoAnswer = null;

	private static bool askNow;

	private static int refusedAlive;

	private const float RenewScale = default(float);

	private const string HwAlias = null;

	private const string HwIdKey = null;

	private const int HwPurposeSign = default(int);

	private static string hwKeyId;

	public static bool HasDevKey => false;

	private static string DevKey => null;

	public static bool Trusted => false;

	public static event Action OnReady
	{
		add
		{
		}
		remove
		{
		}
	}

	public static event Action OnSessionLost
	{
		add
		{
		}
		remove
		{
		}
	}

	public static bool TicketRefusal(string error)
	{
		return false;
	}

	public static void RecheckTrust()
	{
	}

	public static void Begin(Action<Outcome> done = null)
	{
	}

	public static void Begin(string metaUserId, string displayName, Action<Outcome> done = null)
	{
	}

	private static bool Boot(Action<Outcome> done)
	{
		return false;
	}

	private static void EnsureDriver()
	{
	}

	private static bool IsLockedOut(out int remaining)
	{
		remaining = default;
		return false;
	}

	private static void LockAndClose()
	{
	}

	private static void CloseGame(float grace)
	{
	}

	private static IEnumerator CloseRoutine(float grace)
	{
		return null;
	}

	public static bool LocalTamper(string error)
	{
		return false;
	}

	private static IEnumerator Startup(Action<Outcome> done)
	{
		return null;
	}

	private static IEnumerator FetchMetaUser(Action<string> setId, Action<string> setName)
	{
		return null;
	}

	private static IEnumerator Connect(string metaUserId, string displayName, Action<Outcome> done)
	{
		return null;
	}

	private static IEnumerator Authenticate(string metaUserId, string displayName, Action<Outcome> done)
	{
		return null;
	}

	private static int WaitFor(FailKind kind, int n)
	{
		return 0;
	}

	private static IEnumerator AuthenticateOnce(string metaUserId, string displayName, Action<Outcome> done)
	{
		return null;
	}

	private static Beat JudgeBeat(long status, string reason, string category)
	{
		return (Beat)0;
	}

	private static float Backoff(int failures, float baseSeconds, float capSeconds)
	{
		return 0f;
	}

	private static float RetryAfterOf(UnityWebRequest request)
	{
		return 0f;
	}

	private static float BeatInterval()
	{
		return 0f;
	}

	private static bool BeatDue(float nextBeatAt, float notBefore, float lastBeatEnd)
	{
		return false;
	}

	private static IEnumerator WaitTrying(float seconds, int mine)
	{
		return null;
	}

	private static IEnumerator HeartbeatLoop()
	{
		return null;
	}

	public static void TicketRefused(string why)
	{
	}

	private static bool TicketFresh()
	{
		return false;
	}

	public static IEnumerator RefreshPhotonTicket(Action<bool, string> done)
	{
		return null;
	}

	public static IEnumerator ReportKick(string targetPlayFabId, string targetName, string reason, string details, string roomName)
	{
		return null;
	}

	public static IEnumerator VerifyPeer(string pfid, string sid, string sig, Action<bool> done)
	{
		return null;
	}

	public static FailKind Classify(string reason, string category)
	{
		return (FailKind)0;
	}

	private static Outcome Failure(string error, string category)
	{
		return default;
	}

	public static void SessionRefused(string why)
	{
	}

	private static void Logout()
	{
	}

	private static string Server()
	{
		return null;
	}

	private static bool Tampered()
	{
		return false;
	}

	public static string LoadedText(string maps)
	{
		return null;
	}

	private static bool HasNativeHook()
	{
		return false;
	}

	private static string NativeSignals()
	{
		return null;
	}

	private static bool IsDebuggableBuild()
	{
		return false;
	}

	private static bool HasModLoader()
	{
		return false;
	}

	private static void Init()
	{
	}

	private static IEnumerator WaitForBuildHash()
	{
		return null;
	}

	private static IEnumerator EnsureHwKey(string metaUserId)
	{
		return null;
	}

	private static bool HwHeldOff()
	{
		return false;
	}

	private static void ForgetHwKey()
	{
	}

	private static AndroidJavaObject OpenKeyStore()
	{
		return null;
	}

	private static bool HwKeyExists()
	{
		return false;
	}

	private static string[] MakeHwKey(string nonce)
	{
		return null;
	}

	private static string HwSign(string message)
	{
		return null;
	}

	private static string HwPublicKey()
	{
		return null;
	}

	private static sbyte[] ToJava(byte[] bytes)
	{
		return null;
	}

	private static byte[] FromJava(sbyte[] bytes)
	{
		return null;
	}

	private static IEnumerator PlainPost(string path, string body, Action<bool, string> done)
	{
		return null;
	}

	private static void NoteHttp(string path, UnityWebRequest request, float began, bool ok)
	{
	}

	private static string HttpSaid(string error)
	{
		return null;
	}

	private static IEnumerator SignedPost(string path, string body, Action<bool, string> done, bool verifyReply = default(bool))
	{
		return null;
	}

	private static T FromJson<T>(string json) where T : class
	{
		return null;
	}

	private static string Hash(string text)
	{
		return null;
	}

	private static string Hmac(string key, string message)
	{
		return null;
	}

	private static string ToHex(byte[] bytes)
	{
		return null;
	}
}
public class ApeIdle : MonoBehaviour
{
	public float amount;

	public float speed;

	private Transform spine;

	private Transform neck;

	private Transform head;

	private Transform armL;

	private Transform armR;

	private Transform foreL;

	private Transform foreR;

	private Quaternion spineRest;

	private Quaternion neckRest;

	private Quaternion headRest;

	private Quaternion armLRest;

	private Quaternion armRRest;

	private Quaternion foreLRest;

	private Quaternion foreRRest;

	private Vector3 rest;

	private float phase;

	private void Awake()
	{
	}

	private void LateUpdate()
	{
	}
}
public class CosmeticTerminal : MonoBehaviour
{
	private sealed class <WaitTrying>d__145 : !!0, !!1, !!0
	{
		private int <>1__state;

		private object <>2__current;

		public float seconds;

		public int mine;

		private float <until>5__2;

		private object System.Collections.Generic.IEnumerator<System.Object>.Current => null;

		private object System.Collections.IEnumerator.Current => null;

		public <WaitTrying>d__145(int <>1__state)
		{
		}

		private void System.IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		private void System.Collections.IEnumerator.Reset()
		{
		}
	}

	private class Tile
	{
		public GameObject root;

		public GameObject model;

		public byte id;

		public int title;

		public int bundle;

		public int outfit;

		public int monster;

		public float pop;

		public Vector2 at;

		public Vector2 to;

		public float k;

		public float kV;

		public Vector2 lean;

		public Vector2 leanV;

		public RectInt place;
	}

	public Renderer screen;

	public Transform tileRoot;

	public ScrollDrum drum;

	public TryOnTube tube;

	public ParticleSystem buyCoins;

	public Transform[] fingertips;

	public TextAsset titleFont;

	public TextAsset textFont;

	public Material wire;

	public Material wirePicked;

	public float wakeRange;

	public AudioClip clickSound;

	public AudioClip hoverSound;

	public AudioClip bootSound;

	public AudioClip offSound;

	public AudioClip buySound;

	public AudioClip errorSound;

	public AudioClip coinSound;

	public AudioClip equipSound;

	public AudioClip sparkleSound;

	public AudioClip toggleSound;

	public AudioClip fillSound;

	private const int W = default(int);

	private const int H = default(int);

	private static readonly int BaseMap;

	private const CosmeticSlot BundleSlot = default(CosmeticSlot);

	private const CosmeticSlot TitleSlot = default(CosmeticSlot);

	private const CosmeticSlot SavedSlot = default(CosmeticSlot);

	private const CosmeticSlot MonsterSlot = default(CosmeticSlot);

	private static readonly (string, CosmeticSlot)[] Categories;

	private static readonly string[] Filters;

	private static readonly RectInt ShowRect;

	private const int CatX = default(int);

	private const int CatY = default(int);

	private const int CatW = default(int);

	private const int CatH = default(int);

	private const int CatStep = default(int);

	private const int CatRows = default(int);

	private const int GridX = default(int);

	private const int GridY = default(int);

	private const int TileW = default(int);

	private const int TileH = default(int);

	private const int TileGap = default(int);

	private const int Cols = default(int);

	private const int Rows = default(int);

	private static readonly RectInt UpRect;

	private static readonly RectInt DownRect;

	private static readonly RectInt CartRect;

	private static readonly RectInt WalletRect;

	private static readonly RectInt ButtonRect;

	private static readonly Color32 Black;

	private static readonly Color32 Scan;

	private static readonly Color32 Line;

	private static readonly Color32 Dim;

	private static readonly Color32 Dark;

	private static readonly Color32 Bright;

	private static readonly Color32 White;

	private static readonly Color32 Warn;

	private static readonly Color32 Grey;

	private static readonly Color32 Coin;

	private static readonly Color32[] Plain;

	private static readonly Color32[] Picked;

	private static readonly Color32[] DimText;

	private static readonly Color32[] Warning;

	private static readonly Color32[] DarkText;

	private const float GlideRate = default(float);

	private const float FrontFrom = default(float);

	private const float FrontWide = default(float);

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private readonly Tile[] tiles;

	private readonly List<Tile> leaving;

	private Color32[] underneath;

	private int glideDir;

	private float catAt;

	private float firstAt;

	private readonly List<byte> shown;

	private readonly List<int> shownBundles;

	private readonly List<int> shownTitles;

	private readonly List<int> shownOutfits;

	private readonly List<int> shownMonsters;

	private readonly byte[] cart;

	private readonly byte[] tryOn;

	private int category;

	private int filter;

	private int scroll;

	private float barAt;

	private int catFirst;

	private byte picked;

	private int pickedBundle;

	private int pickedTitle;

	private int pickedOutfit;

	private int pickedMonster;

	private int deleteArmed;

	private float armedAt;

	private int drumAt;

	private float awake;

	private bool wanted;

	private float holdFill;

	private float banner;

	private float reboot;

	private float pressFlash;

	private string bannerText;

	private bool bannerBad;

	private string hovered;

	private string pressedThing;

	private readonly bool[] down;

	private readonly string[] downOn;

	private bool mouseDown;

	private bool dirty;

	private int lastBalance;

	private Vector3 overAt;

	private float[] tabPush;

	private float[] tabPushV;

	private const float MonsterTileSize = default(float);

	private const float MonsterTileDrop = default(float);

	private const float PopSeconds = default(float);

	private const float PopStagger = default(float);

	private static int MonsterNow => 0;

	private Vector2 Size => default;

	private static bool IsBundles(int c)
	{
		return false;
	}

	private static bool IsTitles(int c)
	{
		return false;
	}

	private static bool IsSaved(int c)
	{
		return false;
	}

	private static bool IsMonsters(int c)
	{
		return false;
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnCoins()
	{
	}

	private void Update()
	{
	}

	private void Touch(float dt)
	{
	}

	private string Hit(Vector2Int at, Vector3 p)
	{
		return null;
	}

	private void Press(string thing, int finger)
	{
	}

	private void SelectCategory(int c, bool fromWheel, int row = default(int))
	{
	}

	private void ClearPick()
	{
	}

	private List<(int, int)> WheelPlaces()
	{
		return null;
	}

	private void SyncDrum()
	{
	}

	private void Rolled(int at)
	{
	}

	private void GlideTabs(float dt)
	{
	}

	private int CountIn(int c)
	{
		return 0;
	}

	private bool Shows(bool own)
	{
		return false;
	}

	private void Unequip()
	{
	}

	private void Pick(byte id)
	{
	}

	private void PickBundle(int i)
	{
	}

	private void PickOutfit(int k)
	{
	}

	private void DeleteOutfit(int k)
	{
	}

	private void PickMonster(int m)
	{
	}

	private void PickTitle(int t)
	{
	}

	private void Hold(float dt, int finger)
	{
	}

	private string ButtonAction(out bool ok)
	{
		ok = default;
		return null;
	}

	private bool WearingHere()
	{
		return false;
	}

	private void Act(string action)
	{
	}

	private void Banner(string s, bool bad)
	{
	}

	private int CartTotal()
	{
		return 0;
	}

	private void UpdateTryOn()
	{
	}

	private void Refill()
	{
	}

	private (byte, int, int, int, int) Wanted(int i)
	{
		return default;
	}

	private void GlideTiles(int dir)
	{
	}

	private int MaxScroll()
	{
		return 0;
	}

	private static bool Has(Tile t)
	{
		return false;
	}

	private Tile MakeTile(int i)
	{
		return null;
	}

	private void Fill(Tile t, byte id)
	{
	}

	private void FillMonster(Tile t)
	{
	}

	private void ShowTiles(float on, float dt)
	{
	}

	private void ShowTile(Tile t, RectInt place, float on, float dt)
	{
	}

	private bool IsPicked(Tile t)
	{
		return false;
	}

	private void PushTab(int c)
	{
	}

	private void Tabs(float dt)
	{
	}

	private static void Spring(ref float p, ref float v, float target, float w, float z, float dt)
	{
	}

	private static void Spring2(ref Vector2 p, ref Vector2 v, Vector2 target, float w, float z, float dt)
	{
	}

	private static float Elastic(float k)
	{
		return 0f;
	}

	private void Draw()
	{
	}

	private void DrawUi()
	{
	}

	private void DrawTile(Tile t, RectInt place, int i)
	{
	}

	private void Clipped(RectInt clip, Action draw)
	{
	}

	private void TileOutline(RectInt r, float k, bool sel, bool hover)
	{
	}

	private void TitleTile(Tile t, RectInt r, int i)
	{
	}

	private void MonsterTile(Tile t, RectInt r, int i)
	{
	}

	private void OutfitTile(Tile t, RectInt r, int i)
	{
	}

	private static RectInt DeleteRect(RectInt tile)
	{
		return default;
	}

	private static Color32 FurOf(int code)
	{
		return default;
	}

	private void Glitch(float k)
	{
	}

	private void Button(RectInt r, string label, string id, int scale)
	{
	}

	private void Arrow(RectInt r, bool up)
	{
	}

	private void BoltIcon(int x, int y)
	{
	}

	private void CoinIcon(int x, int y)
	{
	}

	private string[] Wrap(string s, int width)
	{
		return null;
	}

	private string Fit(string s, int width, int scale)
	{
		return null;
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void FillRect(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}

	private static RectInt TileRect(int i)
	{
		return default;
	}

	private static bool Inside(RectInt r, Vector2Int p)
	{
		return false;
	}

	private Vector2Int ToPixel(Vector3 local)
	{
		return default;
	}

	private Vector3 ToLocal(Vector2Int p)
	{
		return default;
	}

	private Vector3 ToLocal(Vector2 p)
	{
		return default;
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private void <DrawUi>b__176_0()
	{
	}

	private void <DrawUi>b__176_1()
	{
	}

	internal static byte <FurOf>g__V|184_0(int d)
	{
		return 0;
	}
}
public class GillaAtm : MonoBehaviour
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<byte> <>9__155_0;

		internal bool <Refill>b__155_0(byte id)
		{
			return false;
		}
	}

	public struct Pack
	{
		public string sku;

		public int coins;

		public string usd;
	}

	private sealed class <>c__DisplayClass44_0
	{
		public int pack;

		public GillaAtm <>4__this;

		internal void <OnEnable>b__0(int with)
		{
		}
	}

	public static readonly Pack[] Packs;

	public Renderer screen;

	public Transform[] orbs;

	public Transform trackFrame;

	public Vector3[] trackFrom;

	public Vector3[] trackTo;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip tickSound;

	public AudioClip buySound;

	public AudioClip errorSound;

	public AudioClip coinSound;

	public AudioClip sparkleSound;

	public AudioClip grabSound;

	public const int W = default(int);

	public const int H = default(int);

	public const int RowsTop = default(int);

	public const int RowTall = default(int);

	public const int TrackDown = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Line;

	private static readonly Color32 Coin;

	private static readonly Color32 Black;

	private static readonly Color32 Bright;

	private Texture2D tex;

	private Color32[] px;

	private ScreenFont title;

	private ScreenFont text;

	private SlideOrb[] slides;

	private float[] along;

	private bool[] held;

	private bool[] atEnd;

	private float message;

	private string messageText;

	private bool messageBad;

	private bool dirty;

	private int lastBalance;

	private int paying;

	private int balanceWhenPaid;

	private float paidAt;

	private string pricesShown;

	public static int PackOf(string sku)
	{
		return 0;
	}

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnCoins()
	{
	}

	private void Update()
	{
	}

	private void Drop(int i)
	{
	}

	private void Say(string s, bool bad, float lasts = default(float))
	{
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	public void Refresh()
	{
	}

	private void Draw()
	{
	}

	private void Row(int i, int top)
	{
	}

	private int Column(Vector3 local, int otherwise)
	{
		return 0;
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void CoinIcon(int x, int y)
	{
	}

	private void Circle(int cx, int cy, int r, Color32 c)
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void Fill(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}

	private void OnDestroy()
	{
	}
}
public class GillaBoombox : MonoBehaviour
{
	public AudioSource source;

	public PressKey muteKey;

	public PixelLabel keyFace;

	public PixelLabel screen;

	public Renderer lamp;

	public Bounds[] shop;

	public float volume;

	public float fade;

	public const string MutedKey = null;

	private const float Ease = default(float);

	private const float OutOfStep = default(float);

	public static readonly Color32 Amber;

	public static readonly Color32 Red;

	public static readonly Color32 Dark;

	private static readonly int BaseColorId;

	private bool muted;

	private float level;

	private float nextCheck;

	private MaterialPropertyBlock block;

	public bool Muted => false;

	public float Level => 0f;

	public float InShop => 0f;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnKey(PressKey _)
	{
	}

	public void SetMuted(bool on)
	{
	}

	private void Update()
	{
	}

	public static float InStep(float length)
	{
		return 0f;
	}

	private Vector3 Ears()
	{
		return default;
	}

	public float Inside(Vector3 p)
	{
		return 0f;
	}

	private void Show()
	{
	}
}
public class GillaBundleStand : MonoBehaviour
{
	private sealed class <>c__DisplayClass48_0
	{
		public GillaAtm <>4__this;

		public int i;

		internal void <Drop>b__0(GillaPurchases.Result result)
		{
		}
	}

	private sealed class <>c__DisplayClass47_0
	{
		public GillaBundleStand <>4__this;

		public int with;

		public string name;

		internal void <PressMonster>b__0(GillaPurchases.Result result)
		{
		}
	}

	public string bundleName;

	public string monsterName;

	public Renderer screen;

	public PressKey buyKey;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip buySound;

	public AudioClip denySound;

	public AudioClip wearSound;

	public float reach;

	public float checkingFor;

	public const int W = default(int);

	public const int H = default(int);

	public static readonly RectInt Button;

	private const float AskEvery = default(float);

	private const float OpenFor = default(float);

	private const float ShutFor = default(float);

	private static readonly int BaseMap;

	private static readonly Color32[] Ink;

	private Texture2D tex;

	private Color32[] px;

	private MaterialPropertyBlock block;

	private ScreenFont title;

	private ScreenFont text;

	private string shown;

	private float nextAsk;

	private float checkingUntil;

	private float popT;

	private bool near;

	private Vector3 fullSize;

	private string <LabelShown>k__BackingField;

	private string <LinesShown>k__BackingField;

	private Coins.Bundle Bundle => null;

	public string LabelShown
	{
		get
		{
			return <LabelShown>k__BackingField;
		}
		private set
		{
			<LabelShown>k__BackingField = value;
		}
	}

	public string LinesShown
	{
		get
		{
			return <LinesShown>k__BackingField;
		}
		private set
		{
			<LinesShown>k__BackingField = value;
		}
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private static float ElasticOut(float t)
	{
		return 0f;
	}

	private void Show()
	{
	}

	private void ShowMonster()
	{
	}

	private void PressMonster(PressKey key)
	{
	}

	private string MonsterLabel()
	{
		return null;
	}

	private void DrawMonster(string label, bool down)
	{
	}

	private void OnPress(PressKey key)
	{
	}

	private void Play(AudioClip clip)
	{
	}

	private void Begin()
	{
	}

	private void Key(string label, bool down)
	{
	}

	private void End()
	{
	}

	private void Draw(Coins.Bundle b, string label, bool down)
	{
	}

	private void Line(ScreenFont font, int x, int y, string line, ShiftAuth.Style style)
	{
	}
}
public class GillaMenuStand : MonoBehaviour
{
	private sealed class <>c__DisplayClass50_0
	{
		public GillaBundleStand <>4__this;

		public int with;

		public Coins.Bundle b;

		internal void <OnPress>b__0(GillaPurchases.Result result)
		{
		}
	}

	private sealed class <>c__DisplayClass39_0
	{
		public GillaMenuStand <>4__this;

		public int with;

		internal void <OnPress>b__0(GillaPurchases.Result result)
		{
		}
	}

	public string sku;

	public string item;

	public string menuName;

	public PressKey buyKey;

	public Renderer screen;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip buySound;

	public AudioClip denySound;

	public AudioClip equipSound;

	public float checkingFor;

	public const int W = default(int);

	public const int H = default(int);

	public static readonly RectInt Button;

	private bool <Live>k__BackingField;

	private const float AskEvery = default(float);

	private static readonly int BaseMap;

	private static readonly Color32[] Ink;

	private float nextAsk;

	private float checkingUntil;

	private float downUntil;

	private string shown;

	private string drawn;

	private Texture2D tex;

	private Color32[] px;

	private ScreenFont title;

	private ScreenFont text;

	private MaterialPropertyBlock block;

	public const string ModeratorsName = null;

	public string Shown => null;

	public bool Live
	{
		get
		{
			return <Live>k__BackingField;
		}
		private set
		{
			<Live>k__BackingField = value;
		}
	}

	private bool ForModerators => false;

	private void OnEnable()
	{
	}

	public void Redraw()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	public void Press()
	{
	}

	private void OnPress(PressKey key)
	{
	}

	private void Draw(string label, bool live, bool down)
	{
	}

	private void Line(ScreenFont font, int x, int y, string line, int scale, Color32[] colours)
	{
	}

	private static void HookModerators()
	{
	}

	private static void ModeratorsLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	public static GillaMenuStand MakeModerators()
	{
		return null;
	}

	private static void Part(Transform parent, string name, Vector3 at, Vector3 size, Material mat, Quaternion rot)
	{
	}

	internal static Material <MakeModerators>g__MatOf|47_0(string part, ref GillaPurchases.<>c__DisplayClass47_0 P_1)
	{
		return null;
	}
}
public static class GillaPurchases
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass47_0
	{
		public Transform theirs;
	}

	public enum Result
	{
		// error: enumerator has no value
		Bought,
		// error: enumerator has no value
		Cancelled,
		// error: enumerator has no value
		Failed
	}

	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Callback <>9__30_0;

		internal void <RedeemOwned>b__30_0(Message<PurchaseList> message)
		{
		}
	}

	private sealed class <>c__DisplayClass27_0
	{
		public string[] skus;

		internal void <AskPrices>b__0(Message<ProductList> message)
		{
		}
	}

	private sealed class <>c__DisplayClass28_0
	{
		public string[] skus;

		internal void <TookPrices>b__0(Message<ProductList> next)
		{
		}
	}

	public const string SizeSku = null;

	public const string OpSku = null;

	public const string PunchSku = null;

	private static string busySku;

	private static float busySince;

	private static float backAt;

	private const float AnswerWithin = default(float);

	private const float LongestCheckout = default(float);

	private static Action<string> m_CheckoutOpened;

	private const float RefetchEvery = default(float);

	private static readonly Dictionary<string, string> prices;

	private static int asking;

	private static bool oneByOne;

	private static float nextFetch;

	public static bool Busy => false;

	public static bool XpBoost => false;

	public static event Action<string> CheckoutOpened
	{
		add
		{
		}
		remove
		{
		}
	}

	public static string[] Skus()
	{
		return null;
	}

	private static void Unstick()
	{
	}

	private static void OnFocus(bool focused)
	{
	}

	private static void Forget()
	{
	}

	public static string PriceOf(string sku)
	{
		return null;
	}

	public static void FetchPrices()
	{
	}

	private static void AskPrices(string[] skus)
	{
	}

	private static void TookPrices(string[] skus, Message<ProductList> message)
	{
	}

	public static void Buy(string sku, Action<Result> done)
	{
	}

	public static void RedeemOwned()
	{
	}

	private static bool Have(string sku)
	{
		return false;
	}
}
public class GillaToast : MonoBehaviour
{
	public Material material;

	public TextAsset titleFont;

	public TextAsset textFont;

	private const float Life = default(float);

	private const float PopIn = default(float);

	private const float ShrinkOut = default(float);

	private const float Lag = default(float);

	private const float OverHand = default(float);

	private const float MetresAPixel = default(float);

	private const int Pad = default(int);

	private const int BarWide = default(int);

	private const int TitleScale = default(int);

	private const int Gap = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Panel;

	private static readonly Color32 Good;

	private static readonly Color32 Bad;

	private static readonly Color32 Line;

	private static GillaToast here;

	private ScreenFont title;

	private ScreenFont text;

	private Transform quad;

	private MeshRenderer shown;

	private MaterialPropertyBlock block;

	private Texture2D tex;

	private Color32[] px;

	private int hand;

	private float age;

	private float wide;

	private float high;

	private Vector3 at;

	private Vector3 moving;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static void Bought(int hand, string what, int coins)
	{
	}

	public static void NotEnough(int hand, int coins)
	{
	}

	public static void Show(int hand, string title, string line, bool error)
	{
	}

	public static int NearerHand(Vector3 to)
	{
		return 0;
	}

	private static Transform Hand(int h)
	{
		return null;
	}

	private void Begin(int onHand, string titleLine, string line, bool error)
	{
	}

	private void Draw(string titleLine, string line, bool error)
	{
	}

	private void MakeQuad()
	{
	}

	private Vector3 Target()
	{
		return default;
	}

	private void LateUpdate()
	{
	}

	private void Place(float dt)
	{
	}
}
public class ScrollDrum : MonoBehaviour
{
	private sealed class <>c__DisplayClass29_0
	{
		public string sku;

		public Action<GillaPurchases.Result> done;

		internal void <Buy>b__0(Message<Purchase> message)
		{
		}
	}

	public Transform[] fingertips;

	public Transform wheel;

	public float radius;

	public float length;

	public int stepsPerTurn;

	public float min;

	public float max;

	public AudioClip tick;

	public float arc;

	public float wrapDegrees;

	public float hoverGrow;

	private const float MostCarry = default(float);

	private const float CarryDies = default(float);

	private const float Reach = default(float);

	private const float ReachAcross = default(float);

	private const float HoverOver = default(float);

	private const float KeptOver = default(float);

	private float <Value>k__BackingField;

	private int finger;

	private float lastAngle;

	private float velocity;

	private float ticked;

	private float turned;

	private float hover;

	private float hoverGoing;

	public float Value
	{
		get
		{
			return <Value>k__BackingField;
		}
		private set
		{
			<Value>k__BackingField = value;
		}
	}

	public int Step => 0;

	public float Turned => 0f;

	private void Update()
	{
	}

	public void Set(float v)
	{
	}

	private int Touching()
	{
		return 0;
	}

	private bool Near(int i, float slack)
	{
		return false;
	}

	private float Angle(Vector3 world)
	{
		return 0f;
	}

	public static Mesh WheelMesh(float radius, float length, int ribs)
	{
		return null;
	}

	internal static float <WheelMesh>g__R|37_0(int i, ref SoulScythe.<>c__DisplayClass37_0 P_1)
	{
		return 0f;
	}
}
public class ShopCountdown : MonoBehaviour
{
	private PixelLabel label;

	private float next;

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	public static string Text()
	{
		return null;
	}
}
public class ShopRooms : MonoBehaviour
{
	public Bounds[] rooms;

	private static ShopRooms here;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public static bool Holds(Vector3 at)
	{
		return false;
	}
}
public class ShopScroll : MonoBehaviour
{
	public float speed;

	public float sideways;

	private static readonly int BaseMapST;

	private Renderer r;

	private MaterialPropertyBlock block;

	private Vector4 st;

	private void Start()
	{
	}

	private void Update()
	{
	}
}
public class ShopStand : MonoBehaviour
{
	public int index;

	public bool featured;

	public string sells;

	public string bundle;

	public Renderer screen;

	public Transform orb;

	public Transform trackFrame;

	public Vector3 trackFrom;

	public Vector3 trackTo;

	public Transform display;

	public float displaySize;

	public float bob;

	public Material hologram;

	public TextAsset titleFont;

	public TextAsset textFont;

	public AudioClip tickSound;

	public AudioClip buySound;

	public AudioClip errorSound;

	public AudioClip coinSound;

	public AudioClip sparkleSound;

	public AudioClip grabSound;

	public Renderer burst;

	private const int W = default(int);

	private const int H = default(int);

	private static readonly int BaseMap;

	private static readonly Color32 Black;

	private static readonly Color32 Line;

	private static readonly Color32 Dim;

	private static readonly Color32 Bright;

	private static readonly Color32 Coin;

	private static readonly Color32 White;

	private static readonly Color32[] Plain;

	private static readonly Color32[] Picked;

	private static readonly Color32[] Warning;

	private byte id;

	private GameObject item;

	private Texture2D tex;

	private Color32[] px;

	private ScreenFont title;

	private ScreenFont text;

	private MaterialPropertyBlock block;

	private int hand;

	private float along;

	private float message;

	private float burstT;

	private bool atEnd;

	private string messageText;

	private bool messageBad;

	private bool dirty;

	private SlideOrb slide;

	private int lastBalance;

	private Vector3 displayRest;

	private static readonly DateTime StockFrom;

	private Coins.Bundle Bundle => null;

	private static int Fortnight => 0;

	public static DateTime NextStock => default;

	private static Color32 C(byte r, byte g, byte b)
	{
		return default;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnCoins()
	{
	}

	public static byte Stock(int index, bool featured)
	{
		return 0;
	}

	private void ShowItem()
	{
	}

	private void Update()
	{
	}

	private void Drop(int with)
	{
	}

	private static void WearAll(Coins.Bundle b)
	{
	}

	private void Say(string s, bool bad)
	{
	}

	private void Burst(float dt)
	{
	}

	private void Play(AudioClip clip, float volume)
	{
	}

	private void Draw()
	{
	}

	private void Finish()
	{
	}

	private int Track(Vector3 local)
	{
		return 0;
	}

	private void Text(ScreenFont font, int x, int y, string s, Color32[] colours, int scale, bool centred = default(bool))
	{
	}

	private void CoinIcon(int x, int y)
	{
	}

	private void Circle(int cx, int cy, int r, Color32 c)
	{
	}

	private void Set(int x, int y, Color32 c)
	{
	}

	private void FillRect(RectInt r, Color32 c)
	{
	}

	private void Outline(RectInt r, Color32 c)
	{
	}
}
public class SlideOrb : MonoBehaviour
{
	public Transform frame;

	public Vector3 from;

	public Vector3 to;

	public float reach;

	public float lean;

	public AudioClip grabSound;

	public AudioClip tickSound;

	public Action<int> Dropped;

	public bool Locked;

	private static readonly List<SlideOrb> all;

	private static readonly bool[] gripWas;

	private static int gripFrame;

	private static readonly bool[] gripNow;

	private static readonly bool[] gripDown;

	private Vector3 rest;

	private int hand;

	private float x;

	private float v;

	private float swell;

	private float swellV;

	private Vector3 off;

	private Vector3 offV;

	private float ticked;

	private float shake;

	private float popT;

	private float appear;

	private float appearV;

	private bool snapped;

	private Transform ring;

	private float ringShow;

	public float Along => 0f;

	public int Hand => 0;

	public bool AtEnd => false;

	public static SlideOrb On(Transform orb, Transform frame, Vector3 from, Vector3 to, AudioClip grab, AudioClip tick)
	{
		return null;
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	public void Pop()
	{
	}

	public void Reject()
	{
	}

	private void Grab(int h)
	{
	}

	private void Release()
	{
	}

	private void Snap(bool on)
	{
	}

	private void Popping(float dt)
	{
	}

	private Vector3 HandAt(GorillaLocomotion.Player gt, bool mouse)
	{
		return default;
	}

	private void Buzz(float amplitude, float seconds)
	{
	}

	private static SlideOrb Nearest(Vector3 at, int h)
	{
		return null;
	}

	private static void ReadGrips()
	{
	}

	private static void Spring(ref float p, ref float vel, float target, float w, float z, float dt)
	{
	}

	private static void Spring3(ref Vector3 p, ref Vector3 vel, Vector3 target, float w, float z, float dt)
	{
	}

	private static float Smooth(float a, float b, float t)
	{
		return 0f;
	}

	private void MakeRing()
	{
	}

	private void ShowRing(float dt)
	{
	}

	private void OnDestroy()
	{
	}
}
public class TryOnTube : MonoBehaviour
{
	public Transform turntable;

	public CosmeticWearer ape;

	public ApeColor apeColour;

	public Transform ring;

	public float ringRadius;

	public Transform[] fingertips;

	public float idleSpin;

	public Renderer glow;

	public float hover;

	public float bob;

	public float bobTime;

	public float rock;

	private int finger;

	private float lastAngle;

	private float spin;

	private float flash;

	private Vector3 apeRest;

	private Vector3 monsterRest;

	private Quaternion apeRestTurn;

	private Quaternion monsterRestTurn;

	private bool rested;

	private MonsterDisplay monster;

	private MonsterDirector.Entry monsterShown;

	private const float MonsterTaller = default(float);

	private const float MonsterWidest = default(float);

	private static readonly int BaseColor;

	private MaterialPropertyBlock block;

	public string Showing => null;

	private void Start()
	{
	}

	private void Rest()
	{
	}

	private void InYourColour()
	{
	}

	private void Update()
	{
	}

	private void Float()
	{
	}

	private void Turn(float degrees)
	{
	}

	public void TryOn(byte[] bySlot)
	{
	}

	public void ShowMonster(MonsterDirector.Entry e)
	{
	}

	private static Bounds Round(GameObject go)
	{
		return default;
	}

	public void Flash()
	{
	}

	private void Glow(float dt)
	{
	}

	private int Touching(float slack)
	{
		return 0;
	}

	private float Angle(Vector3 world)
	{
		return 0f;
	}
}
public class SnapTurn : MonoBehaviour
{
	public float deadzone;

	public float smoothDeadzone;

	public static Vector2? TestStick;

	private bool latched;

	private void Update()
	{
	}
}
public class SoulScythe : MonoBehaviour, !!1
{
	[StructLayout((LayoutKind)3)]
	private struct <>c__DisplayClass37_0
	{
		public float radius;
	}

	public Transform bladeBase;

	public Transform tip;

	public TrailRenderer arc;

	public float arcSpeed;

	public float hitRadius;

	public float cooldown;

	public float perPlayer;

	public Material ghost;

	public AudioClip[] swishes;

	public AudioClip[] yanks;

	public AudioClip[] snaps;

	private bool live;

	private int hand;

	private Vector3 lastTip;

	private float speed;

	private float lastSwish;

	private float lastYank;

	private bool swinging;

	private readonly Dictionary<int, float> yanked;

	private static SoulScythe prefab;

	public void Live()
	{
	}

	public void Taken(int h)
	{
	}

	public bool LetGo(Vector3 velocity)
	{
		return false;
	}

	private void OnEnable()
	{
	}

	private void Update()
	{
	}

	private void Reap()
	{
	}

	private float Near(Vector3 p)
	{
		return 0f;
	}

	public static void Yank(NetworkApe by, PlayerRef target)
	{
	}

	private static SoulScythe Prefab()
	{
		return null;
	}
}
public class SoulGhost : MonoBehaviour
{
	private const float Out = default(float);

	private const float Hang = default(float);

	private const float Back = default(float);

	private static readonly int Alpha;

	private Vector3 from;

	private Vector3 to;

	private float t;

	private readonly List<Mesh> meshes;

	private readonly List<Renderer> parts;

	private MaterialPropertyBlock block;

	private SoulScythe scythe;

	private bool snapped;

	public static void Spawn(List<SkinnedMeshRenderer> body, Vector3 toward, SoulScythe scythe)
	{
	}

	private void Update()
	{
	}

	private void OnDestroy()
	{
	}
}
public class Spin : MonoBehaviour
{
	public float degreesPerSecond;

	private void Update()
	{
	}
}
public static class Spline
{
	public static float Eval(float t, float[] T, float[] V)
	{
		return 0f;
	}
}
public class TornArm : MonoBehaviour
{
	public const int Upper = default(int);

	public const int Fore = default(int);

	public const int Palm = default(int);

	public const int Links = default(int);

	private const float Jumped = default(float);

	private const float Trailing = default(float);

	private const float Rolls = default(float);

	private readonly Transform[] links;

	private readonly Rigidbody[] bodies;

	private readonly CapsuleCollider[] shapes;

	private readonly float[] middles;

	private readonly Dictionary<Transform, Transform> copied;

	private SkinnedMeshRenderer skin;

	private int held;

	private int heldBy;

	private bool heldRight;

	private Vector3 heldAt;

	private Quaternion heldTurned;

	private float heldRoll;

	private Vector3 hingeOnUpper;

	private Vector3 hingeOnFore;

	private static readonly Dictionary<Mesh, bool[]> skinnedOn;

	private TornPiece <Piece>k__BackingField;

	public TornPiece Piece
	{
		get
		{
			return <Piece>k__BackingField;
		}
		private set
		{
			<Piece>k__BackingField = value;
		}
	}

	public bool InHand => false;

	public Transform HeldLink => null;

	public Vector3 MiddleNow => default;

	public Bounds WorldBox => default;

	public Transform Link(int i)
	{
		return null;
	}

	public Collider Shape(int i)
	{
		return null;
	}

	public Vector3 MiddleOf(int i)
	{
		return default;
	}

	public static TornArm Make(SkinnedMeshRenderer from, string name, bool left, Material[] materials, Vector3 front, Vector3 going, Vector3 spin)
	{
		return null;
	}

	private static float Size(Transform bone)
	{
		return 0f;
	}

	private void AddLink(int i, Transform t, Vector3 at, Quaternion turned, float size, float length, float radius, float mass, Vector3 going, Vector3 spin, Vector3 about)
	{
	}

	private void Skin(SkinnedMeshRenderer from, Transform[] bones, Transform end, Material[] materials, float sizeUp, float reach)
	{
	}

	private Transform CopyUnderHand(Transform bone)
	{
		return null;
	}

	private static bool[] SkinnedOn(Mesh mesh)
	{
		return null;
	}

	public void TakeGore(Transform gore, Transform on)
	{
	}

	public void Ignore(Collider other)
	{
	}

	public int Nearest(Vector3 at, out float away)
	{
		away = default;
		return 0;
	}

	public void AddMeshes(List<MeshFilter> to)
	{
	}

	public void CopyMaterials(Func<Material[], Material[]> copies)
	{
	}

	public void OutOfDoors()
	{
	}

	public void Hold(int link, int by, bool right, Vector3 pos, Quaternion rot)
	{
	}

	public void LetGo(Vector3 at, Quaternion rot, Vector3 velocity, Vector3 spin)
	{
	}

	public void Place(int link, Vector3 at, Quaternion rot)
	{
	}

	private void Put(int link, Vector3 at, Quaternion turned)
	{
	}

	private void Update()
	{
	}

	private Quaternion Rolled(Quaternion turned, float dt)
	{
		return default;
	}

	private void LateUpdate()
	{
	}

	private void OnDestroy()
	{
	}
}
public class TornPiece : MonoBehaviour
{
	public AudioClip[] dropSounds;

	public float life;

	public float hardHitSpeed;

	public float minSpeed;

	public TornPiece thudsOn;

	private int thuds;

	private float cool;

	private Dictionary<Material, Material> own;

	public Material[] Own(Material[] mats)
	{
		return null;
	}

	public void Again()
	{
	}

	private void OnDestroy()
	{
	}

	private void Update()
	{
	}

	private void OnCollisionEnter(Collision c)
	{
	}
}
public static class Sfx
{
	[Serializable]
	private sealed class <>c
	{
		public static readonly <>c <>9;

		public static Predicate<Dismemberment.Part> <>9__26_1;

		public static Predicate<SkinnedMeshRenderer> <>9__26_0;

		internal bool <Yank>b__26_1(Dismemberment.Part p)
		{
			return false;
		}

		internal bool <Yank>b__26_0(SkinnedMeshRenderer r)
		{
			return false;
		}
	}

	private const int MostAtOnce = default(int);

	private const int SameAtOnce = default(int);

	private const float Moment = default(float);

	private const float Near = default(float);

	private static readonly List<float> ending;

	private static readonly List<(AudioClip[], Vector3, float)> lately;

	private static void Fresh()
	{
	}

	private static bool Room(AudioClip[] clips, Vector3 at, float now)
	{
		return false;
	}

	public static void Play(AudioClip[] clips, Vector3 at, float volume, float pitchMin, float pitchMax)
	{
	}
}
public class TrackedPose : MonoBehaviour
{
	public XRNode node;

	public float maxHeadHeight;

	public float armLength;

	private const float LostFor = default(float);

	private const float FurthestReach = default(float);

	private static readonly Vector3 RestFromEyes;

	private const float RestFingersDown = default(float);

	private const float SettleTime = default(float);

	private float lostAt;

	private float parkedAt;

	private Vector3 parkFrom;

	private Quaternion parkFromTurn;

	private Transform _head;

	private ApeAvatarDriver _body;

	private bool _lookedForHead;

	private bool _lookedForBody;

	private void Update()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Apply()
	{
	}

	private void Rest(int which, bool counts)
	{
	}
}
public class VoiceBoost : MonoBehaviour
{
	public float gain;

	private const float Knee = default(float);

	private void OnEnable()
	{
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
	}
}
public class VoicePitch : MonoBehaviour
{
	private sealed class <>c__DisplayClass7_0
	{
		public float now;

		internal bool <Room>b__0(float e)
		{
			return false;
		}

		internal bool <Room>b__1((AudioClip[], Vector3, float) l)
		{
			return false;
		}
	}

	private const int MaxChannels = default(int);

	private const float FadeMs = default(float);

	private const float NoShift = default(float);

	public float pitch;

	public float windowMs;

	public float glideMs;

	private UnitySourceGeneratedAssemblyMonoScriptTypes_v1.Line line;

	private bool resetPending;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void AudioConfigChanged(bool deviceWasChanged)
	{
	}

	private void OnValidate()
	{
	}

	private void Build()
	{
	}

	private void OnAudioFilterRead(float[] data, int channels)
	{
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private sealed class Line
	{
		public int sampleRate;

		public float windowMs;

		public float glideMs;

		public float[] buf;

		public int size;

		public int mask;

		public float window;

		public double invWindow;

		public float glideK;

		public float fadeStep;

		public int write;

		public double phase;

		public float glide;

		public float mix;

		public int warmup;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static <PrivateImplementationDetails>.MonoScriptData Get()
	{
		return default;
	}
}
namespace GorillaLocomotion;

public class HeldShape
{
	public readonly Vector3[] at;

	public readonly float[] radius;

	public readonly float reach;

	public bool goesIn;

	public HeldShape(Vector3[] at, float[] radius)
	{
	}
}
public class Player : MonoBehaviour
{
	private static Player _instance;

	public SphereCollider headCollider;

	public CapsuleCollider bodyCollider;

	public Transform leftHandFollower;

	public Transform rightHandFollower;

	public Transform rightHandTransform;

	public Transform leftHandTransform;

	private Vector3 lastLeftHandPosition;

	private Vector3 lastRightHandPosition;

	private Vector3 lastHeadPosition;

	private Rigidbody playerRigidBody;

	public int velocityHistorySize;

	public float maxArmLength;

	public float unStickDistance;

	public float velocityLimit;

	public float maxJumpSpeed;

	public float jumpMultiplier;

	public float minimumRaycastDistance;

	public float defaultSlideFactor;

	public float defaultPrecision;

	private Vector3[] velocityHistory;

	private int velocityIndex;

	private Vector3 currentVelocity;

	private Vector3 denormalizedVelocityAverage;

	private bool jumpHandIsLeft;

	private Vector3 lastPosition;

	public Vector3 rightHandOffset;

	public Vector3 leftHandOffset;

	public LayerMask locomotionEnabledLayers;

	public bool wasLeftHandTouching;

	public bool wasRightHandTouching;

	public bool disableMovement;

	public bool leftHandDisabled;

	public bool rightHandDisabled;

	private bool leftWasResting;

	private bool rightWasResting;

	private float hitSlip;

	private Vector3 hitNormal;

	private float leftSlip;

	private float rightSlip;

	private Vector3 leftSlipNormal;

	private Vector3 rightSlipNormal;

	private float launchedUntil;

	public HeldShape leftHeld;

	public HeldShape rightHeld;

	private Quaternion lastLeftTurn;

	private Quaternion lastRightTurn;

	private int leftWhich;

	private int rightWhich;

	private Vector3 hitPoint;

	private Vector3 leftHeldAt;

	private Vector3 rightHeldAt;

	private Vector3 leftHeldFaces;

	private Vector3 rightHeldFaces;

	private Collider hitCollider;

	private Collider leftHeldOn;

	private Collider rightHeldOn;

	public static readonly HashSet<Collider> GoesInto;

	private bool passing;

	private bool metSoft;

	private Vector3 softPoint;

	private Vector3 softNormal;

	private Collider softCollider;

	private readonly bool[] intoNow;

	private readonly bool[] into;

	private readonly Vector3[] intoAt;

	private readonly Vector3[] intoFaces;

	private readonly Collider[] intoOn;

	private static readonly RaycastHit[] castHits;

	public static Player Instance => null;

	private void Awake()
	{
	}

	public Vector3 HandNow(bool right)
	{
		return default;
	}

	private void FollowerToHand(Transform follower, Vector3 hand)
	{
	}

	private Vector3 OnYourSide(Vector3 hand)
	{
		return default;
	}

	public bool HandOff(bool right)
	{
		return false;
	}

	public void InitializeValues()
	{
	}

	private Vector3 CurrentLeftHandPosition()
	{
		return default;
	}

	private Vector3 CurrentRightHandPosition()
	{
		return default;
	}

	private Vector3 PositionWithOffset(Transform transformToModify, Vector3 offsetVector)
	{
		return default;
	}

	private void Update()
	{
	}

	private bool HandCast(int whose, HeldShape held, Vector3 from, Quaternion fromTurn, Vector3 move, Quaternion toTurn, bool singleHand, out Vector3 end, out int which)
	{
		end = default;
		which = default;
		return false;
	}

	private static Vector3 StillOn(HeldShape held, int which, Vector3 last, Quaternion lastTurn, Vector3 now, Quaternion turn)
	{
		return default;
	}

	public bool HeldInto(bool right, out Vector3 at, out Vector3 faces, out Collider on)
	{
		at = default;
		faces = default;
		on = null;
		return false;
	}

	public bool HeldTouching(bool right, out Vector3 at, out Vector3 faces, out Collider on)
	{
		at = default;
		faces = default;
		on = null;
		return false;
	}

	private bool IterativeCollisionSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 endPosition, bool singleHand)
	{
		endPosition = default;
		return false;
	}

	private bool CollisionsSphereCast(Vector3 startPosition, float sphereRadius, Vector3 movementVector, float precision, out Vector3 finalPosition, out RaycastHit hitInfo)
	{
		finalPosition = default;
		hitInfo = default;
		return false;
	}

	private Vector3 Touch(Vector3 move, out float slip, out Vector3 normal)
	{
		slip = default;
		normal = default;
		return default;
	}

	private void PushOff(Vector3 normal)
	{
	}

	private bool SphereCast(Vector3 from, float radius, Vector3 direction, out RaycastHit hit, float distance, int mask)
	{
		hit = default;
		return false;
	}

	private bool Raycast(Vector3 from, Vector3 direction, out RaycastHit hit, float distance, int mask)
	{
		hit = default;
		return false;
	}

	private bool Nearest(int n, out RaycastHit hit)
	{
		hit = default;
		return false;
	}

	public bool IsHandTouching(bool forLeftHand)
	{
		return false;
	}

	public void Slow(float keep)
	{
	}

	public void Launch(Vector3 velocity, float seconds)
	{
	}

	public void Turn(float degrees)
	{
	}

	private Vector3 TurnedHand(Vector3 last, Vector3 pivot, Quaternion turn, bool disabled)
	{
		return default;
	}

	private void StoreVelocities()
	{
	}
}
public class Surface : MonoBehaviour
{
	public float slipPercentage;
}
[StructLayout((LayoutKind)2, Pack = 1, Size = 9205)]
internal struct __StaticArrayInitTypeSize=9205
{
}
