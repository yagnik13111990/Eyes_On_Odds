public interface IGameRule
{
    void Apply(TileEntity tile, bool isOdd, float difficulty);
}
