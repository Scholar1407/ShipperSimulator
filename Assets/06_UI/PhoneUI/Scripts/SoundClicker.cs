using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SPhoneUI_ButtonSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;

    void Start()
    {
        // Lấy tất cả Button trong SPhoneUI (kể cả button con)
        Button[] buttons = GetComponentsInChildren<Button>(true);

        foreach (Button btn in buttons)
        {
            btn.onClick.AddListener(() =>
            {
                audioSource.PlayOneShot(clickSound);
            });
        }
    }
}
