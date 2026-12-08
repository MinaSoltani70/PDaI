using UnityEngine;
using TMPro;
using System.Collections;

public class TypewriterEffect : MonoBehaviour
{
    [SerializeField] private float typingSpeed = 0.025f;

    private TMP_Text textComponent;

    private void OnEnable()
    {
        textComponent = GetComponent<TMP_Text>();
        StartCoroutine(TypeText());
    }

    private IEnumerator TypeText()
    {
        textComponent.maxVisibleCharacters = 0;
        textComponent.ForceMeshUpdate();

        int totalCharacters = textComponent.textInfo.characterCount;

        for (int i = 1; i <= totalCharacters; i++)
        {
            textComponent.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(typingSpeed);
        }
    }
}