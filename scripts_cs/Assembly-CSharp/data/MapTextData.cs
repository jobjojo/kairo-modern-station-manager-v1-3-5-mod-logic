using ext.util;

namespace data;

public class MapTextData : BaseData
{
	public const int TERM_YEAR_UNDEVELOPED = -1;

	public int charaImg_;

	public string name_;

	public string text_;

	public int termYears_;

	public override void Load(StringArrayStream sa)
	{
	}
}
