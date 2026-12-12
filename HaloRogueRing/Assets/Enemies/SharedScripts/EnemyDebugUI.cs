using System.Xml;
using TMPro;
using UnityEngine;

public class EnemyDebugUI : MonoBehaviour
{
    [SerializeField] private EnemyHealth enemyHealth;
    private EliteAI currentState;
    [SerializeField] private TextMeshProUGUI debugText;

    private GruntAI grunt;
    private EliteAI elite;

    private Camera playerCam;
    private void Start()
    {
        playerCam = Camera.main;
        if (enemyHealth != null)
        {
            enemyHealth.TryGetComponent(out grunt);
            enemyHealth.TryGetComponent(out elite);
        }
    }

    private void Update()
    {
        if (enemyHealth == null) return;
        UpdateText();
        FaceCamera();
    }
    private void UpdateText()
    {
        EnemyData data = enemyHealth.GetEnemyData();

        debugText.text =
            data.enemyName +
            "\nShield: " +
            enemyHealth.CurrentShield +
            " / " +
            data.maxShield +
            "\nHP: " +
            enemyHealth.CurrentHealth +
            " / " +
            data.maxHealth +
            "\nState: " +
            GetStateName();
    }

    private string GetStateName()
    {
        if (enemyHealth.IsDead) return "Dead";
        if (grunt != null) return grunt.CurrentState.ToString();
        if (elite != null) return elite.CurrentState.ToString();
        return "-";
    }

    private void FaceCamera()
    {
        if(playerCam == null) return;

        transform.LookAt(
            transform.position +
            playerCam.transform.rotation * Vector3.forward,
            playerCam.transform.rotation * Vector3.up
        );
    }
}
