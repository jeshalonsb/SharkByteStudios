using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MechUpgradeManager : MonoBehaviour
{
    [Header("Init")]
    private Inventory inventory;
    private GameObject DDOL;
    [SerializeField] private CameraControl cameraControl;
    [SerializeField] private GameObject mainCamera;
    [SerializeField] private bool debug;

    [Header("Card Information")]
    [SerializeField] private string cardName;
    [SerializeField] private List<string> mechDeckList; //list of mech cards unlocked by player
    [SerializeField] private List<string> fullmechDeckList; //full mech deck, stored in inventory so rewards can access it
    private string cardChange; //shorthand what does card change
    public enum CardType { head, arms, legs }
    public CardType type;
    [SerializeField] private List<CardType> mechCardType; //list of all locations for full mech deck

    [SerializeField] private List<string> cardEffectList; //list of all possible effects for full mech deck
    private string cardEffect;

    public List<string> cardEffectsActive; //list of active effects from the cards in the mech upgrade script, to send to inventory

    [SerializeField] private List<int> cardEffectValueList; //these are the values for the effects of each card, so if damage is 5 then that should be 5 at the index for that card here

    public enum CardEffectType { damage, energy, health }
    public CardEffectType effectType;


    [Header("UI Setup")]
    public List<GameObject> UICardObjectList;
    public List<Sprite> UICardSprites;
    public List<Sprite> CardSlotEmpty;
    [SerializeField] private GameObject SortCards;

    //data stored for button press

    [SerializeField] private Color HeadColor;
    [SerializeField] private Color ArmsColor;
    [SerializeField] private Color LegsColor;

    [SerializeField] private Color tempcolor;
    [SerializeField] private Sprite tempsprite;
    [SerializeField] private Image tempimage;
    [SerializeField] private GameObject temp;
    [SerializeField] private int index;
    [SerializeField] private CardType SlotType;

    [SerializeField] private GameObject returnSlot;
    [SerializeField] private GameObject debugButton;

    //buttons from Camera Control
    [SerializeField] private GameObject upHeadButton;
    [SerializeField] private GameObject upArmsButton;
    [SerializeField] private GameObject downArmsButton;
    [SerializeField] private GameObject downLegsButton;

    private TextMeshProUGUI cardNameText;
    [SerializeField] private GameObject currentButton;
    [SerializeField] private GameObject lastButton;

    [Header("STAT UI")]
    [SerializeField] private TextMeshProUGUI DamageStatText;
    [SerializeField] private TextMeshProUGUI DamageStatTextIncrease;

    [SerializeField] private TextMeshProUGUI HealthStatText;
    [SerializeField] private TextMeshProUGUI HealthStatTextIncrease;

    [SerializeField] private TextMeshProUGUI EnergyStatText;
    [SerializeField] private TextMeshProUGUI EnergyStatTextIncrease;

    private int stat;

    [SerializeField] private GameObject animationSpace;
    [SerializeField] private GameObject template;
    [SerializeField] private List<GameObject> animationInventory;

    [Header("Send To Inventory")]
    [SerializeField] private string HeadCardSlot;
    [SerializeField] private string ArmsCardSlot;
    [SerializeField] private string LegsCardSlot;

    [SerializeField] private string specialEffect1; //if there is a special effect, like an ability to play twice it stores here
    [SerializeField] private string specialEffect2;
    [SerializeField] private string specialEffect3;

    [SerializeField] private int HeadCardSlotValue; //int of the value of the effect, FOR LATER rn it defaults to plus 1
    [SerializeField] private int ArmsCardSlotValue;
    [SerializeField] private int LegsCardSlotValue;
    [SerializeField] private bool isMoving = false;

    [Header("Tutorial")]
    public bool tutorial;
    public TutorialManager tutorialManager;


    private void Start()
    {
        Init();

        GetCards();
        GetInventoryData();
        DisplayCards();

        UpdateStatUI();
        debug = inventory.debug;
    }

    private void Update()
    {
        if (currentButton != EventSystem.current.currentSelectedGameObject) { lastButton = currentButton; }

        StartCoroutine(WaitForUpdate());

        //UpdateInventoryData();
        UpdateStatUI();

        returnSlot.SetActive(true);
        debug = inventory.debug;
        debugButton.SetActive(debug);
    }

    void GetCards() //get all card slots from ui grid, put them in list
    {
        GameObject temp;
        foreach (Transform child in SortCards.transform) //get children buttons from the grid
        {
            temp = child.gameObject;
            UICardObjectList.Add(temp);
        }

        foreach (GameObject CardSlot in UICardObjectList) //set them all inactive ...
        {
            CardSlot.SetActive(false);
        }
    }

    Color GetColor(string card) //grab the color data for the card and update it when rendering the cards, this can also be where the sprite is updated in future
    {

        index = fullmechDeckList.IndexOf(card);
        type = mechCardType[index];

        switch (type)
        {
            case CardType.head:
                return HeadColor;
            case CardType.arms:
                return ArmsColor;
            case CardType.legs:
                return LegsColor;
            default:
                return Color.white;
        }
    }

    Sprite GetSprite(string card) //grab the sprite data for the card and update it when rendering the cards
    {
        if (card == "head" || card == "arms" || card == "legs")
        {
            if (card == "head") { return CardSlotEmpty[0]; }
            if (card == "arms") { return CardSlotEmpty[1]; }
            if (card == "legs") { return CardSlotEmpty[2]; }
            else { return null; }
        }
        else if (inventory.fullmechDeckList.Contains(card))
        {
            int index = inventory.fullmechDeckList.IndexOf(card);
            return UICardSprites[index];
        }
        else
        {
            return null;
        }
    }

    CardEffectType GetEffect(string card)
    {
        if (card.Contains("Damage")) { return CardEffectType.damage; }
        if (card.Contains("Energy")) { return CardEffectType.energy; }
        if (card.Contains("Health")) { return CardEffectType.health; }
        else { return CardEffectType.damage; }
    }

    void DisplayCards() //display cards in the card slots of ui
    {
        int unlockNum = mechDeckList.Count; //grab how many cards are in inventory
        Transform tempTransform;
        //GameObject temp;
        //Image tempimage;
        //Color tempcolor;

        for (int i = 0; i < unlockNum; i++) //for each card unlocked, set it to game object and set the card slot to active
        {
            cardName = mechDeckList[i]; //set the text on the card to be the card name

            //SET COLOR
            tempTransform = UICardObjectList[i].GetComponent<Transform>(); //grab transform of card slot
            temp = tempTransform.gameObject;
            tempimage = temp.GetComponent<Image>();
            tempsprite = GetSprite(cardName);
            //tempcolor = GetColor(cardName);
            //tempimage.color = tempcolor;
            tempimage.sprite = tempsprite;

            //SET NAME
            temp = tempTransform.GetChild(0).gameObject; //grab the child of card slot
            cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardNameText.text = cardName;

            //SET ACTIVE
            UICardObjectList[i].SetActive(true); //display the card
            if (HeadCardSlot == cardName) { UICardObjectList[i].SetActive(false); }
            if (ArmsCardSlot == cardName) { UICardObjectList[i].SetActive(false); }
            if (LegsCardSlot == cardName) { UICardObjectList[i].SetActive(false); }
        }
    }

    public void SelectCard() //when a card is pressed, itll be selected THIS IS WHAT CARD SLOTS USE
    {
        if (UICardObjectList.Contains(lastButton)) //if last button was a card slot
        {
            DeSelectCard(lastButton); //deselect last button
        }


        //grab information
        Transform tempTransform;
        tempTransform = currentButton.GetComponent<Transform>();
        temp = tempTransform.GetChild(0).gameObject;
        cardNameText = temp.GetComponent<TextMeshProUGUI>();

        cardName = cardNameText.text; //get card name

        tempimage = currentButton.GetComponent<Image>();
        float alpha;
        tempcolor = tempimage.color;
        alpha = .75f;
        tempcolor.a = alpha;
        tempimage.color = tempcolor; //make the card less visible if selected 
        Debug.Log(currentButton.name);
    }

    void DeSelectCard(GameObject card) //removes visual to show card was de-selected by clicking another item that doesnt work
    {
        temp = card;
        tempimage = card.GetComponent<Image>();
        tempcolor = tempimage.color;
        tempcolor.a = 1f;
        tempimage.color = tempcolor;
    }

    public void SelectMechSlot() //when a slot is pressed, itll be compared to last button press to see if the card can go there THIS IS WHAT MECH SLOTS USE
    {
        //GET MECH TYPE
        if (currentButton == upHeadButton) { SlotType = CardType.head; }
        if (currentButton == upArmsButton || currentButton == downArmsButton) { SlotType = CardType.arms; }
        if (currentButton == downLegsButton) { SlotType = CardType.legs; }

        if (UICardObjectList.Contains(lastButton)) //if last button pressed was a card slot, check info
        {
            temp = lastButton.transform.GetChild(0).gameObject;
            cardNameText = temp.GetComponent<TextMeshProUGUI>();
            cardName = cardNameText.text;

            index = fullmechDeckList.IndexOf(cardName);
            type = mechCardType[index];

            if (type == SlotType) //if types are correct
            {
                AddCard(cardName);
            }
            else //else reset button to look un-selected
            {
                DeSelectCard(lastButton);
            }
        }
        else //else reset button to look un-selected
        {
            DeSelectCard(lastButton);
        }
    }

    public void AddCard(string card) //add card to mech
    {
        //add the card if it works
        switch (SlotType)
        {
            case CardType.head:
                if (HeadCardSlot == "") //if nothing saved in card slot
                {
                    HeadCardSlot = card;

                    lastButton.SetActive(false);
                    AnimateCardToSlot(card, lastButton, currentButton);

                    UpdateButtonText(upHeadButton, card);
                    UpdateButtonSprite(upHeadButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                else
                {
                    AnimateCardToSlot(card, lastButton, currentButton);
                    index = mechDeckList.IndexOf(HeadCardSlot);
                    UICardObjectList[index].SetActive(true);

                    lastButton.SetActive(false);

                    HeadCardSlot = card;

                    UpdateButtonText(upHeadButton, card);
                    UpdateButtonSprite(upHeadButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                break;
            case CardType.arms:
                if (ArmsCardSlot == "") //if nothing saved in card slot
                {
                    ArmsCardSlot = card;

                    lastButton.SetActive(false);
                    AnimateCardToSlot(card, lastButton, currentButton);

                    UpdateButtonText(upArmsButton, card);
                    UpdateButtonText(downArmsButton, card);

                    UpdateButtonSprite(upArmsButton, card);
                    UpdateButtonSprite(downArmsButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                else
                {
                    index = mechDeckList.IndexOf(ArmsCardSlot);
                    UICardObjectList[index].SetActive(true);

                    ArmsCardSlot = card;

                    lastButton.SetActive(false);

                    UpdateButtonText(upArmsButton, card);
                    UpdateButtonText(downArmsButton, card);

                    UpdateButtonSprite(upArmsButton, card);
                    UpdateButtonSprite(downArmsButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                break;
            case CardType.legs:
                if (LegsCardSlot == "") //if nothing saved in card slot
                {
                    LegsCardSlot = card;

                    lastButton.SetActive(false);
                    AnimateCardToSlot(card, lastButton, currentButton);

                    UpdateButtonText(downLegsButton, card);
                    UpdateButtonSprite(downLegsButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                else
                {
                    index = mechDeckList.IndexOf(LegsCardSlot);
                    UICardObjectList[index].SetActive(true);

                    LegsCardSlot = card;

                    lastButton.SetActive(false);

                    UpdateButtonText(downLegsButton, card);
                    UpdateButtonSprite(downLegsButton, card);

                    DetermineValue(card, SlotType);
                    UpdateInventoryData();
                }
                break;
            default:
                break;
        }
    }

    void UpdateButtonText(GameObject button, string text) //update a button's text so it shows visually what is changed
    {
        GameObject textObject = button.transform.GetChild(0).gameObject;
        TextMeshProUGUI textMesh = textObject.GetComponent<TextMeshProUGUI>();
        textMesh.text = text;
    }

    void UpdateButtonSprite(GameObject button, string card) //updates button sprite
    {
        Image buttonImage = button.GetComponent<Image>();
        tempsprite = GetSprite(card);
        buttonImage.sprite = tempsprite;
        if (tempsprite == null) { buttonImage.color = GetColor(card); }
        else { buttonImage.color = Color.white; }
    }

    private IEnumerator WaitForUpdate() //waits for X time to record last button press so it doesnt instantly update
    {
        yield return new WaitForSeconds(1.5f);

        currentButton = EventSystem.current.currentSelectedGameObject;
    }

    void DetermineValue(string card, CardType slot) //update data to send to inventory based on card name, index
    {
        index = fullmechDeckList.IndexOf(card);
        int cardValue = cardEffectValueList[index];

        if (cardEffectList[index] != "") { cardEffect = cardEffectList[index]; } //if card effect is found for that card, save it

        switch (slot)
        {
            case CardType.head:
                HeadCardSlotValue = cardValue;
                if (cardEffect != "") { specialEffect1 = cardEffect; }
                break;
            case CardType.arms:
                ArmsCardSlotValue = cardValue;
                if (cardEffect != "") { specialEffect2 = cardEffect; }
                break;
            case CardType.legs:
                LegsCardSlotValue = cardValue;
                if (cardEffect != "") { specialEffect3 = cardEffect; }
                break;
            default:
                break;
        }
    }

    private string UpdateTextData(string card)
    {
        cardChange = "";
        if (card.Contains("Health")) { cardChange = "health"; }
        if (card.Contains("Energy")) { cardChange = "energy"; }
        if (card.Contains("Damage")) { cardChange = "damage"; }

        return cardChange;
    }

    private void OpenTextData(string card, int slot)
    {
        if (card.Contains("health"))
        {
            if (slot == 0) { HeadCardSlot = "HeadHealth"; }
            else if (slot == 1) { ArmsCardSlot = "ArmsHealth"; }
            else if (slot == 2) { LegsCardSlot = "LegsHealth"; }
            else { Debug.Log("Error no Data."); }
        }
        else if (card.Contains("energy"))
        {
            if (slot == 0) { HeadCardSlot = "HeadEnergy"; }
            else if (slot == 1) { ArmsCardSlot = "ArmsEnergy"; }
            else if (slot == 2) { LegsCardSlot = "LegsEnergy"; }
            else { Debug.Log("Error no Data."); }
        }
        else if (card.Contains("damage"))
        {
            if (slot == 0) { HeadCardSlot = "HeadDamage"; }
            else if (slot == 1) { ArmsCardSlot = "ArmsDamage"; }
            else if (slot == 2) { LegsCardSlot = "LegsDamage"; }
            else { Debug.Log("Error no Data."); }
        }
    }

    void UpdateInventoryData() //update data sent to inventory
    {
        inventory.HeadCardSlot = UpdateTextData(HeadCardSlot); //string of card in each slot
        inventory.ArmsCardSlot = UpdateTextData(ArmsCardSlot);
        inventory.LegsCardSlot = UpdateTextData(LegsCardSlot);

        cardEffectsActive = new List<string> { specialEffect1, specialEffect2, specialEffect3 };
        inventory.cardEffectsActiveList = cardEffectsActive; //list of active effects from the cards in the mech upgrade script, to send to inventory

        inventory.HeadCardSlotValue = HeadCardSlotValue; //int of value in each slot
        inventory.ArmsCardSlotValue = ArmsCardSlotValue;
        inventory.LegsCardSlotValue = LegsCardSlotValue;

        //UpdateStatUI();
    }

    void GetInventoryData() //upon returning to scene, initialize data
    {
        //Get Special Effects
        if (inventory.cardEffectsActiveList[0] != null) { specialEffect1 = inventory.cardEffectsActiveList[0]; }
        if (inventory.cardEffectsActiveList[1] != null) { specialEffect2 = inventory.cardEffectsActiveList[1]; }
        if (inventory.cardEffectsActiveList[2] != null) { specialEffect3 = inventory.cardEffectsActiveList[2]; }
        cardEffectsActive = new List<string> { specialEffect1, specialEffect2, specialEffect3 };


        HeadCardSlotValue = inventory.HeadCardSlotValue; //Update Slot int Value
        ArmsCardSlotValue = inventory.ArmsCardSlotValue;
        LegsCardSlotValue = inventory.LegsCardSlotValue;

        //Update Card Slot + Button Text
        if (inventory.HeadCardSlot != "") { OpenTextData(inventory.HeadCardSlot, 0); UpdateButtonText(upHeadButton, HeadCardSlot); UpdateButtonSprite(upHeadButton, HeadCardSlot); } //Update button text
        if (inventory.ArmsCardSlot != "")
        {
            OpenTextData(inventory.ArmsCardSlot, 1);
            UpdateButtonText(upArmsButton, ArmsCardSlot);
            UpdateButtonText(downArmsButton, ArmsCardSlot);

            UpdateButtonSprite(upArmsButton, ArmsCardSlot);
            UpdateButtonSprite(downArmsButton, ArmsCardSlot);
        }
        if (inventory.LegsCardSlot != "") { OpenTextData(inventory.LegsCardSlot, 2); UpdateButtonText(downLegsButton, LegsCardSlot); UpdateButtonSprite(downLegsButton, LegsCardSlot); }

        //Hide Mech cards in use
        if (fullmechDeckList.Contains(HeadCardSlot)) { index = fullmechDeckList.IndexOf(HeadCardSlot); temp = UICardObjectList[index]; temp.SetActive(false); }
        if (fullmechDeckList.Contains(ArmsCardSlot)) { index = fullmechDeckList.IndexOf(ArmsCardSlot); temp = UICardObjectList[index]; temp.SetActive(false); }
        if (fullmechDeckList.Contains(LegsCardSlot)) { index = fullmechDeckList.IndexOf(LegsCardSlot); temp = UICardObjectList[index]; temp.SetActive(false); }
    }

    public void UpdateStatUI()
    {
        //CALCULATE STATS then update stat text
        //rn all the stat changes are positive, but if there is ever a thing that lowers stats we can change it to also check && stat > 0

        float addStat;
        //HEALTH
        stat = 500;
        if (HeadCardSlot.Contains("Health")) { addStat = IntPercentage(HeadCardSlotValue); addStat = (addStat * stat); stat = Mathf.RoundToInt(addStat); }
        if (ArmsCardSlot.Contains("Health")) { addStat = IntPercentage(ArmsCardSlotValue); addStat = (addStat * stat); stat = Mathf.RoundToInt(addStat); }
        if (LegsCardSlot.Contains("Health")) { addStat = IntPercentage(LegsCardSlotValue); addStat = (addStat * stat); stat = Mathf.RoundToInt(addStat); }

        HealthStatText.text = ($"{stat}");
        if (stat - 500 != 0) { HealthStatTextIncrease.text = ($"+{stat - 500}"); }
        else { HealthStatTextIncrease.text = (""); }

        //DAMAGE
        stat = 1; float floatStat = 1;
        if (HeadCardSlot.Contains("Damage")) { addStat = IntPercentage(HeadCardSlotValue); floatStat = (addStat * floatStat); stat = Mathf.RoundToInt(addStat); }
        if (ArmsCardSlot.Contains("Damage")) { addStat = IntPercentage(ArmsCardSlotValue); floatStat = (addStat * floatStat); stat = Mathf.RoundToInt(addStat); }
        if (LegsCardSlot.Contains("Damage")) { addStat = IntPercentage(LegsCardSlotValue); floatStat = (addStat * floatStat); stat = Mathf.RoundToInt(addStat); }

        DamageStatText.text = ($"x{floatStat}");
        float diffFloat = (floatStat - 1);
        diffFloat = (float)System.Math.Round(diffFloat, 2);
        if (floatStat - 1 != 0) { DamageStatTextIncrease.text = ($"+{diffFloat}"); }
        else { DamageStatTextIncrease.text = (""); }

        //ENERGY
        stat = 5;
        if (HeadCardSlot.Contains("Energy")) { stat += 1; }
        if (ArmsCardSlot.Contains("Energy")) { stat += 1; }
        if (LegsCardSlot.Contains("Energy")) { stat += 1; }

        EnergyStatText.text = ($"{stat}");
        if (stat - 5 != 0) { EnergyStatTextIncrease.text = ($"+{stat - 5}"); }
        else { EnergyStatTextIncrease.text = (""); }
    }

    public void GoToScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    float IntPercentage(int value)
    {
        float floatvalue = ((float)value) / 100; //make percentage
        floatvalue = floatvalue + 1; //plus 1 so its instead of 5% -> 105% 
        return floatvalue;
    }
    public void Init()
    {
        if (DDOL == null) { DDOL = GameObject.Find("DDOL"); inventory = DDOL.GetComponent<Inventory>(); tutorialManager = DDOL.GetComponent<TutorialManager>();}
        if (inventory != null) { mechDeckList = inventory.mechDeckList; fullmechDeckList = inventory.fullmechDeckList; cardEffectList = inventory.cardEffectList; cardEffectValueList = inventory.cardEffectValueList; }
        if (mainCamera == null) { mainCamera = GameObject.Find("Main Camera"); cameraControl = mainCamera.GetComponent<CameraControl>(); }
        if (upHeadButton == null)
        {
            upHeadButton = GameObject.Find("Head");
            upArmsButton = GameObject.Find("Arms Upper");

            downArmsButton = GameObject.Find("Arms Lower");
            downLegsButton = GameObject.Find("Legs");
        }

        if (SortCards == null) { SortCards = GameObject.Find("SortCards"); }

        if (DamageStatText == null)
        {
            GameObject tempObject = GameObject.Find("DamageStat");
            DamageStatText = tempObject.GetComponent<TextMeshProUGUI>();
            tempObject = GameObject.Find("DamageStatIncrease");
            DamageStatTextIncrease = tempObject.GetComponent<TextMeshProUGUI>();

            tempObject = GameObject.Find("HealthStat");
            HealthStatText = tempObject.GetComponent<TextMeshProUGUI>();
            tempObject = GameObject.Find("HealthStatIncrease");
            HealthStatTextIncrease = tempObject.GetComponent<TextMeshProUGUI>();

            tempObject = GameObject.Find("EnergyStat");
            EnergyStatText = tempObject.GetComponent<TextMeshProUGUI>();
            tempObject = GameObject.Find("EnergyStatIncrease");
            EnergyStatTextIncrease = tempObject.GetComponent<TextMeshProUGUI>();
        }

        if(tutorialManager != null) { tutorial = tutorialManager.tutorial;}
        if(tutorial) {UpdateTutorial(1);}
    }

    public void RemoveSlot()
    {
        Debug.Log("Button Pressed!");

        string card = "";
        switch (SlotType)
        {
            case CardType.head:
                if (HeadCardSlot != "") //if something saved in card slot
                {
                    AnimateCardToSlot(HeadCardSlot, lastButton, currentButton);

                    index = mechDeckList.IndexOf(HeadCardSlot);
                    UICardObjectList[index].SetActive(true);

                    HeadCardSlot = card;

                    UpdateButtonText(upHeadButton, card);
                    UpdateButtonSprite(upHeadButton, "head");

                    UpdateInventoryData();
                }
                break;
            case CardType.arms:
                if (ArmsCardSlot != "") //if something saved in card slot
                {
                    AnimateCardToSlot(ArmsCardSlot, lastButton, currentButton);

                    index = mechDeckList.IndexOf(ArmsCardSlot);
                    UICardObjectList[index].SetActive(true);

                    ArmsCardSlot = card;

                    UpdateButtonText(upArmsButton, card);
                    UpdateButtonText(downArmsButton, card);

                    UpdateButtonSprite(upArmsButton, "arms");
                    UpdateButtonSprite(downArmsButton, "arms");

                    UpdateInventoryData();
                }
                break;
            case CardType.legs:
                if (LegsCardSlot != "") //if something saved in card slot
                {
                    AnimateCardToSlot(LegsCardSlot, lastButton, currentButton);

                    index = mechDeckList.IndexOf(LegsCardSlot);
                    UICardObjectList[index].SetActive(true);

                    LegsCardSlot = card;

                    UpdateButtonText(downLegsButton, card);
                    UpdateButtonSprite(downLegsButton, "legs");

                    UpdateInventoryData();
                }
                break;
            default:
                break;
        }

        Color returnColor = Color.black;
        returnColor.a = 0.6f;
        returnSlot.GetComponent<Image>().color = returnColor;
    }

    public void AnimateCardToSlot(string card, GameObject startbutton, GameObject endbutton)
    {
        if(tutorial) {UpdateTutorial(2);}
        if (!isMoving)
        {
            Debug.Log("Sending " + card + " from " + startbutton + " to " + endbutton);

            GameObject tempAnim;
            tempAnim = Instantiate(template, animationSpace.transform);

            tempAnim.GetComponent<Image>().sprite = GetSprite(card);

            CardLocation(tempAnim, startbutton.transform.position, 1f);
            animationInventory.Add(tempAnim);

            DisplayCards();
        }
        else { return; }
    }

    public void DeleteAnim()
    {
        for (int i = 0; i < animationInventory.Count; i++)
        {
            Destroy(animationInventory[i]);
        }

        animationInventory.Clear();
    }

    public void CardLocation(GameObject temp, Vector3 position, float duration)
    {
        temp.transform.position = position;
        if (currentButton == returnSlot) { StartCoroutine(MoveCard(temp, animationSpace, duration)); }
        else { StartCoroutine(MoveCard(temp, currentButton, duration)); }
    }

    public IEnumerator MoveCard(GameObject card, GameObject DeckArea, float duration)
    {
        float elapsedTIme = 0f;
        Vector3 startPosition = card.transform.position;
        Vector3 endPosition = DeckArea.transform.position;

        while (elapsedTIme < duration)
        {
            isMoving = true;
            float t = elapsedTIme / duration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            card.transform.position = Vector3.Lerp(startPosition, endPosition, smoothT);

            elapsedTIme += Time.deltaTime;
            yield return null;
        }

        isMoving = false;
        DeleteAnim();
    }

    public void UnlockAllComponentCards() 
    {
        inventory.mechDeckList = inventory.fullmechDeckList; //unlock all cards
        SceneManager.LoadScene("MechUpgrade"); //reload scene, which saves this change and reloads UI
    }

    public void UpdateTutorial(int task) 
    {
        if(task == 1) { tutorialManager.MechRoomEnterCheck();}
        if(task == 2) { tutorialManager.MechUseCardCheck();}
    }
}
