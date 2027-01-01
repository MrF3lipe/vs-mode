namespace CrossBosses;

internal readonly struct ArenaSpace(float left, float right, float floor, float top)
{
	public readonly float Left = left;

	public readonly float Right = right;

	public readonly float Floor = floor;

	public readonly float Top = top;

	public float Centre => (Left + Right) / 2f;
}
