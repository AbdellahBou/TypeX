using NUnit.Framework;
using TMPro;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField]
    private GameObject planetPrefab;
    [SerializeField]
    private LineRenderer lineRenderer;
    [SerializeField]
    private TextMeshProUGUI planetNameText;
    [SerializeField]
    private PlanetNameGenerator planetNameGenerator;
    [SerializeField]
    private int numberOfPlanets = 5;
    [SerializeField]
    private List<Planet> planets;

    private void Start()
    {
        planetNameGenerator = GetComponent<PlanetNameGenerator>();
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true;
        lineRenderer.loop = false;  
        lineRenderer.positionCount = numberOfPlanets ;
        //TODO : Refactor this part
        for (int i = 0; i < numberOfPlanets; i++)
        {
            Planet newPlanet = new Planet();
            int randomIndex = Random.Range(0, PlanetNameGenerator.planetNames.Count);
            newPlanet.name = PlanetNameGenerator.planetNames[randomIndex].ToString(); ;
            planets.Add(newPlanet);
        }
        GeneratePlanets(numberOfPlanets);
        planetNameText.text = planets[0].name;
    }

    private void GeneratePlanets(int _numberOfPlanets)
    {
        GameObject firstPlanet = Instantiate(planetPrefab,  Vector3.zero,Quaternion.identity );
        Vector3 previousPosition = firstPlanet.transform.position;
        lineRenderer.SetPosition(0, firstPlanet.transform.position);
        for (int i = 1 ; i < _numberOfPlanets; i++)
        {
            Vector3 randomPosition = new Vector3(Random.Range(-100, 100), 0f, Random.Range(50, 150));
            GameObject newPlanet = Instantiate(planetPrefab, previousPosition + randomPosition, Quaternion.identity);
            lineRenderer.SetPosition(i, newPlanet.transform.position);
            previousPosition = newPlanet.transform.position;
        }
    }

    private void Update()
    {
    }
}
