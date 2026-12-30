using UnityEngine;

public class EnemyVisual : MonoBehaviour
{
    [SerializeField] private Renderer rend;

    public void SetupEnemy(EnemyData data)
    {
        rend.material.SetTexture("_Main_Sprite", data.icon.texture);
        rend.material.SetTexture("_Normal_Sprite", data.normalMap);
    }
}
