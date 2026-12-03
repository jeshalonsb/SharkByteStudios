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

    public void LoadData(int slot)
    {
        if (slot == 1) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData1.json"); }
        if (slot == 2) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData2.json"); }

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            InventoryData data = JsonUtility.FromJson<InventoryData>(json);
            Debug.Log("Loaded Save Slot.");

            SendDataToInventory(data);
        }
        else { Debug.LogWarning("Save File not found at: " + filePath); }
    }

    public void SendDataToInventory(InventoryData data)
    {
        //save data
        if (saveslot == 1)
        {
            SaveData saveData = GetComponent<SaveData>();
            saveData._InventoryData1 = data;
        }
        if (saveslot == 2)
        {
            SaveData saveData = GetComponent<SaveData>();
            saveData._InventoryData2 = data;
        }

        //send to inventory
        UpdateData(data);
    }

    public void UpdateData(InventoryData data)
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
        inventory.saveSlot = data.saveslot;
    }

    public void DeleteData(InventoryData data, InventoryData blankdata)
    {
        if (inventory == null) { inventory = GameObject.Find("DDOL").GetComponent<Inventory>(); }

        //save slot reset
        data.actionCards = new List<string>();
        data.unlockedActionCards = blankdata.unlockedActionCards;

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

        //inventory reset
        inventory.deckList = new List<string>();
        inventory.unlockedDeckList = blankdata.unlockedActionCards;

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
        inventory.saveSlot = data.saveslot;
    }
}