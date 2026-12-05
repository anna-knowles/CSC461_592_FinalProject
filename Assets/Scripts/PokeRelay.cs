using UnityEngine;
using Oculus.Interaction;

// Put this on the SAME object as the Poke Interactable
// (the "[BuildingBlock] ISDK_PokeInteraction" object under each button).
// It listens to the poke state directly and forwards it to PodiumButton,
// so no Interactable Unity Event Wrapper is needed.

public class PokeRelay : MonoBehaviour
{
    public PodiumButton button;      // auto-found in parents if left empty
    PokeInteractable poke;

    void Awake()
    {
        poke = GetComponent<PokeInteractable>();
        if (button == null) button = GetComponentInParent<PodiumButton>();

        if (poke == null) Debug.LogError(name + ": PokeRelay needs a PokeInteractable on the same object");
        if (button == null) Debug.LogError(name + ": PokeRelay can't find a PodiumButton in its parents");
    }

    void OnEnable()
    {
        if (poke != null) poke.WhenStateChanged += OnStateChanged;
    }

    void OnDisable()
    {
        if (poke != null) poke.WhenStateChanged -= OnStateChanged;
    }

    void OnStateChanged(InteractableStateChangeArgs args)
    {
        Debug.Log(name + ": poke " + args.PreviousState + " -> " + args.NewState);
        if (button == null) return;

        if (args.NewState == InteractableState.Hover) button.Hover();
        else if (args.PreviousState == InteractableState.Hover &&
                 args.NewState == InteractableState.Normal) button.Unhover();

        if (args.NewState == InteractableState.Select) button.Press();
    }
}