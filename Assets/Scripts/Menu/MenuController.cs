using Assets.Scripts.System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Scripts.Menu
{
    public class MenuController : MonoBehaviour
    {
        [SerializeField] private StoredData storedData;
        [SerializeField] private TMP_InputValidator nameValidator;
        [SerializeField] private TMP_InputField textName;
        [SerializeField] private Button playButton;

        private void Start()
        {
            playButton.interactable = false;

            textName.inputValidator = nameValidator;
        }

        private void OnEnable()
        {
            playButton.onClick.AddListener(LoadGame);

            textName.onEndEdit.AddListener(EnableButton);
        }

        private void OnDisable()
        {
            playButton.onClick.RemoveListener(LoadGame);

            textName.onEndEdit.RemoveListener(EnableButton);
        }

        private void EnableButton(string playerName)
        {
            playButton.interactable = true;

            storedData.UserName = playerName;
        }

        private void LoadGame()
        {
            SceneTransitionManager.Instance.LoadScene("Game");
        }
    }
}