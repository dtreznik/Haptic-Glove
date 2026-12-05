using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bendFinger : MonoBehaviour
{
    public Transform lj;
    public Transform mj;
    public Transform uj;

    public bool isThumb = false;

    public float lb = 0;
    public float mb = 0;
    public float ub = 0;

    void Update()
    {
        lj.localRotation = Quaternion.Euler((isThumb) ? 0 : lb, (isThumb) ? -lb : 0, (isThumb) ? -120 : 0);
        mj.localRotation = Quaternion.Euler((isThumb) ? lb : mb, 0, 0);
        uj.localRotation = Quaternion.Euler((isThumb) ? lb : mb, 0, 0);
    }
}
