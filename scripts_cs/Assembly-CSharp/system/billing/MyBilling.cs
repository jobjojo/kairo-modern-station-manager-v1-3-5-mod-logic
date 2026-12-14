using data;
using form;
using kairo.unity.ui;
using main;
using system.billing.ui;

namespace system.billing;

public class MyBilling : BillingManager
{
	internal static IApplication app_;

	internal static FormManager fm_;

	internal static AppData apdat_;

	public const int SUBSCRIPTION_HIGH_SPEED_MODE = 1;

	public const int ITEM_BASE_ID = 10;

	public const int ITEM_FACILITY_LEVEL_UP = 10;

	public const int ITEM_CUSTOMER_LEVEL_UP = 11;

	public const int ITEM_MAP_RESTART = 12;

	public const int TICKET_MAX = 999;

	public const string TICKET_PRODUCT = "coin";

	public const string ITEM_PRODUCT = "item";

	public const string SUBSCRIPTION_PRODUCT = "subscription";

	public const int SHOP_OWNER = 6;

	private MyBilling()
	{
	}

	private string[][] GetBillingTable()
	{
		return null;
	}

	public new static MyBilling GetInstance()
	{
		return null;
	}

	public void Init()
	{
	}

	public override bool ExecuteApplyTask(ApplyTask task)
	{
		return false;
	}

	public override void Provisioning(ApplyTask task)
	{
	}

	private ItemData SearchItem(string productId)
	{
		return null;
	}

	private ItemData SearchItem(int category, int type)
	{
		return null;
	}

	private int GetBillingItemId(string productId)
	{
		return 0;
	}

	private int GetProductId(string productId)
	{
		return 0;
	}

	private int GetItemDataId(int billingItemId)
	{
		return 0;
	}

	public override void Cancel(ApplyTask task)
	{
	}

	public override bool CheckPlayingGame()
	{
		return false;
	}

	public BillingItem GetBillingItem(string productId)
	{
		return null;
	}
}
