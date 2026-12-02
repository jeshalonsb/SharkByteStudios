using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static MechUpgradeManager;
using static UnityEngine.GraphicsBuffer;

public class EndlessPlanetManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] Inventory inventory;
    public List<string> unlockedPlanets;
    public string planetInfo;

    [Header("Touch Controls")]
    public int swipeX; //-1 = left, 0 default, 1 = right 
    public int swipeY; //-1 = down, 0 default, 1 = up
    private TouchManager touchManager;

    [Header("Planets")]
    [SerializeField] private GameObject planetParent;
    [SerializeField] private List<GameObject> planetGameObjects;

    [Header("Music")]
    public AudioSource audio;
    public AudioMixerGroup musicMixerGroup;

    [Header("Start Screen")]
    [SerializeField] private bool finishedTyping = false;
    [SerializeField] private GameObject bootText;
    [SerializeField] private TypeText typetext;
    bool startScreen = true; //turns false when unloaded, is start screen on

    [Header("Planet Screen")]
    [SerializeField] private bool PlanetScreenActive = false; //if full normal db is up (place where we do stuff)

    [SerializeField] private GameObject PlanetScreen;

    [SerializeField] bool waitDone = false;

    [Header("Planet Sprite Info")]
    [SerializeField] private Color tempcolor;
    [SerializeField] private Color activeColor;
    [SerializeField] private Color disabledColor;

    public void Awake()
    {
        audio = GetComponent<AudioSource>();

        if (audio != null && musicMixerGroup != null)
        {
            audio.outputAudioMixerGroup = musicMixerGroup;
        }

        Init();
    }

    public void Init() 
    {
        if (inventory == null)
        {
            GameObject temp = GameObject.Find("DDOL");
            inventory = temp.GetComponent<Inventory>();
        }

        if(inventory != null) 
        {
            unlockedPlanets = inventory.activePlanets;
        }

        if (touchManager == null) { touchManager = GameObject.Find("TouchManager").GetComponent<TouchManager>(); }

        if (bootText == null) { bootText = GameObject.Find("ScreenBootUpText"); }
        if (typetext == null) { bootText.GetComponent<TypeText>(); }

        if (PlanetScreen == null) { PlanetScreen = GameObject.Find("OnScreen"); }
        if (planetParent == null) { planetParent = GameObject.Find("Planet"); }

        GetPlanet();
    }

    public void Update() 
    {
        swipeX = touchManager.SwipeX();
        swipeY = touchManager.SwipeY();

        if (touchManager.clickHeld) { typetext = null; finishedTyping = true; } //skip cutscene if you press

        if (typetext != null) { finishedTyping = typetext.Finish; }
        if (finishedTyping) { Cutscene(); }

        if(inventory != null) { unlockedPlanets = inventory.activePlanets; }

    }

    public void Cutscene() 
    {
        if (startScreen)
        {
            if (touchManager.clickHeld) { waitDone = true; }
            //UnloadTextFunction(bootText);
            StartCoroutine(Wait(0.5f));
            if (waitDone)
            {
                bootText.SetActive(false);

                waitDone = false;
                PlanetScreenActive = true;
            }
        }

        if (PlanetScreenActive)
        {
            startScreen = false;
            PlanetScreen.SetActive(true);
        }
    }

    public void UpdatePlanetSprites()
    {
        GameObject temp; Transform tempTransform;
        Image tempImage;
        string planetName = "";

        foreach (GameObject planet in planetGameObjects) //get planet and update sprite 
        {
            tempTransform = planet.GetComponent<Transform>();
            temp = tempTransform.GetChild(1).gameObject;
            planetName = temp.GetComponent<TextMeshProUGUI>().text;
            
            if(inventory.activePlanets.Contains(planet.name))
            {
                temp = tempTransform.GetChild(0).gameObject;
                tempImage = temp.GetComponent<Image>();
                tempImage.color = activeColor;
                Debug.Log("Changed Color for " + planet.name + " to Active");
            }
            else
            {
                temp = tempTransform.GetChild(0).gameObject;
                tempImage = temp.GetComponent<Image>();
                tempImage.color = disabledColor;
                Debug.Log("Changed Color for " + planet.name + " to Active");
            }
        }
    }

    public void GetPlanet() //get all planet buttons from ui grid, put them in list
    {
        GameObject temp;

        foreach (Transform child in planetParent.transform) //get children buttons from the grid
        {
            temp = child.gameObject;
            planetGameObjects.Add(temp);
        }

        UpdatePlanetSprites();
    }

    public void PlanetSwitch(string planet)
    {
        if(inventory.activePlanets.Contains(planet)) 
        {
            inventory.activePlanets.Remove(planet);
        }
        else
        {
            inventory.activePlanets.Add(planet);
        }

        UpdatePlanetSprites();
    }

    public void RandomPlanets() 
    {
        inventory.activePlanets.Clear(); //clear selected list
        string planetName;
        List<string> planetOptions = new List<string>() {"Nature Planet", "Robot Planet", "Round Planet", "Undead Planet"}; //round planet is crab planet, these are planet options
        int planetAmount = 0; planetAmount = UnityEngine.Random.Range(0,4); //pick amount of unlocked planets

        for (int i = 0; i < planetAmount; i++)  //fill active planet list with planets from options list
        {
            int randomIndex = UnityEngine.Random.Range(0,4);
            if (inventory.activePlanets.Contains(planetOptions[randomIndex])) { i--; } //ensures no duplicates, reroll instead
            else { inventory.activePlanets.Add(planetOptions[randomIndex]); }
        }

        UpdatePlanetSprites();
    }

    public IEnumerator Wait(float delay)
    {
        yield return new WaitForSeconds(delay);
        waitDone = true;
    }

    public void HangarReturn()
    {
        SceneManager.LoadScene("HangarLevel");
    }
}
