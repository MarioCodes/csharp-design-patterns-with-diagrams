namespace bridgePattern.colors
{
    // implementation side of the bridge. shapes only know this interface
    public interface IColor
    {
        void ApplyColor();
    }
}
