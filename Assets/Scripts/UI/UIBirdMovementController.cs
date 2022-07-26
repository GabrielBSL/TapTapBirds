using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIBirdMovementController : MonoBehaviour
{
    [SerializeField] private float pingpongDuration;
    [SerializeField] private float distance;

    void Awake()
    {
        transform.LeanMoveLocalY(transform.localPosition.y + distance, pingpongDuration)
            .setEaseInOutCubic()
            .setLoopPingPong();
    }
}
