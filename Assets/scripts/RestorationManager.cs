using UnityEngine;

public class RestorationManager : MonoBehaviour
{
    public GameObject fracturedObject;
    public string fragmentRootNameSuffix = "Fragments";

    private bool restorerAdded = false;

    void Update()
    {
        if (!restorerAdded && fracturedObject != null)
        {
            string rootName = fracturedObject.name + fragmentRootNameSuffix;
            Transform fragmentRoot = fracturedObject.transform.parent.Find(rootName);

            if (fragmentRoot != null)
            {
                var restorer = fragmentRoot.gameObject.AddComponent<Restorer>();
                restorer.originalObject = fracturedObject;
                restorer.fragmentRoot = fragmentRoot.gameObject;

                restorerAdded = true; // garante que só adiciona uma vez
            }
        }
    }

    public void ResetRestorerFlag()
    {
        restorerAdded = false;
    }
}