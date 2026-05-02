using System;
using UnityEngine;

public class TVRemoteController : MonoBehaviour
{
    public event Action<int> OnChannelChanged;

    [SerializeField] private int minChannel = 7;
    [SerializeField] private int maxChannel = 9;
    [SerializeField] private int startChannel = 7;

    public int CurrentChannel { get; private set; }
    public bool IsTVModeActive { get; private set; }

    private void Awake()
    {
        CurrentChannel = Mathf.Clamp(startChannel, minChannel, maxChannel);
    }

    private void Update()
    {
        if (!IsTVModeActive)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.W))
        {
            TryChangeChannel(+1);
        }
        else if (Input.GetKeyDown(KeyCode.S))
        {
            TryChangeChannel(-1);
        }
    }

    public void EnterTVMode()
    {
        IsTVModeActive = true;
        OnChannelChanged?.Invoke(CurrentChannel);
    }

    public void ExitTVMode()
    {
        IsTVModeActive = false;
    }

    public void ResetChannel()
    {
        CurrentChannel = Mathf.Clamp(startChannel, minChannel, maxChannel);
        OnChannelChanged?.Invoke(CurrentChannel);
    }

    private void TryChangeChannel(int delta)
    {
        int nextChannel = Mathf.Clamp(CurrentChannel + delta, minChannel, maxChannel);
        if (nextChannel == CurrentChannel)
        {
            return;
        }

        CurrentChannel = nextChannel;
        OnChannelChanged?.Invoke(CurrentChannel);
    }
}