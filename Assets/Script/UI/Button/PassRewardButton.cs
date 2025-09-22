using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PassRewardButton : ButtonAnimation
{
    public delegate void func();
    public func callback;


    [SerializeField]
    private GameObject coverObject,lockObject,checkObject;

    [SerializeField]
    private bool paid = false;
    public bool Paid{
        get{
            return paid;
        }
        set{
            paid = value;
        }
    }

    public bool locked{
        get{
            if(this.coverObject.activeSelf)
                return true;
            return false;
        }
    }

    private void Start()
    {
        base.Start();
    }
 
    void OnGUI(){
        base.OnGUI();


    }

    public void SetCheck(bool check){
        if(this.coverObject.activeSelf != check)
            this.coverObject.SetActive(check);
        if(this.checkObject.activeSelf != check)
            this.checkObject.SetActive(check);
        if(this.lockObject.activeSelf)
            this.lockObject.SetActive(false);
    }

    public void SetLock(bool isLock){
        if(this.coverObject.activeSelf != isLock)
            this.coverObject.SetActive(isLock);
        if(this.lockObject.activeSelf != isLock)
            this.lockObject.SetActive(isLock);
        if(this.checkObject.activeSelf)
            this.checkObject.SetActive(false);
    }

    public override void Execute()
    {
        if(callback != null)
            callback();
    }
}
