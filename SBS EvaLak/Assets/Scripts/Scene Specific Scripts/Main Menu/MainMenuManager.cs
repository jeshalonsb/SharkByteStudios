using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    public AudioSource audio;
    public AudioMixerGroup musicMixerGroup;
    public Camera playerCamera;

    public GameObject loadingPanel;

    public Transform target;
    public float zoomSpeed;

    public bool isStarting;

    public GameObject sideMenu;
    public GameObject deleteSaveMenu;
    public GameObject loadSaveMenu;
    public GameObject gameModeMenu;

    public GameObject SaveSlot1;
    public GameObject SaveSlot2;

    public GameObject LoadSlot1;
    public GameObject LoadSlot2;

    public int saveslot;

    public JsonLoader jsonLoader;
    public Inventory inventory;
    public SaveData saveData;


    public void Awake()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }

        loadingPanel.SetActive(false);

        audio = GetComponent<AudioSource>();

        if (audio != null && musicMixerGroup != null)
        {
            audio.outputAudioMixerGroup = musicMixerGroup;
        }

        jsonLoader = jsonLoader = GameObject.Find("DDOL").GetComponent<JsonLoader>();
        inventory = GameObject.Find("DDOL").GetComponent<Inventory>();
        saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        LoadGame();

    }

    public void NewGameMenu()
    {
        //UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
        //UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        //UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
        //UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);

        sideMenu.SetActive(true);
        deleteSaveMenu.SetActive(true);
    }

    public void DeleteSave(int slot)
    {
        if (slot == 1)
        {
            string filePath = Path.Combine(Application.persistentDataPath + "/InventoryData1.json");
            saveslot = slot; jsonLoader.saveslot = slot;
            if (File.Exists(filePath))
            {
                jsonLoader.DeleteData(saveData._InventoryData1, saveData._InventoryData1);
                File.Delete(filePath);
                Debug.Log("Deleted save slot " + slot + ", from " + filePath);
            }
            else { Debug.Log("No file found to delete"); }

            UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
            UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        }
        if (slot == 2)
        {
            string filePath = Path.Combine(Application.persistentDataPath + "/InventoryData2.json");
            saveslot = slot; jsonLoader.saveslot = slot;
            if (File.Exists(filePath))
            {
                jsonLoader.DeleteData(saveData._InventoryData2, saveData._InventoryData2);
                File.Delete(filePath);
                Debug.Log("Deleted save slot " + slot + ", from " + filePath);
            }
            else { Debug.Log("No file found to delete"); }

            UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
            UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);
        }
    }

    public void UpdateSaveSlotUI(GameObject saveslot, InventoryData data)
    {
        GameObject temp = saveslot.transform.GetChild(0).gameObject;
        TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
        string text;
        string filePath = "";
        GameObject star = saveslot.transform.GetChild(2).gameObject;;
        if (saveslot == SaveSlot1 || saveslot == LoadSlot1) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData1.json"); }
        if (saveslot == SaveSlot2 || saveslot == LoadSlot2) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData2.json"); }
        

        if (!File.Exists(filePath)) { text = "No Save Data"; } //chose text for save data
        else if (data.endless) { text = "Endless"; }
        else if (!data.endless) { text = "Standard"; }
        else { text = "Error"; }
        tmp.text = text; //update text for save data

        int unlocked = 0; int battleRecord = 0;
        if(File.Exists(filePath)) { unlocked = data.unlockedActionCards.Count; battleRecord = data.battleNumRecord; } //chose text for progress measure of save data
        temp = saveslot.transform.GetChild(1).gameObject;
        tmp = temp.GetComponent<TextMeshProUGUI>();
        
        if (!File.Exists(filePath)) { text = "No Save Data"; }
        else if (data.endless) { text = $"Streak: {battleRecord}"; }
        else if (!data.endless) { text = $"{unlocked}/{inventory.fullDeckList.Count} CARDS UNLOCKED"; }
        else { text = "Error"; }
        tmp.text = text; //upate text for save data progress

        if(unlocked == inventory.fullDeckList.Count && !data.endless) { star.SetActive(true); }
        else if(data.battleNum >= 10 && data.endless) { star.SetActive(true); }
        else { star.SetActive(false); }

    }

    public void OpenPlayMenu()
    {
        LoadGame();

        sideMenu.SetActive(true);
        loadSaveMenu.SetActive(true);
    }

    public void OpenGameModeMenu()
    {
        gameModeMenu.SetActive(true);
        loadSaveMenu.SetActive(false);
        deleteSaveMenu.SetActive(false);
    }

    public void SelectGameMode(string GameMode)
    {
        InventoryData data;
        GameObject save; GameObject load;

        if (saveslot == 1) { data = jsonLoader.LoadData(1); save = SaveSlot1; load = LoadSlot1; saveData.UpdateData(data); }
        if (saveslot == 2) { data = jsonLoader.LoadData(2); save = SaveSlot2; load = LoadSlot2; saveData.UpdateData(data); }
        else { data = saveData._InventoryData; save = SaveSlot1; load = LoadSlot1; }

        int slot;
        if (save == SaveSlot1) { slot = 1; inventory.saveSlot = 1;}
        else if (save == SaveSlot2) { slot = 2; inventory.saveSlot = 2; }
        else { slot = 0; }
        
        if (GameMode == "Endless") { data.endless = true; inventory.endless = true; }
        if (GameMode == "Standard") { data.endless = false; inventory.endless = false; }
        saveData.SaveIntoJson(slot);
        UpdateSaveSlotUI(save, data); UpdateSaveSlotUI(load, data);


        gameModeMenu.SetActive(false);
        loadSaveMenu.SetActive(true);
        deleteSaveMenu.SetActive(false);

        //PlayGame(saveslot);
        sideMenu.SetActive(false);
        StartCoroutine(ZoomAndSwitchScene());
    }

    public void Back()
    {
        deleteSaveMenu.SetActive(false);
        gameModeMenu.SetActive(false);
        loadSaveMenu.SetActive(false);
        sideMenu.SetActive(false);
    }

    public void PlayGame(int slot)
    {
        if (!isStarting && target != null && playerCamera != null)
        {
            InventoryData data;
            GameObject save; GameObject load;

            if (saveslot == 1) { data = saveData._InventoryData1; save = SaveSlot1; load = LoadSlot1; }
            if (saveslot == 2) { data = saveData._InventoryData2; save = SaveSlot2; load = LoadSlot2; }
            else { data = saveData._InventoryData; save = SaveSlot1; load = LoadSlot1; }

            string filePath = "";
            if (slot == 1) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData1.json"); saveData.UpdateData(jsonLoader.LoadData(1)); inventory.saveSlot = 1; }
            if (slot == 2) { filePath = Path.Combine(Application.persistentDataPath + "/InventoryData2.json"); saveData.UpdateData(jsonLoader.LoadData(2)); inventory.saveSlot = 2; }
            saveslot = slot; Debug.Log(slot);

            if (!File.Exists(filePath))
            {
                OpenGameModeMenu();
            }
            else if (File.Exists(filePath)) { sideMenu.SetActive(false); StartCoroutine(ZoomAndSwitchScene()); }
            else { StartCoroutine(ZoomAndSwitchScene()); }


        }
    }

    public IEnumerator ZoomAndSwitchScene()
    {
        isStarting = true;
        
        Transform camTransform = playerCamera.transform;

        Vector3 startPosition = camTransform.position;
        Quaternion startRotation = camTransform.rotation;

        Vector3 targetPosition = target.position - (target.forward * 2f);
        Quaternion targetRotation = Quaternion.LookRotation(target.position - targetPosition);

        float elapsedTime = 0f;

        while (elapsedTime < zoomSpeed)
        {
            float t = elapsedTime / zoomSpeed;

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            camTransform.position = Vector3.Lerp(startPosition, targetPosition, t);
            camTransform.rotation = Quaternion.Slerp(startRotation, targetRotation, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        loadingPanel.SetActive(true);

        camTransform.position = targetPosition;
        camTransform.rotation = targetRotation;


        SceneManager.LoadScene("HangarLevel");
    }

    public void LoadGame() 
    {
        saveData.InitializeData(jsonLoader.LoadData(1), 1);

        saveData.InitializeData(jsonLoader.LoadData(2), 2);

        UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
        UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
