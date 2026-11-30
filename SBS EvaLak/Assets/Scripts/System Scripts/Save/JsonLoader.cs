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

    void Awake()
    {
        LoadDataOnStart();
    }
    public void LoadDataOnStart()
    {
        filePath = Path.Combine(Application.persistentDataPath, "InventoryData1.json");
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            InventoryData data = JsonUtility.FromJson<InventoryData>(json);
            Debug.Log("Loaded Save Slot.");

            saveslot = 1;
            SendDataToSaveSlots(data);
        }
        else { Debug.LogWarning("Save File not found at: " + filePath); }

        filePath = Path.Combine(Application.persistentDataPath, "InventoryData2.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            InventoryData data = JsonUtility.FromJson<InventoryData>(json);
            Debug.Log("Loaded Save Slot.");

            saveslot = 2;
            SendDataToSaveSlots(data);
        }
        else { Debug.LogWarning("Save File not found at: " + filePath); }

        saveslot = 0;
    }
    public void LoadData()
    {
        if (saveslot == 1) { filePath = Path.Combine(Application.persistentDataPath, "InventoryData1.json"); }
        if (saveslot == 2) { filePath = Path.Combine(Application.persistentDataPath, "InventoryData2.json"); }

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            InventoryData data = JsonUtility.FromJson<InventoryData>(json);
            Debug.Log("Loaded Save Slot.");

            SendDataToInventory(data);
        }
        else { Debug.LogWarning("Save File not found at: " + filePath); }
    }

    public void SendDataToSaveSlots(InventoryData data)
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
        data = blankdata;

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
}