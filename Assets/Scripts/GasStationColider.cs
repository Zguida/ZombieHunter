using UnityEngine;

public class GasStationColider : MonoBehaviour
{
    [SerializeField] private GameObject gasStation;
    private void OnTriggerEnter(Collider other)
    {
        gasStation.GetComponent<Collider>().enabled = false;
    }
    private void OnTriggerExit(Collider other)
    {
        gasStation.GetComponent<Collider>().enabled = true;
    }
}
