using UnityEngine;

public class CloseYourself : MonoBehaviour
{
    [SerializeField] private GameObject yourself;

    private void Awake()
    {
        if (yourself == null) { yourself = gameObject; }
    }

    public void Close()
    {
        yourself.SetActive(false);
    }

    public void CloseParent()
    {
        yourself.transform.parent.gameObject.SetActive(false);
    }
}
