using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloudsSpeed : MonoBehaviour
{
    [SerializeField] private ParticleSystem psCloudsLeft;
    [SerializeField] private ParticleSystem psCloudsRight;
    public void ChangeSpeedCloud(float gain)
    {
        var mainL = psCloudsLeft.main;
        var mainR = psCloudsRight.main;
        mainL.simulationSpeed += gain;
        mainR.simulationSpeed += gain;
    }
}
