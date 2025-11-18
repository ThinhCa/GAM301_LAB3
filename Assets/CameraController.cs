using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public CinemachineCamera cinemachineCamera;

    public CinemachineCamera cinemachineCamera1;
    void Start()
    {
        StartCoroutine(SwitchCamera());
    }
    IEnumerator SwitchCamera()
    {
        yield return new WaitForSeconds(2);
        cinemachineCamera.Priority = 10;
        cinemachineCamera1.Priority = 5;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
