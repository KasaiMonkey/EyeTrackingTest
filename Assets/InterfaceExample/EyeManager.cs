using UnityEngine;

public class EyeManager : MonoBehaviour
{
    public GameObject obj;


    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            CheckRaycast();
        }
    }

    void CheckRaycast()
    {
        obj.GetComponent<IInteractable>().Interact();
    }
}
