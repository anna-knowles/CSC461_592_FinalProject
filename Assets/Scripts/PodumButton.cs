using UnityEngine;

// No XR Interaction Toolkit needed. Meta's Interactable Unity Event Wrapper
// calls Press(), Hover() and Unhover() through UnityEvents in the Inspector.

public enum ButtonKind { True, False, AI, Human, LockIn, PlayAgain }

public class PodiumButton : MonoBehaviour
{
    [Header("Quiz")]
    public ButtonKind kind;
    public QuizManager quiz;
    public PodiumButton partner;          // False for True, Human for AI. Empty for Lock In

    [Header("Look")]
    public Renderer rend;                 // auto-found if left empty
    public Color idleColor = Color.gray;
    public Color hoverColor = Color.white;
    public Color selectedColor = Color.yellow;

    [Header("Press Animation")]
    public Transform visual;              // the part that moves (mesh + label). Defaults to this object
    public float pressDepth = 0.012f;     // 1.2 cm
    public float moveSpeed = 0.15f;       // meters per second
    public float tapDuration = 0.15f;     // how long Lock In stays down
    public AudioClip clickSound;

    bool isSelected, isHovered;
    float tapTimer;
    Vector3 restPos;

    void Awake()
    {
        if (visual == null) visual = transform;
        if (rend == null) rend = GetComponentInChildren<Renderer>();
        if (rend != null) idleColor = rend.material.color;
        restPos = visual.localPosition;
        UpdateColor();
    }

    void Update()
    {
        if (tapTimer > 0f) tapTimer -= Time.deltaTime;

        bool down = isSelected || tapTimer > 0f;
        Vector3 target = restPos + (down ? Vector3.down * pressDepth : Vector3.zero);
        visual.localPosition = Vector3.MoveTowards(
            visual.localPosition, target, moveSpeed * Time.deltaTime);
    }

    // ---- Hook these up in the Inspector (see steps below) ----

    public void Press()
    {
        Debug.Log(name + " Press called");   // use "Hover called" in Hover()
        if (quiz == null) { Debug.LogWarning(name + ": Quiz slot is empty"); return; }
        if (!quiz.CanAnswer && kind != ButtonKind.PlayAgain) return;

        if (partner != null)
        {
            isSelected = true;
            partner.SetSelected(false);
        }

        tapTimer = tapDuration;
        if (clickSound != null) AudioSource.PlayClipAtPoint(clickSound, transform.position);

        quiz.OnButtonPressed(kind);
        UpdateColor();
    }

    public void Hover() { isHovered = true; UpdateColor();
        Debug.Log(name + " hover called");   }
    public void Unhover() { isHovered = false; UpdateColor(); }

    // ---- Called by QuizManager ----

    public void SetSelected(bool value)
    {
        isSelected = value;
        UpdateColor();
    }

    void UpdateColor()
    {
        if (rend == null) return;
        rend.material.color = isSelected ? selectedColor : isHovered ? hoverColor : idleColor;
    }


}