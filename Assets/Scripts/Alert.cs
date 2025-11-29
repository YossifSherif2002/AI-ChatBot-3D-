using UnityEngine;

public class Alert : MonoBehaviour
{
    [SerializeField] private AudioSource alarm;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private float alarmCooldown = 1f; 

    private RaycastHit hit;
    private Vector3 ray_origin = new Vector3();
    private float lastAlarmTime = -Mathf.Infinity;

    private void Start()
    {
        ray_origin = transform.position + transform.forward * 0.2f;
    }

    private void FixedUpdate()
    {
        if (Physics.Raycast(ray_origin, transform.forward, out hit, Mathf.Infinity, layerMask))
        {
            if (Time.time >= lastAlarmTime + alarmCooldown)
            {
                alarm.Play();
                lastAlarmTime = Time.time;
            }
        }

    }
}