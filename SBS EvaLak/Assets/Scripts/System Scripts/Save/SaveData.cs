using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class SaveData : MonoBehaviour
{
    public InventoryData _InventoryData1 = new InventoryData(); //save slot 1
    public InventoryData _InventoryData2 = new InventoryData(); //save slot 2

    public InventoryData _InventoryData = new InventoryData(); //default data when new game

    [SerializeField] private Inventory inventory;
    [SerializeField] private TutorialManager tutorialManager;

    [SerializeField] private List<string> SaveSceneList = new List<string>() { "HangarLevel", "DeckBuildScene", "ShopScene", "MechUpgrade", "BattleSceneTest", "WinScene", "LoseScene" };
    [SerializeField] private string sceneName;
    int slot;

    public void OnLevelWasLoaded() //at start of new scene loading
    {
        sceneName = SceneManager.GetActiveScene().name;
        slot = inventory.saveSlot;
        if (SaveSceneList.Contains(sceneName)) { SaveIntoJson(slot); }
    }

    public void SaveIntoJson(int slot)
    {
        Debug.Log("Save data is currently saving to save slot " + slot);
        if (inventory == null) { inventory = GameObject.Find("DDOL").GetComponent<Inventory>(); }
        if(tutorialManager == null) { tutorialManager = GameObject.Find("DDOL").GetComponent<TutorialManager>(); }
        if (slot == 1)
        { 
            UpdateData(_InventoryData1);
            string saveslot = JsonUtility.ToJson(_InventoryData1);
            System.IO.File.WriteAllText(Application.persistentDataPath + "/InventoryData1.json", saveslot);
            Debug.Log("Saved data to Save Slot 1.");
        }
        if (slot == 2)
        {
            UpdateData(_InventoryData2);
            string saveslot = JsonUtility.ToJson(_InventoryData2);
            System.IO.File.WriteAllText(Application.persistentDataPath + "/InventoryData2.json", saveslot);
            Debug.Log("Saved data to Save Slot 2.");
        }
    }
    
    public void UpdateData(InventoryData _InventoryData)
    {
        if (inventory == null) { inventory = GameObject.Find("DDOL").GetComponent<Inventory>(); }

        _InventoryData.actionCards = inventory.deckList;
        _InventoryData.unlockedActionCards = inventory.unlockedDeckList;

        _InventoryData.componentCards = inventory.mechDeckList;
        _InventoryData.unlockedComponentCards = inventory.mechDeckList;

        _InventoryData.scrap = inventory.totalScrap;

        _InventoryData.headCardSlot = inventory.HeadCardSlot;
        _InventoryData.armsCardSlot = inventory.ArmsCardSlot;
        _InventoryData.legsCardSlot = inventory.LegsCardSlot;

        _InventoryData.headCardSlotValue = inventory.HeadCardSlotValue;
        _InventoryData.armsCardSlotValue = inventory.ArmsCardSlotValue;
        _InventoryData.legsCardSlotValue = inventory.LegsCardSlotValue;

        _InventoryData.endless = inventory.endless;
        _InventoryData.battleNum = inventory.battleNum;
        _InventoryData.battleNumRecord = inventory.battleNumRecord;
        _InventoryData.saveslot = inventory.saveSlot;

        if(tutorialManager == null) { tutorialManager = GameObject.Find("DDOL").GetComponent<TutorialManager>(); }
        _InventoryData.tutorial = tutorialManager.tutorial;
        _InventoryData.promptTutorial = tutorialManager.promptTutorial;
        _InventoryData.doneTasks = tutorialManager.doneTasks;

    }

    public void InitializeData(InventoryData jsonData, int slot) 
    {
        if(slot == 1) 
        {
            //_InventoryData1 = new InventoryData(jsonData);
            _InventoryData1 = jsonData;
            _InventoryData1.saveslot = 1;
        }
        if(slot == 2)
        {
            //_InventoryData2 = new InventoryData(jsonData);
            _InventoryData2 = jsonData;
            _InventoryData2.saveslot = 2;
        }
    }
}


[System.Serializable]
public class InventoryData
{
    [Header("Owned Cards")]
    public string DeckList = "fulldeckList";
    public List<string> actionCards;
    public List<string> unlockedActionCards;

    public string MechList = "mechDeckList";
    public List<string> componentCards;
    public List<string> unlockedComponentCards;

    [Header("Scrap")]
    public int scrap;

    [Header("Active Effects")]
    public string headCardSlot;
    public string armsCardSlot;
    public string legsCardSlot;

    public int headCardSlotValue;
    public int armsCardSlotValue;
    public int legsCardSlotValue;

    [Header("Game Mode Data")]
    public bool endless; //save your gamemode
    public int battleNum; //save how many battles youve done in row (current) standard/endless
    public int battleNumRecord; //stores longest amount of battles done in row (endless)
    public int saveslot;

    [Header("Tutorial")]
    public bool tutorial;
    public bool promptTutorial;

    public List<bool> doneTasks;
}