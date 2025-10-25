namespace ADP_HW07.HomeSmart
{
    public interface ICommand
    {
        void Execute();
        void Undo();
        string Name { get; }
        bool Executed { get; }
    }
}
