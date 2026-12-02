using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class LevelLoad : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public HangarManager hangarManager;

    [SerializeField] private string planetName;
    Inventory inventory;
    [SerializeField] private GameObject DDOL;
    private List<string> deckList;

    [SerializeField] private bool endless;
    [SerializeField] private List<string> activePlanets;
    void Start()
    {
        DDOL = GameObject.Find("DDOL");
        inventory = DDOL.GetComponent<Inventory>();
        deckList = inventory.deckList;
        endless = inventory.endless;
        activePlanets = inventory.activePlanets;
    }

    public void OpenLevel()
    {
        if(deckList.Count == 0) { Debug.Log("No Deck Found.");} //if you dont have a deck
        else //if you have a deck selected
        {
            Play();
        }
    }

    public void Play() 
    {
        if(endless) 
        {
            if(!activePlanets.Contains(planetName)) { Debug.Log("Can't chose this planet."); }
            else { hangarManager.StartBattle(sceneName); inventory.planetInfo = planetName; }
        }
        else { hangarManager.StartBattle(sceneName); inventory.planetInfo = planetName; }
    }
}