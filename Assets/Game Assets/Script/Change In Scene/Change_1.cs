using UnityEngine;

public class Change_1 : MonoBehaviour
{

    public void ChangeMenu()
    {
        // Change the y Position of this GameObject to -43.40564 
        transform.localPosition = new Vector3(transform.localPosition.x, -43.40564f, transform.localPosition.z);
    }

    public void ChangeToHome()
    {
        // Change the x Position of this GameObject to 0
        transform.localPosition = new Vector3(0, transform.localPosition.y, transform.localPosition.z);
    }

    public void ChangeTheSideMenu()
    {
        // Change the x Position of this GameObject to -0.4866962
        transform.localPosition = new Vector3(-0.4866962f, transform.localPosition.y, transform.localPosition.z);
    }
}
