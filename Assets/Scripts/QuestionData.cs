using UnityEngine;

[CreateAssetMenu(menuName = "Quiz/Question")]
public class QuestionData : ScriptableObject
{
    [TextArea] public string statement;
    public Sprite image;                  // the science fact picture
    public bool factIsTrue;               // true/false answer
    public bool madeByAI;                 // AI vs. human answer
    [TextArea] public string explanation; // shown on reveal
}