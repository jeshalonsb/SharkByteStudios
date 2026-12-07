using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class DeckBuilderManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] Inventory inventory;
    public List<string> fullDeckList; //all possible cards
    public List<string> deckList; //this is what player owns

    public List<bool> checkLockList; //bool for if its locked
    public List<string> unlockedDeckList; //strings of unlocked cards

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
    [SerializeField] private bool DBActive = false; //if full normal db is up (place where we do stuff)
    [SerializeField] private bool dbLoad = false; //if load screen
    //[SerializeField] private GameObject loadDBScene;
    [SerializeField] private GameObject dbScreen;
    [SerializeField] private GameObject quitButton;

    [SerializeField] bool doOnce = false;
    [SerializeField] bool waitDone = false;

    [SerializeField] bool deckOpen = false;
    [SerializeField] private GameObject modeButton;
    [SerializeField] private GameObject deckInformation;
    [SerializeField] private GameObject progress;

    [SerializeField] private List<GameObject> CardSlots; //UI game object where cards go
    [SerializeField] private GameObject GridParent; //parent gameobject that holds grid of card slots

    [SerializeField] private List<GameObject> DeckSlots;
    [SerializeField] private GameObject GridParentDeck;

    [SerializeField] private List<Sprite> CardSprites; //UI sprites to update card with sprite
    [SerializeField] private Sprite tempsprite;
    [SerializeField] private Sprite backsprite;
    [SerializeField] private Color tempcolor;

    [SerializeField] private GameObject TemplateCard; //what cards copy
    [SerializeField] private GameObject deckArea; //where deck moves to
    [SerializeField] private List<GameObject> PhysicalInventory;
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
        if(finishedTyping) { Cutscene(); }

        DisplayCards();
        ScrollCards();
    }


    public void HangarReturn()
    {
        SceneManager.LoadScene("HangarLevel");
    }

    public void MainMenuReturn()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Init()
    {
        if (bootText == null) { bootText = GameObject.Find("ScreenBootUpText"); }
        if (typetext == null) { bootText.GetComponent<TypeText>(); }

        if(quitButton == null) { quitButton = GameObject.Find("ReturnToHangar"); }
        //if (loadDBScene == null) { loadDBScene = GameObject.Find("LoadDB"); }
        if (dbScreen == null) { dbScreen = GameObject.Find("OnScreen"); }

        if (inventory == null)
        {
            GameObject temp = GameObject.Find("DDOL");
            inventory = temp.GetComponent<Inventory>();
            tutorialManager = temp.GetComponent<TutorialManager>();
            tutorial = tutorialManager.tutorial;
        }

        if(touchManager == null) { touchManager = GameObject.Find("TouchManager").GetComponent<TouchManager>(); }

        if (inventory != null) 
        { 
            fullDeckList = inventory.fullDeckList;
            deckList = inventory.deckList;
            unlockedDeckList = inventory.unlockedDeckList;
            checkLockList = inventory.checkLockList;
        }

        if(GridParent == null) { GridParent = GameObject.Find("CardLayoutGrid"); }
        if(GridParentDeck == null) { GridParentDeck = GameObject.Find("CardLayoutGrid-Deck"); }
        if(modeButton == null) { modeButton = GameObject.Find("OpenDeck"); }
        if(deckInformation == null) { deckInformation = GameObject.Find("DeckInfo"); }
        if(progress == null) {progress = GameObject.Find("Progress");}

        if(TemplateCard == null) { TemplateCard = GameObject.Find("TemplateCard"); }

        //Set up DB cards
        PhysicalInventory = new List<GameObject>();
        LoadInventorytoUI();
        UpdateCardUI();

        if(tutorial) {UpdateTutorial(1);}
    }

    public void UpdateCardData()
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
        foreach (Transform child in GridParent.transform) //get children buttons from the grid
        {
            temp = child.gameObject;
            CardSlots.Add(temp);
        }

        foreach (GameObject CardSlot in CardSlots) //set them all active ...
        {
            CardSlot.SetActive(true);
        }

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

    void DisplayCards()
    {
        UpdateTextUI();
        int unlockNum = unlockedDeckList.Count; //grab how many cards are unlocked

        //Storage
        string cardName; //text string of card
        TextMeshProUGUI cardNameText; //tmp of card

        Transform tempTransform;
        Image tempimage;
        GameObject temp;

        for (int i = 0; i < CardSlots.Count; i++) //for each card unlocked, set it to game object and set the card slot to active
        {
            if ((i + page) >= unlockedDeckList.Count) { cardName = "Card Name"; } //if out of range
            else //if in range
            {
                cardName = unlockedDeckList[i + page]; //set the text on the card to be the card name
            }

            if (deckList.Contains(cardName)) { cardName = "Card Name"; } //if card is in deck, show blank card

            //SET SPRITE
            tempTransform = CardSlots[i].GetComponent<Transform>(); //grab transform of card slot
            temp = tempTransform.gameObject;
            tempimage = temp.GetComponent<Image>();
            tempsprite = GetSprite(cardName);
            tempimage.sprite = tempsprite;
            tempimage.color = tempcolor;

            //SET NAME
            temp = tempTransform.GetChild(1).gameObject; //grab the child of card slot
            cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardNameText.text = cardName;

            if(cardName == "Card Name") //if no card name then hide the behind text shadow
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(false);
                temp = tempTransform.GetChild(2).gameObject;
                cardNameText = temp.GetComponent<TextMeshProUGUI>();
                cardNameText.text = GetDisplayText(cardName);
                temp.SetActive(false);
            }
            else 
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(true);
                temp = tempTransform.GetChild(2).gameObject;
                cardNameText = temp.GetComponent<TextMeshProUGUI>();
                cardNameText.text = GetDisplayText(cardName);
                temp.SetActive(true);
            }
        }

        //Deck
        cardName = "";
        cardNameText = null; 

        tempTransform = null;
        tempimage = null;
        temp = null;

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

            if (cardName == "Card Name") //if no card name then hide the behind text shadow
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(false);
                temp = tempTransform.GetChild(2).gameObject;
                cardNameText = temp.GetComponent<TextMeshProUGUI>();
                cardNameText.text = GetDisplayText(cardName);
                temp.SetActive(false);
            }
            else
            {
                temp = tempTransform.GetChild(0).gameObject;
                temp.SetActive(true);
                temp = tempTransform.GetChild(2).gameObject;
                cardNameText = temp.GetComponent<TextMeshProUGUI>();
                cardNameText.text = GetDisplayText(cardName);
                temp.SetActive(true);
            }
        }
    }

    Sprite GetSprite(string card) //grab the sprite data for the card and update it when rendering the cards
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

    public void Cutscene()
    {
        doOnce = true;
        if (startScreen)
        {
            if(touchManager.clickHeld) { waitDone = true; }
            //UnloadTextFunction(bootText);
            StartCoroutine(Wait(0.5f)); 
            if (waitDone)
            {
                bootText.SetActive(false);

                waitDone = false;
                DBActive = true;
            }
        }

        if (DBActive)
        {
            dbLoad = false;
            startScreen = false;
            quitButton.SetActive(true);
            dbScreen.SetActive(true);
            DisplayCards();
        }

        if(deckOpen) { GridParentDeck.SetActive(true); deckArea.SetActive(false); GridParent.SetActive(false); }
        if(!deckOpen) { GridParentDeck.SetActive(false); deckArea.SetActive(true); GridParent.SetActive(true); }
    }

    public string GetDisplayText(string cardName) 
    {
        string displayText = "";
        if(cardName.Contains("Damage")) { displayText = "DAMAGE"; }
        if(cardName.Contains("Combo")) { displayText = "COMBO"; }
        if(cardName.Contains("Repair")) { displayText = "REPAIR"; }
        if(cardName.Contains("Buff")) { displayText = "MULT"; }
        if(cardName.Contains("Flamethrower")) { displayText = "FLAME THROWER"; }
        if(cardName.Contains("Shield")) { displayText = "SHIELD"; }
        if(cardName.Contains("Heal")) { displayText = "REPAIR+ TIME"; }
        return displayText;
    }

    public IEnumerator Wait(float delay)
    {
        yield return new WaitForSeconds(delay);
        waitDone = true;
    }

    public void ScrollCards()
    {
        if(!deckOpen)
        {
            if (swipeY == 1 && (page <= unlockedDeckList.Count)) //if swipe down and the page number is not more than possible cards
            {
                page = page + CardSlots.Count;
                if (page > unlockedDeckList.Count) { float pageNumber = (float)unlockedDeckList.Count / page; page = (Mathf.CeilToInt(pageNumber)) * CardSlots.Count; }
                DisplayCards();
            }

            if (swipeY == -1 && (page >= 0)) //if swipe up and the page number is not less than 0
            {
                page = page - CardSlots.Count;
                if (page < 0) { page = 0; }
                DisplayCards();
            }
        }

        if(deckOpen)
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

        if((swipeX == 1 || swipeX == -1) && PhysicalInventory.Count > 0 && !deckOpen) //if swipe left or right, and physical inventory has cards
        {
            int childCount = deckArea.transform.childCount; //count how many children in deck area
            GameObject topCard = deckArea.transform.GetChild(childCount - 1).gameObject; //get the top card

            Vector3 offset = new Vector3(swipeX * 9, 0, 0); //animate the swipe
            CardLocation(topCard, deckArea.transform.position + offset, swipeduration);

            topCard.transform.SetAsFirstSibling(); //move it to the back

            PhysicalInventory.RemoveAt(childCount - 1); //to move it to the corresponding index in the list we delete it and insert it at beginning
            PhysicalInventory.Insert(0, topCard);
        }
    }

    public void LoadInventorytoUI() //for when you return to scene and already have stuff in inventory
    {
        foreach(string cardName in deckList)
        {
            AddCardToDeckUI(cardName, deckArea);
        }

        foreach(GameObject card in PhysicalInventory) {StartCoroutine(MoveCard(card, deckArea, dragduration));}
    }

    public void AddCardToDeckUI(string card, GameObject button)
    {
        if(inventory.deckList.Count < inventory.deckSize)
        {
            GameObject temp = Instantiate(TemplateCard, deckArea.transform);
            CardLocation(temp, button.transform.position, dragduration);
            PhysicalInventory.Add(temp);
            //SET SPRITE
            Transform tempTransform = temp.transform; //grab transform of card slot
            Image tempimage = temp.GetComponent<Image>();
            tempsprite = GetSprite(card);
            tempimage.sprite = tempsprite;
            tempimage.color = Color.white;

            //SET NAME
            temp = tempTransform.GetChild(1).gameObject; //grab the child of card slot
            TextMeshProUGUI cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardNameText.text = card;

            temp = tempTransform.GetChild(0).gameObject;
            temp.SetActive(true);
            temp = tempTransform.GetChild(2).gameObject;
            cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardNameText.text = GetDisplayText(card);
            temp.SetActive(true);


            DisplayCards();
        }
        else { Debug.Log("Inventory Full!"); }
    }

    public void CardLocation(GameObject temp, Vector3 position, float duration)
    {
        temp.transform.position = position;
        StartCoroutine(MoveCard(temp, deckArea, duration));

        if(tutorial) {UpdateTutorial(2);}
    }

    public IEnumerator MoveCard(GameObject card, GameObject DeckArea, float duration)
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
        card.transform.position = endPosition; //if it doesnt in time it tps to end 
    }

    public void RemoveCardFromDeckUI(string card, GameObject button)
    {
        if (!deckOpen)
        {
            int listIndex = PhysicalInventory.IndexOf(button);
            Destroy(PhysicalInventory[listIndex]);
            PhysicalInventory.RemoveAt(listIndex);
        }

        if (deckOpen)
        {
            int listIndex;
            GameObject cardTextChild;
            TextMeshProUGUI cardTMP;

            foreach (GameObject cardObject in PhysicalInventory)
            {
                cardTextChild = cardObject.transform.GetChild(1).gameObject;
                cardTMP = cardTextChild.GetComponent<TextMeshProUGUI>();
                if (cardTMP.text == card) { listIndex = PhysicalInventory.IndexOf(cardObject); Destroy(PhysicalInventory[listIndex]); PhysicalInventory.RemoveAt(listIndex); break; }
            }
        }

        DisplayCards();
    }

    public void DeckShowButton()
    {
        deckOpen = !deckOpen;
        page = 0;
        TextMeshProUGUI modeText;
        GameObject modeTextChild;
        string mode;
        if (deckOpen) { mode = "Storage"; }
        else { mode = "Deck"; }

        modeTextChild = modeButton.transform.GetChild(0).gameObject; //grab the child of card slot
        modeText = modeTextChild.GetComponent<TextMeshProUGUI>();
        modeText.text = mode;
    }

    public void UpdateTextUI()
    {
        if(deckInformation != null)
        {
            GameObject temp = deckInformation.transform.GetChild(1).gameObject;
            TextMeshProUGUI deckTMP = temp.GetComponent<TextMeshProUGUI>();
            int deckSize = inventory.deckSize;
            int deckCount = deckList.Count;
            deckTMP.text = $"{deckCount}/{deckSize}";

        }

        if(progress != null) 
        {
            GameObject temp = progress.transform.GetChild(1).gameObject;
            TextMeshProUGUI progressTMP = temp.GetComponent<TextMeshProUGUI>();
            int unlockedCards = inventory.unlockedDeckList.Count;
            int allCards = fullDeckList.Count;
            progressTMP.text = $"{unlockedCards}/{allCards}";
        }
    }

    public void UpdateTutorial(int task)
    {
        if(task == 1) { tutorialManager.DeckRoomEnterCheck();}
        if(task == 2) { tutorialManager.DeckRoomFillDeckCheck();}
    }
}

