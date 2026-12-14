namespace game;

public class Node
{
	public static int COST_MAX;

	public sbyte xi_;

	public sbyte yi_;

	public bool hasDone_;

	public int cost_;

	public int g_;

	public int h_;

	public Node parent_;

	public Node[] neighbors_;

	public Node(int xi, int yi)
	{
	}

	public void CalculateCost(Node goal)
	{
	}
}
