using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Tile : MonoBehaviour
{
    public int count;
    public GameObject[] pips;
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (gameObject.tag == "GroundSnow")
            {
                count--;
                if (count == 0)
                {
                    Destroy(gameObject);
                }
                else
                {
                    Destroy(transform.GetChild(0).gameObject);
                    GameObject newSprouts = Instantiate(pips[count - 1]);
                    newSprouts.transform.SetParent(transform, false);
                }
            }
            if (gameObject.tag == "GroundSand")
            {
                count++;
                if (count == 7)
                {
                    Destroy(gameObject);
                }
                else
                {
                    Debug.Log(count);
                    Destroy(transform.GetChild(0).gameObject);
                    GameObject newSprouts = Instantiate(pips[count - 1]);
                    newSprouts.transform.SetParent(transform, false);
                }
            }
            if (gameObject.tag == "GroundStone")
            {
                count = 7 - count;
                Destroy(transform.GetChild(0).gameObject);
                GameObject newSprouts = Instantiate(pips[count - 1]);
                newSprouts.transform.SetParent(transform, false);

            }
        }
    }
}