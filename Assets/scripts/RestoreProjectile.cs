using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RestoreProjectile : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        var restorer = collision.collider.GetComponentInParent<Restorer>();
        if (restorer != null)
        {
            restorer.Restore();
        }

        Destroy(this.gameObject); // destrói o projétil
    }
}
