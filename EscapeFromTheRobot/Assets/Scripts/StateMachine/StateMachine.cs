using System;
using System.Collections.Generic;

public class StateMachine
{
    private StateNode current;
    Dictionary<Type, StateNode> nodes = new();
    HashSet<ITransition> anyTransitions = new();
    class StateNode
    {
        public IState state;
        public HashSet<ITransition> Transitions { get; }
        public StateNode(IState state)
        {
            this.state = state;
            Transitions = new HashSet<ITransition>();
        }

        public void AddTransition(IState target, IPredicate condition)
        {
            Transitions.Add(new Transition(target, condition));
        }
    }

    ITransition GetTransition()
    {
        foreach (var transition in anyTransitions)
        {
            if(transition.Condition.Evaluate())
                return transition;
        }
        foreach (var transition in current.Transitions)
        {
            if (transition.Condition.Evaluate())
            {
                return transition;
            }
        }
        return null;
    }
    public void ChangeState(IState newState)
    {
        if (current == current.state) return;

        var previousState = current.state;
        var nextState = nodes[newState.GetType()].state;
        previousState?.OnExit();
        nextState?.OnEnter();
        current = nodes[newState.GetType()];
    }

    public void SetState(IState state)
    {
        current = nodes[state.GetType()];
        current.state?.OnEnter();
    }
    public void Update()
    {
        var transition = GetTransition();
        if (transition != null)
        {
            ChangeState(transition.TargetState);
        }
        current.state?.Update();
    }
    public void FixedUpdate()
    {
         current.state?.FixedUpdate();
    }

    public void AddTransition(IState from,  IState to, IPredicate condition)
    {
        GetOrAddNode(from).AddTransition(GetOrAddNode(to).state, condition);
    }
    public void AddAnyTransition(IState to, IPredicate condition)
    {
        anyTransitions.Add(new Transition(GetOrAddNode(to).state, condition));
    }

    StateNode GetOrAddNode(IState state)
    {
        var node = nodes.GetValueOrDefault(state.GetType());
        if(node == null)
        {
            node = new StateNode(state);
            nodes.Add(state.GetType(), node);
        }
        return node;
    }
}
