using Unity.XR.CoreUtils;
using UnityEngine;

public class TurnOffFireOnGrab : MonoBehaviour
{
    public void Grabbed()
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
    }

    public void Dropped()
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
    }
}
