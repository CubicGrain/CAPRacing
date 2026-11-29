using UnityEngine;

public class S_Credits : MonoBehaviour
{
    public GameObject credits;
    public bool creditsOpen = false;

    public void CreditsToggle()
    {
        creditsOpen = !creditsOpen;
        credits.SetActive(creditsOpen);
    }
}
