using UnityEngine;

public class Credits : MonoBehaviour
{
    public GameObject creditPanel;
    public GameObject planets;
    public GameObject ship;

    public void Start()
    {
        creditPanel.SetActive(false);
        ship.SetActive(true);
        planets.SetActive(true);
    }
    public void OpenCredits()
    {
        creditPanel.SetActive(true);
        ship.SetActive(false);
        planets.SetActive(false);
    }
    public void CloseCredits()
    {
        creditPanel.SetActive(false);
        ship.SetActive(true);
        planets.SetActive(true);
    }

}
