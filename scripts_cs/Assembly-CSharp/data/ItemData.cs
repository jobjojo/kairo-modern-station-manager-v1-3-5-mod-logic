using ext.util;
using java.io;

namespace data;

public class ItemData : BaseData
{
	public const int CATEGORY_ITEM = 0;

	public const int CATEGORY_COIN = 1;

	public const int CATEGORY_SPECIAL = 2;

	public const int TYPE_EQUIP = 0;

	public const int TYPE_STOCK_RECOVERY = 1;

	public const int TYPE_STOCK_RECOVERY_ALL = 2;

	public const int TYPE_RECOMMENDED = 3;

	public const int TYPE_STOCK_INFINITY = 4;

	public const int TYPE_SATISFACTION_UP = 5;

	public const int TYPE_CHIP_MODEL_LEVEL_UP = 6;

	public const int TYPE_CUSTOMER_LEVEL_UP = 7;

	public const int TYPE_TRAIN_GET = 8;

	public const int TYPE_CHIP_MODEL_GET = 9;

	public const int TYPE_COIN_GET = 10;

	public const int TYPE_MONEY_GET = 11;

	public const int TYPE_COIN = 12;

	public const int TYPE_AD_ON = 13;

	public const int TYPE_REVIEW = 14;

	public const int TYPE_POINT_GET = 15;

	public const int TYPE_SHARE = 16;

	public const int TYPE_TWITTER = 17;

	public const int TYPE_FEVER = 18;

	public const int ShopTypeItem = 0;

	public const int ShopTypeCoin = 1;

	public const int CurrencyPoint = 0;

	public const int CurrencyMoney = 1;

	public const int CurrencyBilling = 2;

	public const int CurrencyAd = 3;

	public const int CurrencyReview = 4;

	public const int CurrencyShare = 5;

	public const int CurrencyTwitter = 6;

	public const int FLAG_INIT_FIND = 1;

	public const int FLAG_ITEM_GET = 2;

	public const int FLAG_MULTI_SELECT = 4;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public string name_;

	public int category_;

	public int type_;

	public int shopType_;

	public int currency_;

	private long price_;

	public int num_;

	public int[] value_;

	public int effectTime_;

	public int rank_;

	public int icon_;

	public int firstStock_;

	public int attribute_;

	public int exp_;

	public int paramQualityRate_;

	public int paramStock_;

	public int paramChargeRate_;

	public int paramRentRate_;

	public int dayOfWeek_;

	public string explain_;

	public int state_;

	private int stock_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public void AddStock(int num)
	{
	}

	public void SubStock(int num)
	{
	}

	public int GetStock()
	{
		return 0;
	}

	public int GetPrice()
	{
		return 0;
	}

	private int GetPriceDownRate()
	{
		return 0;
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}

	public override void SerializeShare(OutputStream stream)
	{
	}

	public override void DeserializeShare(InputStream stream)
	{
	}
}
