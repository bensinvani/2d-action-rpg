using UnityEngine;

public class Player_Combat : Entity_Combat
{
    [Header("Counter attack details")]
    [SerializeField] private float counterRecovery = .1f;

    public bool CounterAttackPreformed()
    {
        bool hasPreformedCounter = false;

        foreach(var target in GetDetectedColliders())
        {
            ICounterable counterable = target.GetComponent<ICounterable>();

            if (counterable == null) continue; // skip this target, go to next target

            if (counterable.CanBeCountered)
            {
                counterable.HandleCounter();
                hasPreformedCounter = true;
            }
        }
        return hasPreformedCounter;
    }
    public float GetCounterRecoveryDuration() => counterRecovery;
}