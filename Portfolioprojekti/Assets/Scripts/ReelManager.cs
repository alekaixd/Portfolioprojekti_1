using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ReelManager : MonoBehaviour
{
    public PanelRenderer m_panelRenderer;
    public Button spinButton;

    public Sprite[] sprites;
    public List<ReelController> reels;

    public SlotMachine slotMachine;

    public InputActionAsset inputActions;
    private InputAction spinAction;
    private InputAction testAction;

    [SerializeField] private float spinSpeed;

    public bool isSpinning = false;
    public bool[] reelSpinState = new bool[5];

    void Awake()
    {
        Unsubscribe();
        spinAction = inputActions.FindActionMap("SlotMachine").FindAction("Spin");
        testAction = inputActions.FindActionMap("SlotMachine").FindAction("Test");
        spinAction.performed += OnSpin;
        testAction.performed += Test;
    }

    private void Unsubscribe()
    {
        if (spinAction != null) spinAction.performed -= OnSpin;
        if (testAction != null) spinAction.performed -= Test;
    }

    void Start()
    {
        slotMachine = new SlotMachine();

        int i = 0;
        foreach (ReelController reel in reels)
        {
            reel.iconArray = AppConstants.reelArrays[i];
            reel.spinSpeed = spinSpeed;
            reel.reelIndex = i;
            i++;
        }

    }
    
    private void OnEnable()
    {
        m_panelRenderer = GameObject.Find("PanelRenderer").GetComponent<PanelRenderer>();
        m_panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnDisable() => m_panelRenderer.UnregisterUIReloadCallback(OnUIReload);

    void OnUIReload(PanelRenderer pr, VisualElement root, int version)
    {
        spinButton = root.Q<Button>("SpinButton");
        spinButton.RegisterCallback<MouseUpEvent>((evt) => spinReels());
    }

    public void spinReels()
    {
        if (!isSpinning)
        {
            isSpinning = true;

            int[] resultArr = slotMachine.SpinReels();
            int i = 0;
            foreach (ReelController reel in reels)
            {
                reel.currentState = reel.spinState;
                reel.result = resultArr[i];
                reelSpinState[i] = true;
                i++;
                //Debug.Log(reel.result);
            }
        }
    }


    public void OnSpin(InputAction.CallbackContext context)
    {
        spinReels();
    }

    public void Test(InputAction.CallbackContext context)
    {
        if (!isSpinning)
        {
            isSpinning = true;

            int[] resultArr = slotMachine.ForceWin(6, 3, AppConstants.paylines[5]);
            int i = 0;
            foreach (ReelController reel in reels)
            {
                reel.currentState = reel.spinState;
                reel.result = resultArr[i];
                reelSpinState[i] = true;
                i++;
                //Debug.Log(reel.result);
            }
        }
    }
}
