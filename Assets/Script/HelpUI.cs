using UnityEngine;
using UnityEngine.UIElements;

public class HelpUI : MonoBehaviour
{
    void Start()
    {
        gameObject.SetActive(false); 
    }

    private void OnEnable() {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Button button_return = root.Q<Button>("Return");
        button_return.clicked += on_return;
    }

    public void on_return() {
        gameObject.SetActive(false);   
    }
}
