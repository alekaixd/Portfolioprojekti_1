using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class ReelManager : MonoBehaviour
{
    private PanelRenderer m_panelRenderer;
    private Button spinButton;

    public Sprite[] sprites;
    public Sprite[] blurredSprites;
    public List<ReelController> reels;

    private SlotMachine slotMachine;

    public InputActionAsset inputActions;
    private InputAction spinAction;
    private InputAction testAction;

    [SerializeField] private float spinSpeed;

    public bool isSpinning = false;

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
        spinButton.RegisterCallback<MouseUpEvent>((evt) => SpinReels());
    }

    private void SpinReels()
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinReelsCoroutine(slotMachine.SpinReels()));
        }
    }

    private IEnumerator SpinReelsCoroutine(int[] resultArr, float betweenStartTime = 0.1f)
    {
        isSpinning = true;
        int i = 0;
        // start the spin for each reel
        foreach (ReelController reel in reels)
        {
            reel.StartSpinning();
            reel.result = resultArr[i];
            i++;
            //Debug.Log(reel.result);
            yield return new WaitForSeconds(betweenStartTime);
        }

        yield return new WaitForSeconds(1);
        //stop the spin for each reel
        foreach (ReelController reel in reels)
        {
            reel.stopSpinning();
            yield return new WaitForSeconds(1);
        }
        yield return new WaitForSeconds(0.2f);
        isSpinning = false;
    }

    public void OnSpin(InputAction.CallbackContext context)
    {
        SpinReels();
    }

    public void Test(InputAction.CallbackContext context)
    {
        if (!isSpinning)
        {
            StartCoroutine(SpinReelsCoroutine(slotMachine.ForceWin(0, 5, AppConstants.paylines[6])));
        }
    }
}
