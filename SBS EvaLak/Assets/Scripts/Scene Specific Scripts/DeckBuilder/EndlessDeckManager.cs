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

public class EndlessDeckManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] Inventory inventory;
    public List<string> fullDeckList; //all possible cards
    public List<string> deckList; //this is what player owns

    public List<bool> checkLockList; //bool for if its locked
    public List<string> unlockedDeckList; //strings of unlocked cards

    [Header("Decks")]
    [SerializeField] private List<string> StandardDeck;
    [SerializeField] private List<string> NoHealDeck;
    [SerializeField] private List<string> NoBuffDeck;
    [SerializeField] private List<string> CounterDeck;
    [SerializeField] private List<string> GimmickDeck;

    public string DeckChoice;

    [Header("Touch Controls")]
    public int swipeX; //-1 = left, 0 default, 1 = right 
    public int swipeY; //-1 = down, 0 default, 1 = up
    private TouchManager touchManager;

    [Header("Music")]
    public AudioSource audio;
    public AudioMixerGroup musicMixerGroup;

    [Header("Start Screen")]
    [SerializeField] private bool finishedTyping = false;
    [SerializeField] private GameObject bootText;
    [SerializeField] private TypeText typetext;
    bool startScreen = true; //turns false when unloaded, is start screen on

    [Header("DB Screen")]
    [SerializeField] private bool DeckScreenActive = false; //if full normal db is up (place where we do stuff)

    [SerializeField] private GameObject DeckScreen;
    [SerializeField] private GameObject DeckOptions;

    [SerializeField] bool waitDone = false;

    [Header("See Deck")]
    [SerializeField] bool deckOpen = false;
    [SerializeField] private GameObject modeButton;
    [SerializeField] private GameObject deckInformation;
    [SerializeField] private GameObject streakInformation;

    [SerializeField] private List<GameObject> DeckSlots;
    [SerializeField] private GameObject GridParentDeck;

    [Header("Card Sprites")]
    [SerializeField] private List<Sprite> CardSprites; //UI sprites to update card with sprite
    [SerializeField] private Sprite tempsprite;
    [SerializeField] private Sprite backsprite;
    [SerializeField] private Sprite deckSprite;
    [SerializeField] private Color tempcolor;

    [Header("Animate Cards")]
    [SerializeField] private GameObject TemplateCard; //what cards copy
    [SerializeField] private GameObject deckArea; //where deck moves to

    private float moveSpeed = 10f;
    private float dragduration = 1f;
    private float swipeduration = 0.5f;

    public TutorialManager tutorialManager;
    public bool tutorial;

    [SerializeField] private int page = 0; //this is the page number, for the scroll, each time you scroll it increases by CardSlot.Count (12)

    public void Awake()
    {
        audio = GetComponent<AudioSource>();

        if (audio != null && musicMixerGroup != null)
        {
            audio.outputAudioMixerGroup = musicMixerGroup;
        }

        Init();
    }

    public void Update()
    {
        swipeX = touchManager.SwipeX();
        swipeY = touchManager.SwipeY();

        if (touchManager.clickHeld) { typetext = null; finishedTyping = true; } //skip cutscene if you press
        if (typetext != null) { finishedTyping = typetext.Finish; }
        if (finishedTyping) { Cutscene(); }

        DisplayCards();
        ScrollCards();
    }
    public IEnumerator Wait(float delay)
    {
        yield return new WaitForSeconds(delay);
        waitDone = true;
    }

    public void Init()
    {
        if (inventory == null)
        {
            GameObject temp = GameObject.Find("DDOL");
            inventory = temp.GetComponent<Inventory>();
            tutorialManager = temp.GetComponent<TutorialManager>();
            tutorial = tutorialManager.tutorial;
        }

        if (touchManager == null) { touchManager = GameObject.Find("TouchManager").GetComponent<TouchManager>(); }

        if (inventory != null)
        {
            UpdateCardData();
        }

        if (bootText == null) { bootText = GameObject.Find("ScreenBootUpText"); }
        if (typetext == null) { bootText.GetComponent<TypeText>(); }

        if (TemplateCard == null) { TemplateCard = GameObject.Find("TemplateCard"); }

        if (DeckScreen == null) { DeckScreen = GameObject.Find("OnScreen"); }
        if (deckArea == null) { deckArea = GameObject.Find("DeckArea"); }
        if (GridParentDeck == null) { GridParentDeck = GameObject.Find("CardLayoutGrid-Deck"); }
        if (modeButton == null) { modeButton = GameObject.Find("OpenDeck"); }
        if (deckInformation == null) { deckInformation = GameObject.Find("DeckInfo"); }
        if (streakInformation == null) { streakInformation = GameObject.Find("StreakInfo"); }

        UpdateCardUI();

        if(tutorial) { UpdateTutorial(1); }

    }
    public void UpdateCardData() //get info of what is currently saved in inventory
    {
        fullDeckList = inventory.fullDeckList;
        deckList = inventory.deckList;
        unlockedDeckList = inventory.unlockedDeckList;
        checkLockList = inventory.checkLockList;
    }

    public void UpdateCardUI()
    {
        GetCards();
        DisplayCards();
    }

    void GetCards() //get all card slots from ui grid, put them in list
    {
        GameObject temp;

        foreach (Transform child in GridParentDeck.transform) //get children buttons from the grid
        {
            temp = child.gameObject;
            DeckSlots.Add(temp);
        }

        foreach (GameObject DeckSlot in DeckSlots) //set them all active ...
        {
            DeckSlot.SetActive(true);
        }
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
                DeckScreenActive = true;
            }
        }

        if (DeckScreenActive)
        {
            startScreen = false;
            DeckScreen.SetActive(true);
            DisplayCards();
        }

        if (deckOpen) { GridParentDeck.SetActive(true); deckArea.SetActive(false); DeckOptions.SetActive(false); }
        if (!deckOpen) { GridParentDeck.SetActive(false); deckArea.SetActive(true); DeckOptions.SetActive(true); }
    }

    void DisplayCards()
    {
        UpdateTextUI();

        //Deck
        string cardName; //text string of card
        TextMeshProUGUI cardNameText; //tmp of card

        Transform tempTransform;
        Image tempimage;
        GameObject temp;

        for (int i = 0; i < DeckSlots.Count; i++) //for each card unlocked, set it to game object and set the card slot to active
        {
            if ((i + page) >= deckList.Count) { cardName = "Card Name"; } //if out of range
            else //if in range
            {
                cardName = deckList[i + page]; //set the text on the card to be the card name
            }

            //SET SPRITE
            tempTransform = DeckSlots[i].GetComponent<Transform>(); //grab transform of card slot
            temp = tempTransform.gameObject;
            tempimage = temp.GetComponent<Image>();
            tempsprite = GetSprite(cardName);
            tempimage.sprite = tempsprite;
            tempimage.color = tempcolor;

            //SET NAME
            temp = tempTransform.GetChild(1).gameObject; //grab the child of card slot
            cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardNameText.text = cardName;
            if (cardName == "Card Name")
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(false);
            }
            else
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(true);
            }
        }
    }

    Sprite GetSprite(string card) //grab the sprite data for the card and update it when rendering the cards
    {
        if (deckOpen)
        {
            if (inventory.fullDeckList.Contains(card))
            {
                int index = inventory.fullDeckList.IndexOf(card);
                return CardSprites[index];
            }

            else
            {
                return backsprite;
            }
        }

        else { return null; }
    }

    public void ScrollCards()
    {
        if (deckOpen)
        {
            if (swipeY == 1 && (page <= deckList.Count)) //if swipe down and the page number is not more than possible cards
            {
                page = page + DeckSlots.Count;
                if (page > deckList.Count) { float pageNumber = (float)deckList.Count / page; page = (Mathf.CeilToInt(pageNumber)) * DeckSlots.Count; }
                DisplayCards();
            }

            if (swipeY == -1 && (page >= 0)) //if swipe up and the page number is not less than 0
            {
                page = page - DeckSlots.Count;
                if (page < 0) { page = 0; }
                DisplayCards();
            }
        }
    }

    public void AddCardToDeckUI(string card, GameObject button)
    {
        GameObject temp = Instantiate(TemplateCard, deckArea.transform);
        CardLocation(temp, button.transform.position, dragduration);

        Transform tempTransform = temp.transform; //grab transform of card slot
        //SET NAME
        temp = tempTransform.GetChild(0).gameObject; //grab the child of card slot
        TextMeshProUGUI cardNameText = temp.GetComponent<TextMeshProUGUI>();
        cardNameText.text = card;

        DisplayCards();
    }

    public void CardLocation(GameObject temp, Vector3 position, float duration) //Set Cards Start Location
    {
        temp.transform.position = position;
        StartCoroutine(MoveCard(temp, deckArea, duration)); //Move the Card to End Location
    }

    public IEnumerator MoveCard(GameObject card, GameObject DeckArea, float duration) //Move the Card from where it is to where it'll go
    {
        float elapsedTIme = 0f;
        Vector3 startPosition = card.transform.position;
        Vector3 endPosition = DeckArea.transform.position;

        while (elapsedTIme < duration)
        {
            float t = elapsedTIme / duration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            card.transform.position = Vector3.Lerp(startPosition, endPosition, smoothT);

            elapsedTIme += Time.deltaTime;
            yield return null;
        }

        card.transform.position = endPosition;
        Destroy(card);
    }

    public void DeckShowButton()
    {
        deckOpen = !deckOpen;
        page = 0;
        TextMeshProUGUI modeText;
        GameObject modeTextChild;
        string mode;
        if (deckOpen) { mode = "Options"; }
        else { mode = "Deck"; }

        modeTextChild = modeButton.transform.GetChild(0).gameObject; //grab the child of card slot
        modeText = modeTextChild.GetComponent<TextMeshProUGUI>();
        modeText.text = mode;
    }

    public void UpdateTextUI()
    {
        if (deckInformation != null)
        {
            GameObject temp = deckInformation.transform.GetChild(1).gameObject;
            TextMeshProUGUI deckTMP = temp.GetComponent<TextMeshProUGUI>();
            deckTMP.text = $"{DeckChoice}";
        }

        if (streakInformation != null)
        {
            GameObject temp = streakInformation.transform.GetChild(1).gameObject;
            TextMeshProUGUI streakTMP = temp.GetComponent<TextMeshProUGUI>();
            streakTMP.text = $"{inventory.battleNum}";
        }
    }

    public void HangarReturn()
    {
        inventory.SendDeckToInventory(deckList);
        SceneManager.LoadScene("HangarLevel");
    }

    public void ChooseDeckButton(string deck)
    {
        DeckChoice = deck;
        List<string> SetDeckList = new List<string>();

        switch (deck)
        {
            case "Standard":
                SetDeckList = StandardDeck;
                break;
            case "No Heal":
                SetDeckList = NoHealDeck;
                break;
            case "No Buff":
                SetDeckList = NoBuffDeck;
                break;
            case "Combo":
                SetDeckList = CounterDeck;
                break;
            case "Gimmick":
                SetDeckList = GimmickDeck;
                break;
            case "Random":
                for (int i = 0; i < inventory.deckSize; i++)
                {
                    int RandomCardIndex = UnityEngine.Random.Range(0, inventory.fullDeckList.Count);
                    string RandomCard = inventory.fullDeckList[RandomCardIndex];
                    SetDeckList.Add(RandomCard);
                }
                break;
        }
        ChooseDeck(SetDeckList);
    }

    public void ChooseDeck(List<string> deck)
    {
        deckList = deck;
        string deckName = "";
        GameObject myButtonGameObject = EventSystem.current.currentSelectedGameObject;
        if (myButtonGameObject == null) { Debug.Log("Unable to find GameObject."); }
        else
        {
            Button myButton = myButtonGameObject.GetComponent<Button>();
            Transform tempTransform = myButtonGameObject.GetComponent<Transform>();
            GameObject temp = tempTransform.GetChild(1).gameObject; //grab the child of card slot

            TextMeshProUGUI cardTypeText = temp.GetComponent<TextMeshProUGUI>();
            deckName = cardTypeText.text;
            Debug.Log("Selected " + deckName);
        }
        AddCardToDeckUI(deckName, myButtonGameObject);
        if(tutorial) {UpdateTutorial(2);}
    }

    public void UpdateTutorial(int task)
    {
        if(task == 1) { tutorialManager.DeckRoomEnterCheck();}
        if(task == 2) { tutorialManager.DeckRoomFillDeckCheck();}
    }
}
