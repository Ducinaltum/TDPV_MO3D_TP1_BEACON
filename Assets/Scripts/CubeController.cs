using UnityEngine;

public class CubeController : MonoBehaviour
{
    [SerializeField] private CubeBehaviour m_cubeBehaviour;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            m_cubeBehaviour.ToggleEnabled();
        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            m_cubeBehaviour.SetDirection(true);
        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            m_cubeBehaviour.SetDirection(false);
        }

    }
}
