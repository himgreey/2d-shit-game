using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BasePanel : MonoBehaviour
{
    private Dictionary<string, List<UIBehaviour>> controlDic = new Dictionary<string, List<UIBehaviour>>();

    protected virtual void OnClick(string controlName) { }

    private void FindChildControl<T>() where T : UIBehaviour
    {
        T[] controls = this.GetComponentsInChildren<T>();
        for (int i = 0; i < controls.Length; i++)
        {
            string objName = controls[i].gameObject.name;
            if (controlDic.ContainsKey(objName))
            {
                controlDic[objName].Add(controls[i]);
            }
            else
            {
                controlDic.Add(objName, new List<UIBehaviour>() { controls[i] });
                if (controls[i] is Button)
                {
                    (controls[i] as Button).onClick.AddListener(() => { OnClick(objName); });
                }
                else if (controls[i] is Toggle)
                {
                    (controls[i] as Toggle).onValueChanged.AddListener((isOn) => { OnClick(objName); });
                }
                else if (controls[i] is Slider)
                {
                    (controls[i] as Slider).onValueChanged.AddListener((value) => { OnClick(objName); });
                }
                else if (controls[i] is InputField)
                {
                    (controls[i] as InputField).onEndEdit.AddListener((text) => { OnClick(objName); });
                }
                else if (controls[i] is Scrollbar)
                {
                    (controls[i] as Scrollbar).onValueChanged.AddListener((value) => { OnClick(objName); });
                }
                else if (controls[i] is ScrollRect)
                {
                    (controls[i] as ScrollRect).onValueChanged.AddListener((position) => { OnClick(objName); });
                }
            }
        }
    }

    //写成虚方法，方便子类重写，添加其他类型的UI组件，事件等
    protected virtual void Awake()
    {
        FindChildControl<Button>();
        FindChildControl<Toggle>();
        FindChildControl<Slider>();
        FindChildControl<InputField>();
        FindChildControl<Scrollbar>();
        FindChildControl<Image>();
        FindChildControl<Text>();
        FindChildControl<ScrollRect>();
    }

    public T GetControl<T>(string controlName) where T : UIBehaviour
    {
        if (controlDic.ContainsKey(controlName))
        {
            for (int i = 0; i < controlDic[controlName].Count; i++)
            {
                if (controlDic[controlName][i] is T)
                {
                    return controlDic[controlName][i] as T;
                }
            }
            Debug.LogError("没有找到名为" + controlName + "的UI组件，或者类型不匹配");
        }
        return null;
    }

    public virtual void ShowMe() 
    {
        if (gameObject != null)
        {
            gameObject.SetActive(true);
        }
    }

    public virtual void HideMe() 
    {
        if (gameObject != null)
        {
            gameObject.SetActive(false);
        }
    }

    protected virtual void OnValueChanged(string controlName,bool isOn) { }
}
