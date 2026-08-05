using UnityEngine;
using UnityEngine.UI;

public class PanelUIController : MonoBehaviour
{
    public GameObject closeButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closeButton.GetComponent<Button>().onClick.AddListener(() =>
        {
            Destroy(closeButton.transform.parent.gameObject);
        });
    }
}