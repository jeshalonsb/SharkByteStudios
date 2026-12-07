using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

public class JsonLoader : MonoBehaviour
{
    public string filePath;
    public int saveslot;
    public Inventory inventory;
    public TutorialManager tutorialManager;

    public InventoryData data;

    public InventoryData LoadData(int slot)
    {
        if (slot == 1) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData1.json"); }
        if (slot == 2) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData2.json"); }

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            data = JsonUtility.FromJson<InventoryData>(json);
            Debug.Log("Loaded Save Slot " + slot + ", from " + filePath);
            Debug.Log("Endless Mode is set to " + data.endless + ", in slot " + slot);
            SendDataToInventory(data, slot);
            return data;
        }
        else { data = new InventoryData(); Debug.LogWarning("Save File not found at: " + filePath); return data; }
    }

    public void SendDataToInventory(InventoryData data, int slot)
    {
        SaveData saveData = GetComponent<SaveData>();
        InventoryData savedata = null;

        //save data
        if (slot == 1)
        {
            savedata = saveData._InventoryData1;
        }
        if (slot == 2)
        {
            savedata = saveData._InventoryData2;
        }
        else { savedata = saveData._InventoryData;}

        Debug.Log("SendDataToInventory() + slot: " + slot);
        Debug.Log("Endless Mode is set to " + data.endless + ", in slot " + slot);

        if(savedata != null) 
        {
            savedata.actionCards = data.actionCards;
            savedata.unlockedActionCards = data.unlockedActionCards;

            savedata.componentCards = data.componentCards;
            savedata.unlockedComponentCards = data.unlockedComponentCards;

            savedata.scrap = data.scrap;

            savedata.headCardSlot = data.headCardSlot;
            savedata.armsCardSlot = data.armsCardSlot;
            savedata.legsCardSlot = data.legsCardSlot;

            savedata.headCardSlotValue = data.headCardSlotValue;
            savedata.armsCardSlotValue = data.armsCardSlotValue;
            savedata.legsCardSlotValue = data.legsCardSlotValue;

            savedata.endless = data.endless;
            savedata.battleNum = data.battleNum;
            savedata.battleNumRecord = data.battleNumRecord;
            savedata.saveslot = slot;

            savedata.tutorial = data.tutorial;
            savedata.promptTutorial = data.promptTutorial;
            savedata.doneTasks = data.doneTasks;
        }

        //send to inventory
        UpdateData(data, slot);
    }

    public void UpdateData(InventoryData data, int slot)
    {
        if (inventory == null) { inventory = GameObject.Find("DDOL").GetComponent<Inventory>(); }

        inventory.deckList = data.actionCards;
        inventory.unlockedDeckList = data.unlockedActionCards;

        inventory.mechDeckList = data.componentCards;
        inventory.mechDeckList = data.unlockedComponentCards;

        inventory.totalScrap = data.scrap;

        inventory.HeadCardSlot = data.headCardSlot;
        inventory.ArmsCardSlot = data.armsCardSlot;
        inventory.LegsCardSlot = data.legsCardSlot;

        inventory.HeadCardSlotValue = data.headCardSlotValue;
        inventory.ArmsCardSlotValue = data.armsCardSlotValue;
        inventory.LegsCardSlotValue = data.legsCardSlotValue;

        inventory.endless = data.endless;
        inventory.battleNum = data.battleNum;
        inventory.battleNumRecord = data.battleNumRecord;
        inventory.saveSlot = slot;

        if(tutorialManager == null) { tutorialManager = GameObject.Find("DDOL").GetComponent<TutorialManager>(); }
        tutorialManager.tutorial = data.tutorial;
        tutorialManager.promptTutorial = data.promptTutorial;
        tutorialManager.doneTasks = data.doneTasks;
    }

    public void DeleteData(InventoryData data, InventoryData blankdata)
    {
        if (inventory == null) { inventory = GameObject.Find("DDOL").GetComponent<Inventory>(); }

        data = ResetData(data);

        //inventory reset
        inventory.deckList = new List<string>();
        inventory.unlockedDeckList = data.unlockedActionCards;

        inventory.mechDeckList = new List<string>();
        inventory.mechDeckList = new List<string>();

        inventory.totalScrap = 0;

        inventory.HeadCardSlot = "";
        inventory.ArmsCardSlot = "";
        inventory.LegsCardSlot = "";

        inventory.HeadCardSlotValue = 0;
        inventory.ArmsCardSlotValue = 0;
        inventory.LegsCardSlotValue = 0;

        inventory.endless = false;
        inventory.battleNum = 0;
        inventory.battleNumRecord = 0;
        inventory.saveSlot = 0;

        if(tutorialManager == null) { tutorialManager = GameObject.Find("DDOL").GetComponent<TutorialManager>(); }
        tutorialManager.tutorial = true;
        tutorialManager.promptTutorial = true;
        tutorialManager.doneTasks = new List<bool>(new bool[8]);
    }

    public InventoryData ResetData(InventoryData data)
    {
        //save slot reset
        data.actionCards = new List<string>();
        data.unlockedActionCards = new List<string>() { "CDamageCard-1-A", "CDamageCard-1-B", "CDamageCard-1-C", "CRepairCard-1-A", "CRepairCard-1-B", "CRepairCard-1-C", "CBuffMultCard-1-A", "CBuffMultCard-1-B", "CBuffMultCard-1-C", "CComboCard-1-A", "CComboCard-1-B", "CComboCard-1-C", "CComboCard-1-D", "CComboCard-1-E", "CComboCard-1-F", "CComboCard-1-G"};

        data.componentCards = new List<string>();
        data.unlockedComponentCards = new List<string>();

        data.scrap = 0;

        data.headCardSlot = "";
        data.armsCardSlot = "";
        data.legsCardSlot = "";

        data.headCardSlotValue = 0;
        data.armsCardSlotValue = 0;
        data.legsCardSlotValue = 0;

        data.endless = false;
        data.battleNum = 0;
        data.battleNumRecord = 0;
        data.saveslot = 0;

        data.tutorial = true;
        data.promptTutorial = true;
        data.doneTasks = new List<bool>(new bool[8]);

        return data;
    }
}