using UnityEngine;

[CreateAssetMenu(fileName = "AbilityData", menuName = "AbilitySystem/AbilityData", order = 1)]
public class AbilityData : ScriptableObject
{
    public Sprite iconBar;
    public Sprite iconGameplay;
    public ParticleSystem abilityParticle;

    public string nameAbility;
    public int timeAbility;

    private GameObject child;
    public void SpawnParticle(Transform parent)
    {
        child = Instantiate(abilityParticle.gameObject, parent.position, Quaternion.identity);
        child.transform.SetParent(parent);
        child.SetActive(true);
    }
    public void DestroyParticle()
    {
        Destroy(child);
    }
}