using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class MonoMgr : BaseManager<MonoMgr>
{
    private MonoController monoController;

    public MonoMgr()
    {
        GameObject obj = new GameObject("MonoController");
        monoController = obj.AddComponent<MonoController>();
    }

    public void AddUpdateListener(UnityEngine.Events.UnityAction action)
    {
        monoController.AddUpdateListener(action);
    }

    public void RemoveUpdateListener(UnityEngine.Events.UnityAction action)
    {
        monoController.RemoveUpdateListener(action);
    }

    public Coroutine StartCoroutine(IEnumerator routine)
    {
        return monoController.StartCoroutine(routine);
    }

    public Coroutine StartCoroutine(string methodName, [DefaultValue("null")] object value)
    {
        return monoController.StartCoroutine(methodName, value);
    }
}
