using UnityEngine;

public class S_Feet : MonoBehaviour
{
    public SO_PlayerData playerData;
    public GameObject wheelCar;
    public GameObject feetCar;

    private void Start()
    {
        playerData.feet = false;
    }

    public void FeetToggle()
    {
        playerData.feet = !playerData.feet;

        wheelCar.SetActive(!playerData.feet);
        feetCar.SetActive(playerData.feet);
    }
}
