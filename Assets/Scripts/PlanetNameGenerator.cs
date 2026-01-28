using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System.IO;

public class PlanetNameGenerator : MonoBehaviour
{
    
    public static List<string> planetNames;
    private void Start()
    {
        string filePath = Path.Combine(Application.dataPath, "Planets", "PlanetsNames.txt");
        planetNames = File.ReadAllLines(filePath).ToList();
    }
}
