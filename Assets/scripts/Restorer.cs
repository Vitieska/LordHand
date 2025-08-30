using System.Collections;
using UnityEngine;
using static Prefracture;

public class Restorer : MonoBehaviour
{
    public GameObject originalObject;
    public GameObject fragmentRoot;
    public float restoreSpeed = 5f;
    public bool animateFragmentsBack = true;

    public void Restore()
    {
        if (animateFragmentsBack)
        {
            StartCoroutine(AnimateFragmentsBack());
        }
        else
        {
            FinalizeRestore();
        }
    }

    private IEnumerator AnimateFragmentsBack()
    {
        Transform[] fragments = fragmentRoot.GetComponentsInChildren<Transform>();

        foreach (Transform fragment in fragments)
        {
            if (fragment == fragmentRoot) continue;

            Rigidbody rb = fragment.GetComponent<Rigidbody>();
            if (rb != null) rb.isKinematic = true;

            StartCoroutine(MoveToCenter(fragment, originalObject.transform.position));
        }

        yield return new WaitForSeconds(1.5f);
        FinalizeRestore();
    }

    private IEnumerator MoveToCenter(Transform frag, Vector3 target)
    {
        float elapsed = 0f;
        Vector3 start = frag.position;
        Quaternion startRot = frag.rotation;

        while (elapsed < 1f)
        {
            frag.position = Vector3.Lerp(start, target, elapsed);
            frag.rotation = Quaternion.Lerp(startRot, originalObject.transform.rotation, elapsed);
            elapsed += Time.deltaTime * restoreSpeed;
            yield return null;
        }
    }

    private void FinalizeRestore()
    {
        var fractureManager = originalObject.GetComponent<FractureManager>();
        if (fractureManager != null)
            fractureManager.RestoreOriginal();

        originalObject.SetActive(true);

        if (fragmentRoot != null)
            Destroy(fragmentRoot);

        // 🔁 Permite que RestorationManager adicione novamente quando quebrar outra vez
        var restorationManager = originalObject.GetComponent<RestorationManager>();
        if (restorationManager != null)
            restorationManager.SendMessage("ResetRestorerFlag", SendMessageOptions.DontRequireReceiver);
    }

}