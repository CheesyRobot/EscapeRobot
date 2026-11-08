public interface ITransition
{
    IPredicate Condition { get; }
    IState TargetState { get; }
}
