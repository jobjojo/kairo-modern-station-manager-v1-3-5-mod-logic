using ext.util;
using java.io;

namespace data;

public class SeasonEventData : BaseData
{
	public const int TYPE_SEASON_EVENT = 0;

	public const int FLAG_INIT_FIND = 1;

	public const int STATE_UNFINDED = 0;

	public const int STATE_FINDED = 1;

	public string name_;

	public int type_;

	public int month_;

	public int costType_;

	public int costMin_;

	public int costMax_;

	public int targetGeneration_;

	public int targetGender_;

	public int numMin_;

	public int numMax_;

	public int basisAttribute_;

	public int basisAttributeValueMin_;

	public int basisAttributeValueMax_;

	public int specialChara_;

	public string explain_;

	public int state_;

	public int execNum_;

	public override void Load(StringArrayStream sa)
	{
	}

	public override void NewGame()
	{
	}

	public void ChangeState(int state)
	{
	}

	public override void Serialize(OutputStream stream)
	{
	}

	public override void Deserialize(InputStream stream)
	{
	}
}
