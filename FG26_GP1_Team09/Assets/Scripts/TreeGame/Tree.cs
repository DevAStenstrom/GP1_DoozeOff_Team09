using UnityEngine;

public class Tree : MonoBehaviour
{
    public int hitsLeft = 10;

    public void Hit()
    {
        hitsLeft -= 1;
    }
}
