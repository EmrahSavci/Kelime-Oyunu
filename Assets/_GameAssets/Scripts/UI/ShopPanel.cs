using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Bson;
using System.Threading.Tasks;
using UnityEngine;

public class ShopPanel : MonoBehaviour,IPanelAnimation
{

    [SerializeField] private Transform[] shopItemsPanel;
    public async void Animation()
    {
       for (int i = 0; i < shopItemsPanel.Length; i++)
        {
            shopItemsPanel[i].GetComponent<Animator>().enabled = false;
            shopItemsPanel[i].localScale = Vector3.zero;
            
        }
       await UniTask.Delay(200);
        for (int i = 0;i < shopItemsPanel.Length;i++)
        {
            shopItemsPanel[i].GetComponent<Animator>().enabled = true;
            shopItemsPanel[i].GetComponent<Animator>().Play("Enter");
            await UniTask.Delay(200);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
