using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            //GameManager.instance.target--;
            if (GameManager.instance.target == 0)
            {
                GameManager.instance.setWinGame();
            }
            Destroy(gameObject);
        }
    }
}
