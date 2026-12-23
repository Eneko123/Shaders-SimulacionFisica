using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRGrabInteractable))]
public class Linterna : MonoBehaviour
{
    [SerializeField] Transform punta;  
    [SerializeField] Renderer texto;    
    [SerializeField] Light foco;        

    XRGrabInteractable grab;
    Material mat;
    bool encendida;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        mat = texto.material;
        if (foco) foco.enabled = false;
    }

    void OnEnable() => grab.activated.AddListener(Alternar);
    void OnDisable() => grab.activated.RemoveListener(Alternar);

    void Alternar(UnityEngine.XR.Interaction.Toolkit.ActivateEventArgs _)
    {
        encendida = !encendida;
        if (foco) foco.enabled = encendida;
    }

    void Update()
    {
        mat.SetVector("_LightPos", punta.position);
        mat.SetVector("_LightDir", punta.forward);
        mat.SetFloat("_On", encendida ? 1f : 0f);
    }
}