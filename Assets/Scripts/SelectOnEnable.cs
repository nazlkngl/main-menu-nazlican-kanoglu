using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectOnEnable : MonoBehaviour
{
    public GameObject first;

    void OnEnable() => StartCoroutine(Select());

    IEnumerator Select()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(first);
    }
}
