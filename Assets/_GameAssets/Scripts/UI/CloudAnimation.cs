using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

public class CloudAnimation : MonoBehaviour
{

    public static CloudAnimation Instance;
    
    public List<CloudAnimationData> animations;
    public float animationDelay = 0.2f;

    void OnEnable()
    {
        for (int i = 0; i < animations.Count; i++)
        {
            animations[i].StartPosition = animations[i].CloudObject.transform.localPosition;
        }
    }
   
    private void Awake()
    {
        Instance = this;

    }
    void Start()
    {
        
    }
   public async void StartAnimation(Action onComplete)
    {
        ResetAnimation();
        for (int i = 0; i < animations.Count; i++)
        {
            LeanTween.moveLocalX(animations[i].CloudObject, animations[i].EndPosition.x, animations[i].Duration).setDelay(i * animationDelay);
        }
        
        onComplete?.Invoke();
       

    }
   void ResetAnimation()
    {
        LeanTween.cancelAll();
        for (int i = 0; i < animations.Count; i++)
        {
            animations[i].CloudObject.transform.localPosition = animations[i].StartPosition;
        }
    }
}
[System.Serializable]
public class CloudAnimationData
{
    public GameObject CloudObject;
    
    public float Duration=>Random.Range(0.8f,1.2f);
    public Vector3 StartPosition;
    public Vector3 EndPosition;
}