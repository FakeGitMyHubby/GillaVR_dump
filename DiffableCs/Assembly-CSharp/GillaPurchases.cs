//Type is in global namespace

public static class GillaPurchases
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Callback<PurchaseList> <>9__30_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void <RedeemOwned>b__30_0(Message<PurchaseList> message) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass27_0
	{
		public string[] skus; //Field offset: 0x10

		public <>c__DisplayClass27_0() { }

		internal void <AskPrices>b__0(Message<ProductList> message) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass28_0
	{
		public string[] skus; //Field offset: 0x10

		public <>c__DisplayClass28_0() { }

		internal void <TookPrices>b__0(Message<ProductList> next) { }

	}

	[CompilerGenerated]
	private struct <>c__DisplayClass47_0
	{
		public Transform theirs; //Field offset: 0x0

	}

	public enum Result : int
	{
		Bought = null,
		Cancelled = null,
		Failed = null,
	}

	public const string SizeSku = null; //Field offset: 0x0
	public const string OpSku = null; //Field offset: 0x0
	public const string PunchSku = null; //Field offset: 0x0
	private static string busySku; //Field offset: 0x0
	private const float AnswerWithin = null; //Field offset: 0x0
	private const float LongestCheckout = null; //Field offset: 0x0
	private const float RefetchEvery = null; //Field offset: 0x0
	private static float busySince; //Field offset: 0x8
	private static float backAt; //Field offset: 0xC
	[CompilerGenerated]
	private static Action<string> CheckoutOpened; //Field offset: 0x10
	private static readonly Dictionary<string, string> prices; //Field offset: 0x18
	private static int asking; //Field offset: 0x20
	private static bool oneByOne; //Field offset: 0x24
	private static float nextFetch; //Field offset: 0x28

	public static event Action<string> CheckoutOpened
	{
		[CompilerGenerated]
		 add { } //Length: 244
		[CompilerGenerated]
		 remove { } //Length: 244
	}

	public static bool Busy
	{
		 get { } //Length: 100
	}

	public static bool XpBoost
	{
		 get { } //Length: 180
	}

	private static GillaPurchases() { }

	[CompilerGenerated]
	public static void add_CheckoutOpened(Action<string> value) { }

	private static void AskPrices(string[] skus) { }

	public static void Buy(string sku, Action<Result> done) { }

	public static void FetchPrices() { }

	[RuntimeInitializeOnLoadMethod(4)]
	private static void Forget() { }

	public static bool get_Busy() { }

	public static bool get_XpBoost() { }

	private static bool Have(string sku) { }

	private static void OnFocus(bool focused) { }

	public static string PriceOf(string sku) { }

	public static void RedeemOwned() { }

	[CompilerGenerated]
	public static void remove_CheckoutOpened(Action<string> value) { }

	public static string[] Skus() { }

	private static void TookPrices(string[] skus, Message<ProductList> message) { }

	private static void Unstick() { }

}

