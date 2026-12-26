using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [HideInInspector]
    public Vector3 targetPos;

    private float smoothmove = 1f;
    public GameObject targetFollow;
    public Vector3 targetFollowPos;
    private void Start()
    {
        targetPos = transform.position;
        targetFollowPos = targetFollow.transform.position;
    }
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothmove * Time.deltaTime);
        targetFollow.transform.position = Vector3.Lerp(targetFollow.transform.position,targetFollowPos,smoothmove * Time.deltaTime);
    }
}
