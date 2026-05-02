using System;
using System.Collections.Generic;
using UnityEngine;

public class SceneBinder : MonoBehaviour
{
    [Serializable]
    public class StateBinding
    {
        public GameManager.GameState state;
        public GameObject rootObject;
    }

    [SerializeField] private List<StateBinding> bindings = new List<StateBinding>();
    private bool isSubscribed;

    private void OnEnable()
    {
        TrySubscribe();
    }

    private void Update()
    {
        if (!isSubscribed)
        {
            TrySubscribe();
        }
    }

    private void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
        }

        isSubscribed = false;
    }

    private void TrySubscribe()
    {
        if (GameManager.Instance == null || isSubscribed)
        {
            return;
        }

        GameManager.Instance.OnStateChanged += HandleStateChanged;
        HandleStateChanged(GameManager.Instance.CurrentState);
        isSubscribed = true;
    }

    private void HandleStateChanged(GameManager.GameState activeState)
    {
        for (int i = 0; i < bindings.Count; i++)
        {
            StateBinding binding = bindings[i];
            if (binding.rootObject == null)
            {
                continue;
            }

            bool shouldBeActive = binding.state == activeState;
            if (binding.rootObject.activeSelf != shouldBeActive)
            {
                binding.rootObject.SetActive(shouldBeActive);
            }
        }
    }
}
