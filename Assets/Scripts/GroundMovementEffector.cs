using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundMovementEffector : MonoBehaviour
{
    [Header("Ground Bases")]
    [SerializeField] private Transform groundBaseOne;
    [SerializeField] private Transform groundBaseTwo;

    [Header("Effector")]
    [SerializeField] [Range(0, 10)]private float movementSpeed;

    private float groundBaseXSize;
    private float initialBaseOneXPosition;

    public bool Move { get; set; } = true;

    private void Awake()
    {
        groundBaseOne.TryGetComponent(out BoxCollider2D boxCol);
        groundBaseXSize = boxCol.bounds.size.x;

        groundBaseTwo.position = new Vector3(groundBaseOne.position.x + groundBaseXSize, groundBaseOne.position.y);

        initialBaseOneXPosition = groundBaseOne.position.x;
    }

    void Update()
    {
        if (!Move)
        {
            return;
        }

        groundBaseOne.transform.position -= new Vector3(movementSpeed * Time.deltaTime, 0);
        groundBaseTwo.transform.position -= new Vector3(movementSpeed * Time.deltaTime, 0);

        if(groundBaseOne.position.x < initialBaseOneXPosition - groundBaseXSize)
        {
            groundBaseOne.position += new Vector3(groundBaseXSize * 2, 0);
        }
        else if (groundBaseTwo.position.x < initialBaseOneXPosition - groundBaseXSize)
        {
            groundBaseTwo.position += new Vector3(groundBaseXSize * 2, 0);
        }
    }
}
