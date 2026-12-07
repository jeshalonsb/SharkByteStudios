using UnityEngine;

public class PromptBridge : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if(tutorialManager == null) 
        {
            tutorialManager = GameObject.Find("DDOL").GetComponent<TutorialManager>();
        }
    }

    public void YesTutorial()
    {
        tutorialManager.TriggerTutorial();
    }

    public void NoTutorial()
    {
        tutorialManager.CloseTutorial();
    }
}
