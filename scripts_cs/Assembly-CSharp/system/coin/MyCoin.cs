using system.coin.ui;

namespace system.coin;

public class MyCoin : CoinManager
{
	public const int LOGTYPE_ETC = 0;

	public const int LOGTYPE_LOGIN = 1;

	public const int LOGTYPE_NET = 2;

	public const int LOGTYPE_SHOP = 3;

	public const int LOGTYPE_GAME = 4;

	public const int LOGTYPE_RECOVERY = 5;

	public const int LOGTYPE_TAKE = 6;

	public static readonly string[] LOGTYPENAMES;

	internal MyCoin()
	{
	}

	public new static MyCoin GetInstance()
	{
		return null;
	}
}
