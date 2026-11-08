public class Transition : ITransition
{
    
    public IState TargetState { get; }
    public IPredicate Condition { get; }

    public Transition(IState targetState, IPredicate condition )
    {
        Condition = condition;
        TargetState = targetState;
    }
}
