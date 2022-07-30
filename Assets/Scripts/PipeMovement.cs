using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PipeMovement : MonoBehaviour
{
    [SerializeField] private float speed;

    private void Awake()
    {
        GameManager.Instance.GameoverEvent += StopPipe;
    }

    private void OnDestroy()
    {

        GameManager.Instance.GameoverEvent -= StopPipe;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(speed * Time.deltaTime, 0);       
        if(transform.position.x < -3.5f)
        {
            Destroy(gameObject);
        }
    }

    private void StopPipe(bool value)
    {
        speed = 0;
    }
}
