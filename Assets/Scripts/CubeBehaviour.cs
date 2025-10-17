using UnityEngine;

public class CubeBehaviour : MonoBehaviour
{
    [SerializeField] private float m_speed = 1.0f;
    [SerializeField] private bool m_defaultDirectionIsRight;
    private int m_direction;

    void Awake()
    {
        m_direction = m_defaultDirectionIsRight ? 1 : -1;
    }

    void Update()
    {
        transform.Rotate(Vector3.up * m_direction * m_speed * Time.deltaTime);
    }

    public void SetDirection(bool shouldGoRight)
    {
        m_direction = shouldGoRight ? 1 : -1;
    }

    public void ToggleEnabled()
    {
        enabled = !enabled;
    }
}
