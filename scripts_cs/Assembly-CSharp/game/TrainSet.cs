using data;
using java.io;
using main;

namespace game;

public class TrainSet
{
	public const int NAME_CHARAS = 10;

	private static AppData apdat_;

	public int floor_;

	public int platformNo_;

	public int[] carModelIds_;

	public string name_;

	private static int[] tmpCarChecked_;

	public int Length => 0;

	// C# has no syntax for parameterized property 'Item'.
	public CarModel get_Item(int index)
	{
		return null;
	}

	public void set_Item(int index, CarModel value)
	{
	}

	static TrainSet()
	{
	}

	public TrainSet()
	{
	}

	public TrainSet(CarModel[] carModels, string name)
	{
	}

	public void BindPlatform(Platform platform)
	{
	}

	public void UnbindPlatform()
	{
	}

	public void ChangeCarModelIds(CarModel[] carModels)
	{
	}

	public CarModel[] ToArray()
	{
		return null;
	}

	public int TotalFarePoint()
	{
		return 0;
	}

	public int[][] TotalAffinity()
	{
		return null;
	}

	public bool IsPlaced()
	{
		return false;
	}

	public int CountCarTypes()
	{
		return 0;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
