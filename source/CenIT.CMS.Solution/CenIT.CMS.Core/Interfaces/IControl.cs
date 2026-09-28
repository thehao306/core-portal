namespace CenIT.CMS.Core.Interfaces
{
    public interface IControl
    {
        string ControlKey { get; }
        string ControlName { get; }
        string ControlDesc { get; }
        string ConfigAction { get; }
    }
}