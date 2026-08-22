using UnityEngine;
using TMPro;

[RequireComponent(typeof(Pillow))]
public class PillowUIManager : MonoBehaviour
{
    [Header("UI����")]
    public float showDistance = 3f;
    private Canvas pillowCanvas;
    private TextMeshProUGUI uiText;
    private Pillow pillow;
    private Transform playerTransform;
    private IPillowEffect pillowEffect;

    private void Awake()
    {
        pillow = GetComponent<Pillow>();
        pillowEffect = GetComponent<IPillowEffect>();

        pillowCanvas = GetComponentInChildren<Canvas>(true);
        if (pillowCanvas == null)
        {
            Debug.LogError("��ͷԤ����δ�ҵ�Canvas�����");
            return;
        }

        // ֻ��ȡ TMP �ı���ɾ������UGUI��ش���
        uiText = pillowCanvas.GetComponentInChildren<TextMeshProUGUI>();
        if (uiText == null)
        {
            Debug.LogError("Canvas��δ�ҵ� TextMeshProUGUI �����");
            return;
        }

        SetUITextByEffect();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        // if (player != null)
        // {
        //     playerTransform = player.transform;
        // }
        // else
        // {
        //     Debug.LogError("δ�ҵ���ң�����������Tag: Player");
        // }

        if (pillowCanvas != null)
        {
            pillowCanvas.enabled = false;
        }
    }

    private void SetUITextByEffect()
    {
        if (pillowEffect == null)
        {
            uiText.text = "��ͨ��ͷ\n������Ч��";
            return;
        }

        if (pillowEffect is EnlargeEffect enlargeEffect)
        {
            uiText.text = $"�����ͷ\nͶ�������͡�{enlargeEffect.scaleMultiplier}";
        }
        else
        {
            uiText.text = "������ͷ\nЧ��δ֪";
        }
    }

    private void Update()
    {
        // �ؼ��޸���ÿ��Update�����»�ȡ��Ч �� ֧�����������ͷ
        pillowEffect = GetComponent<IPillowEffect>();

        if (playerTransform == null || pillowCanvas == null || pillow.isHeld)
        {
            pillowCanvas.enabled = false;
            return;
        }

        float distance = Vector3.Distance(transform.position, playerTransform.position);
        bool shouldShowUI = distance <= showDistance;
        pillowCanvas.enabled = shouldShowUI;

        if (shouldShowUI)
        {
            SetUITextByEffect();

            Vector3 lookDir = playerTransform.position - pillowCanvas.transform.position;
            lookDir.y = 0;
            if (lookDir != Vector3.zero)
            {
                pillowCanvas.transform.rotation = Quaternion.LookRotation(lookDir);
            }
        }
    }

    public void RefreshUIText()
    {
        SetUITextByEffect();
    }
}