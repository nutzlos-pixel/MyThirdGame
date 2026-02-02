using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] SpawnPrefab;
    private Vector3 _spawnPosition = new Vector3(19, 0, 0);
    private float _startDelay = 2.0f;
    private float _spawnInterval = 2.0f;
    private PlayerController _playerControllerScript;
    void Start()
    {
        _playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
        InvokeRepeating("SpawnRandomPrefab", _startDelay, _spawnInterval);       
    }
    private void SpawnRandomPrefab()
    {
        if (_playerControllerScript.GameOver == false)
        {
            int prefabIndex = Random.Range(0, SpawnPrefab.Length);
            Instantiate(SpawnPrefab[prefabIndex], _spawnPosition, SpawnPrefab[prefabIndex].transform.rotation);
        }

    }
}
