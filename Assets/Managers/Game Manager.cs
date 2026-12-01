using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

enum GameState
{
    PhaseOne,
    PhaseTwo,
    PhaseThree
}

namespace Patterns.Creational.Factory.Usage
{
    public class GameManager : MonoBehaviour
    {
        public Projectile bulletPrefab;

        public bool playable = true;

        [SerializeField] private int phaseOneDuration = 60;
        [SerializeField] private int phaseTwoDuration = 60;

        [SerializeField] private GameObject winText;
        private TextMeshPro grazeText;
        [SerializeField] private Graze graze;
        private int grazeCount = 0;

        private int phaseTimer = 0;
        private int currentPhaseDuration = 60;

        private int currentPhase = 0;
        private bool complete = false;

        [SerializeField] private EnemyFactory factory;

        private IEnemy enemy1;
        private IEnemy enemy2;
        private IEnemy enemy3;
        private IEnemy enemy4;
        private IEnemy enemy5;

        void Awake()
        {
            graze.Grazed += OnNotify;

            //enemy3 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(5, 8, 0));

            if (playable)
            {
                /*enemy1 = factory.CreateEnemy(EnemyType.Enemy1, new Vector3(0, 8, 0));
                enemy2 = factory.CreateEnemy(EnemyType.Enemy2, new Vector3(0, 8, 0));*/

                PhaseChange(GameState.PhaseOne);
            }
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Mouse0))
            {
                enemy3.Attack();
            }

            if (Input.GetKeyDown(KeyCode.R)) Restart();

            if (Input.GetKeyDown(KeyCode.T)) SceneAndScoreReset();

            phaseTimer++;

            if (phaseTimer >= currentPhaseDuration * 60)
            {
                if (currentPhase == 0)
                {
                    PhaseChange(GameState.PhaseTwo);

                }
                else
                {
                    if (!complete)
                    {
                        complete = true;
                        enemy2.Die();
                        winText.SetActive(true);
                    }
                }
            }

            Debug.Log("FPS: " + 1.0f / Time.deltaTime);
        }

        void PhaseChange(GameState gameState)
        {
            //When changing phases switch active spawners and destroy all projectiles
            switch (gameState)
            {
                case GameState.PhaseOne:
                    enemy1 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(-1f, 8, 0));
                    enemy2 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(-.5f, 8, 0));
                    enemy3 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(0, 8, 0));
                    enemy4 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(.5f, 8, 0));
                    enemy5 = factory.CreateEnemy(EnemyType.Enemy3, new Vector3(1f, 8, 0));
                    enemy1.Attack();
                    enemy2.Attack();
                    enemy3.Attack();
                    enemy4.Attack();
                    enemy5.Attack();
                    phaseTimer = 0;
                    currentPhaseDuration = phaseOneDuration;
                    break;
                case GameState.PhaseTwo:
                    enemy1.Die();
                    enemy2.Die();
                    enemy3.Die();
                    enemy4.Die();
                    enemy5.Die();
                    phaseTimer = 0;
                    currentPhaseDuration = phaseTwoDuration;
                    currentPhase = 1;
                    break;
            }
        }

        void Restart() { SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }

        void SceneAndScoreReset()
        {
            ScoreManager.Instance.ResetScore();
            grazeCount = 0;
            Restart();
        }

        public void PhaseEnd()
        {
            //Wipe the play area of projectiles.
        }

        protected void OnNotify(Graze grazed)
        {
            grazeCount++;

            if (grazeText != null) grazeText.SetText("Graze: " + "{0:000}", grazeCount);
            else grazeText = GameObject.Find("Graze Text")?.GetComponent<TextMeshPro>();
        }

        
    }
}