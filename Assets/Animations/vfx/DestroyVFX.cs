using UnityEngine;
using UnityEngine.Rendering;

public class DestroyVFX : MonoBehaviour
{

    [SerializeField] private float time = 0.15f;
    void Start()
    {

        Destroy(gameObject, time);
    }
}