using UnityEngine;

public class CameraEffects : MonoBehaviour
{
    [SerializeField] PlayerController player;
    [SerializeField] CharacterController controller;

    [Header("Walking")]
    [SerializeField] float walkSpeed = 10f;
    [SerializeField] float walkAmount = 0.02f;

    [Header("Running")]
    [SerializeField] float runSpeed = 16f;
    [SerializeField] float runAmount = 0.04f;

    [Header("Shooting")]
    [SerializeField] float recoilAmount = 2f;
    [SerializeField] float recoilRecovery = 10f;

    Vector3 originalPosition;

    float timer;
    float recoil;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        HeadBob();
        CameraRecoil();
    }

    void HeadBob()
    {
        Vector3 targetPosition = originalPosition;

        if (controller.isGrounded && (player.IsWalking || player.IsRunning))
        {
            float speed = player.IsRunning ? runSpeed : walkSpeed;

            float amount = player.IsRunning ? runAmount : walkAmount;

            timer += Time.deltaTime * speed;

            // Horizontal movement
            targetPosition.x += Mathf.Cos(timer * 0.5f)* amount * 0.5f;

            // Vertical movement
            targetPosition.y += Mathf.Sin(timer)* amount;
        }

        transform.localPosition = Vector3.Lerp(
            transform.localPosition,
            targetPosition,
            Mathf.Clamp01(Time.deltaTime * 15f)
        );
    }

    void CameraRecoil()
    {
        transform.localRotation = Quaternion.Euler(-recoil, 0f, 0f);

        recoil = Mathf.Lerp(recoil, 0f, Mathf.Clamp01(Time.deltaTime * recoilRecovery));
    }

    public void AddRecoil()
    {
        recoil = Mathf.Min(recoil + recoilAmount, 6f);
    }
}