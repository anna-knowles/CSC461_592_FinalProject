using System.Collections;
using UnityEngine;

public class AnimalAnimation : MonoBehaviour
{
    public float jumpHeight = 0.4f;
    public float jumpDuration = 0.5f;
    public int numberOfJumps = 3;

    Vector3 startPosition;

    void Awake()
    {
        startPosition = transform.localPosition;
    }

    public void Celebrate()
    {
        Debug.Log("CELEBRATE CALLED: " + gameObject.name);

        StopAllCoroutines();
        StartCoroutine(JumpRoutine());
    }

    IEnumerator JumpRoutine()
    {
        for (int i = 0; i < numberOfJumps; i++)
        {
            float elapsed = 0f;

            while (elapsed < jumpDuration)
            {
                elapsed += Time.deltaTime;

                float height = Mathf.Sin(
                    (elapsed / jumpDuration) * Mathf.PI
                ) * jumpHeight;

                transform.localPosition =
                    startPosition + Vector3.up * height;

                yield return null;
            }

            transform.localPosition = startPosition;
        }
    }
}