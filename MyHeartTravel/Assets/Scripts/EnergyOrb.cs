using UnityEngine;

public class EnergyOrb : MonoBehaviour
{
    private int energyValue = 1;
    private bool collected = false;

    public void Setup(int value)
    {
        energyValue = value;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected)
            return;

        if (other.GetComponent<Player>() != null)
        {
            collected = true;
            EnergyManager.instance.AddEnergy(energyValue);
            Destroy(gameObject);
        }
    }
}