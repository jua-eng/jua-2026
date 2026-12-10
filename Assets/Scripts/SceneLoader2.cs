
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SceneLoader2 : MonoBehaviour
{
    public void Load()
    {
        SceneFader.Go("Outside");
    }
}
