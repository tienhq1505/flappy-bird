using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _pipePrefab;
    [SerializeField] private float _maxTime = 3f;
    [SerializeField] private float _heightRange = 0.5f;
    private float _timer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (_timer > _maxTime)
        {
            SpawnPipe();
            _timer = 0;
        }

        _timer += Time.deltaTime;


    }
    private void SpawnPipe()
    {
        float height = Random.Range(-_heightRange, _heightRange);
        Instantiate(_pipePrefab, transform.position + Vector3.up * height, transform.rotation);
        Destroy(_pipePrefab, 10f);
    }
}
