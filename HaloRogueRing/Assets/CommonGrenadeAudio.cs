using UnityEngine;
using FMOD.Studio;
using FMODUnity;

public class CommonGrenadeAudio : MonoBehaviour
{
    [SerializeField] private EventReference plasmaExplodeEvent;
    [SerializeField] private EventReference fragExplodeEvent;

    public void OnFragExplode()
    {
        if (!fragExplodeEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(
                fragExplodeEvent,
                transform.position
            );
        }
    }
    public void OnPlasExplode()
    {
        if (!plasmaExplodeEvent.IsNull)
        {
            RuntimeManager.PlayOneShot(
                plasmaExplodeEvent,
                transform.position
            );
        }
    }
}
