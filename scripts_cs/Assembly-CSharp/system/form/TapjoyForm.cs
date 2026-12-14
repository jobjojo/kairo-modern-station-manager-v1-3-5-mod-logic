using form;
using kairo.unity.ui;
using system.tapjoy;

namespace system.form;

public class TapjoyForm : MyFormBase
{
	public const int FORMID_TAPJOY = 907;

	public const int TYPE_GET_TAP_JOY = 0;

	public const int TYPE_OFFERWALL = 1;

	public int type_;

	private static readonly int[][] configData_;

	private const int MAKET_ITEM_GET_END_FRAME = 25;

	private const int MAKET_ITEM_GET_END_FRAME2 = 50;

	private MyTapjoy tapjoy_;

	private int balance_;

	private int frame_;

	internal static int RESBILLING_OWNER_L;

	internal static int RESBILLING_OWNER_R;

	internal static int RESBILLING_TICKET;

	internal static int RESBILLING_TALK_ASSIST00R;

	internal static int RESBILLING_TALK_ASSIST01R;

	internal static int RESBILLING_FOUNDATION;

	internal static int RESBILLING_JUMP_ASSIST00;

	internal static int RESBILLING_JUMP_ASSIST01;

	internal static int RESBILLING_GET;

	internal static int RESBILLING_EFFECT00;

	internal static ResourceManager resBilling_;

	public TapjoyForm(int type)
		: base(0)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public override bool Init()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public static bool AcquireBalance()
	{
		return false;
	}

	public static void ShowOfferwall()
	{
	}

	public override bool CheckMainWindow()
	{
		return false;
	}
}
