using System.Collections.Generic;
using UnityEngine;

public class ProximityDetection : MonoBehaviour
{
    public float radius;
    public List<string> tagsToDetect;
    public bool detected;
    public Animator animator;
    
    // Update is called once per frame
    void FixedUpdate()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D collider in colliders)
        {
            if (tagsToDetect.Contains(collider.tag))
            {
                if (!detected)
                {
                    detected = true;
                    OnProximityDetectedChange();
                }
                return;
            }
        }

        if (detected)
        {
            detected = false;
            OnProximityDetectedChange();
        }
    }

    void OnProximityDetectedChange()
    {
        animator.SetBool("targetDetected", detected);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, .5f);
        Gizmos.DrawSphere(transform.position, radius);
    }
}
