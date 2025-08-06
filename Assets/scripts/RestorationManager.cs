using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestorationManager : MonoBehaviour
{
    public GameObject fracturedObject; // O objeto que tem o Prefracture
    public string fragmentRootNameSuffix = "Fragments"; // o mesmo nome usado no Prefracture.cs

    void Start()
    {
        string rootName = fracturedObject.name + fragmentRootNameSuffix;
        Transform fragmentRoot = fracturedObject.transform.parent.Find(rootName);

        if (fragmentRoot != null)
        {
            var restorer = fragmentRoot.gameObject.AddComponent<Restorer>();
            restorer.originalObject = fracturedObject;
            restorer.fragmentRoot = fragmentRoot.gameObject;
        }
    }
}
