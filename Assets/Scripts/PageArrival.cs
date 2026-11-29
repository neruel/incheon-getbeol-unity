using UnityEngine;
namespace Getbeol {
    public sealed class PageArrival : MonoBehaviour {
        float age;
        void Update() { age+=Time.unscaledDeltaTime; float t=Mathf.Clamp01(age/.24f); transform.localScale=Vector3.one*(1-.045f*(1-t)*(1-t)); if(t>=1)Destroy(this); }
    }
}
