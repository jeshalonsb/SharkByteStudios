using System.Collections;
using System.IO;
using NUnit.Framework;
using TMPro;
using Unity.VisualScripting;
using UnityEditor.Overlays;
using UnityEditor.U2D.Tooling.Analyzer;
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
        SaveData saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
        UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);
    }

    public void NewGameMenu()
    {
        SaveData saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
        UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);

        sideMenu.SetActive(true);
        deleteSaveMenu.SetActive(true);
    }

    public void DeleteSave(int slot)
    {
        JsonLoader jsonLoader = GameObject.Find("DDOL").GetComponent<JsonLoader>();
        SaveData saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        Inventory inventory = GameObject.Find("DDOL").GetComponent<Inventory>();

        if (slot == 1)
        {
            string filePath = Path.Combine(Application.persistentDataPath, "InventoryData1.json");

            if (File.Exists(filePath))
            {
                jsonLoader.DeleteData(saveData._InventoryData1, saveData._InventoryData);
                File.Delete(filePath);
            }
            else { Debug.Log("No file found to delete"); }
            UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
            UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        }
        if (slot == 2)
        {
            string filePath = Path.Combine(Application.persistentDataPath, "InventoryData2.json");

            if (File.Exists(filePath))
            {
                jsonLoader.DeleteData(saveData._InventoryData2, saveData._InventoryData);
                File.Delete(filePath);
            }
            else { Debug.Log("No file found to delete"); }
            UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
            UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);
        }
    }

    public void UpdateSaveSlotUI(GameObject saveslot, InventoryData data)
    {
        Inventory inventory = GameObject.Find("DDOL").GetComponent<Inventory>();

        GameObject temp = saveslot.transform.GetChild(0).gameObject;
        TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
        string text;
        if (data.endless) { text = "Endless"; }
        else if (data.unlockedActionCards.Count <= 16 && data.scrap == 0) { text = "No Save Data"; }
        else { text = "Standard"; }
        tmp.text = text;
        //Debug.Log(text);

        temp = saveslot.transform.GetChild(1).gameObject;
        tmp = temp.GetComponent<TextMeshProUGUI>();
        if (data.endless) { text = $"Streak: {data.battleNum}"; }
        else if (data.unlockedActionCards.Count <= 16 && data.scrap == 0) { text = "No Save Data"; }
        else { text = $"{data.unlockedActionCards.Count}/{inventory.fullDeckList}"; }
        tmp.text = text;

    }

    public void OpenPlayMenu()
    {
        SaveData saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        UpdateSaveSlotUI(SaveSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(LoadSlot1, saveData._InventoryData1);
        UpdateSaveSlotUI(SaveSlot2, saveData._InventoryData2);
        UpdateSaveSlotUI(LoadSlot2, saveData._InventoryData2);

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
        SaveData saveData = GameObject.Find("DDOL").GetComponent<SaveData>();
        Inventory inventory = GameObject.Find("DDOL").GetComponent<Inventory>();
        InventoryData data;
        GameObject save; GameObject load;



        if (saveslot == 1)
        {
            GameObject temp = SaveSlot1.transform.GetChild(0).gameObject;
            TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
            tmp.text = GameMode;

            GameObject temp2 = LoadSlot1.transform.GetChild(0).gameObject;
            TextMeshProUGUI tmp2 = temp.GetComponent<TextMeshProUGUI>();
            tmp2.text = GameMode;


            data = saveData._InventoryData1;
            save = SaveSlot1; load = LoadSlot1;
        }
        if (saveslot == 2)
        {
            GameObject temp = SaveSlot2.transform.GetChild(0).gameObject;
            TextMeshProUGUI tmp = temp.GetComponent<TextMeshProUGUI>();
            tmp.text = GameMode;

            GameObject temp2 = LoadSlot2.transform.GetChild(0).gameObject;
            TextMeshProUGUI tmp2 = temp.GetComponent<TextMeshProUGUI>();
            tmp2.text = GameMode;

            data = saveData._InventoryData2;
            save = SaveSlot2; load = LoadSlot2;
        }
        else { data = saveData._InventoryData; save = SaveSlot1; load = LoadSlot1; }

        Debug.Log("Gamemode: " + GameMode);

        if (GameMode == "Endless") { data.endless = true; inventory.endless = true; }
        if (GameMode == "Standard") { data.endless = false; inventory.endless = false; }

        saveData.SaveIntoJson();

        //UpdateSaveSlotUI(save, data); UpdateSaveSlotUI(load, data);
        PlayGame(saveslot);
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
            GameObject tmp = GameObject.Find("DDOL");
            JsonLoader jsonLoader = tmp.GetComponent<JsonLoader>();
            Inventory inventory = tmp.GetComponent<Inventory>();

            jsonLoader.saveslot = slot; //load save data
            jsonLoader.LoadData();

            string text = "No Save Data"; //check if save data in slot
            if (slot == 1) { text = SaveSlot1.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text; }
            if (slot == 2) { text = SaveSlot2.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text; }

            inventory.saveSlot = saveslot;

            if (text == "No Save Data") //if there is no save data, initialize it by deleting it
            {
                //DeleteSave(slot);
                saveslot = slot;
                OpenGameModeMenu();
            }

            else { sideMenu.SetActive(false); StartCoroutine(ZoomAndSwitchScene()); }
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

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quitting Game...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
