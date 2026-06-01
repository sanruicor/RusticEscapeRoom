using UnityEngine;

public class GameManager : MonoBehaviour {
    public static GameManager instance;
    [SerializeField] private Material[] colorMaterials;
    [SerializeField] private PuzzlePiece[] pieces;
    [SerializeField] private DoorPanelButton[] colorKeyButtons;
    [SerializeField] private DoorPanel doorPanel;
    [SerializeField] Locker mainDoorLocker;
    private int codeSecret = 73;
    private int[] puzzleCode;
    private bool[] greenLight;

    void Awake() {
        instance = this;
    }

    void Start() {
        
        greenLight = new bool [3];
        for (int i = 0; i < greenLight.Length; i++)
        {
            greenLight[i] = false;
        }

        GenerateCode();
    }


    private void GenerateCode() {
        puzzleCode = new int[pieces.Length];
        for(int i=0; i<pieces.Length; i++) {
            puzzleCode[i] = Random.Range(0, colorMaterials.Length);
            pieces[i].SetMaterial(colorMaterials[puzzleCode[i]]);
        }
    }

    public void NextMaterial(ref int index, out Material material)  {
        index = (index+1) % colorMaterials.Length;
        material = colorMaterials[index];
    }

    public void TestColorKey() {
        bool colorKeyValid = true;
        for(int i=0; i<colorKeyButtons.Length; i++) {
            if(colorKeyButtons[i].GetColorIndex() != puzzleCode[i])
            {
                colorKeyValid = false;
            }
        }
        Debug.Log(colorKeyValid?"PuzzleColorResolto":"PuzzleColorSenResolver");
        if(colorKeyValid) {
            doorPanel.SetGreenLight(0);
        } else {
            doorPanel.SetRedLight(0);
        }
        greenLight[0] = colorKeyValid;
        CheckFullSolution();
    }

    public void EinsteinPortaitSolved() {
        greenLight[1] = true;
        doorPanel.SetGreenLight(1);
        CheckFullSolution();
    }

    public void CheckCodeMachine(int code)
    {
        greenLight[2] = code == codeSecret;
        if (code == codeSecret)
        {
            doorPanel.SetGreenLight(2);
        }
        else
        {
            doorPanel.SetRedLight(2);
        }
        CheckFullSolution();
    }

    public void CheckFullSolution()
    {
        if (greenLight[0] && greenLight[1] && greenLight[2])
        {
            Debug.Log("[GameManager] Problem solved");
            // Desbloquear puerta
            mainDoorLocker.Unlock();
        }
        else
        {
            Debug.Log("[GameManager] Problem not solved");
            // Bloquear puerta
            mainDoorLocker.Lock();
        }
    }
}
