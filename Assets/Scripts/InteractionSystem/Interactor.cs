using UnityEngine;
using TMPro;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform _interactionPoint;
    [SerializeField] private float _interactionPointRadius = 0.5f;
    [SerializeField] private float _interactionDistance = 0.5f;
    [SerializeField] private LayerMask _interactableMask;
    [SerializeField] private InteractionPromptUI _interactionPromptUI;

    [SerializeField] private Rigidbody2D _playerRigidbody;

    private readonly Collider2D[] _colliders = new Collider2D[3];
    [SerializeField] private int _numFoundColliders;

    private Vector2 _facingDirection = Vector2.down;

    private IInteractable interactable;

    private void Update()
    {
        if (PauseMenu.IsPaused)
            return;
        if (SafeUI.IsOpen)
            return;
        if (InventoryToggle.IsOpen)
            return;
        if (GetComponent<PlayerMovement>().isHidden)
        {
            if (_interactionPromptUI.isDisplayed)
                _interactionPromptUI.Close();

            if (Input.GetKeyDown(KeyCode.E) &&
                interactable is WardrobeInteraction)
            {
                interactable.Interact(this);
            }

            return;
        }

        HouseMonsterAI monster =
            FindFirstObjectByType<HouseMonsterAI>();

        if (monster != null && monster.CanStealKey())
        {
            _interactionPromptUI.SetUp("E to Steal Key");

            if (Input.GetKeyDown(KeyCode.E))
            {
                if (monster.StealKey())
                {
                    _interactionPromptUI.Close();

                    HouseDialogueManager dialogueManager =
                        FindFirstObjectByType<HouseDialogueManager>();

                    if (dialogueManager != null)
                    {
                        dialogueManager.objectiveText
                            .GetComponent<TMP_Text>().text =
                            "Objective: Unlock the attic";
                    }
                }
            }

            return;
        }

        _numFoundColliders = Physics2D.OverlapCircleNonAlloc(
            _interactionPoint.position,
            _interactionPointRadius,
            _colliders,
            _interactableMask);

        if (_numFoundColliders > 0)
        {
            interactable = _colliders[0].GetComponent<IInteractable>();

            if (interactable == null ||
                string.IsNullOrEmpty(interactable.InteractionPrompt))
            {
                if (_interactionPromptUI.isDisplayed)
                    _interactionPromptUI.Close();

                return;
            }

            _interactionPromptUI.SetUp(interactable.InteractionPrompt);

            if (Input.GetKeyDown(KeyCode.E))
            {
                interactable.Interact(this);
                Debug.Log("key pressed");

                if (GetComponent<PlayerMovement>().isHidden)
                    _interactionPromptUI.Close();
            }
            else if (Input.GetKey(KeyCode.E))
            {
                interactable.HoldInteract(this);
            }
        }
        else
        {
            if (interactable != null)
                interactable = null;

            if (_interactionPromptUI.isDisplayed)
                _interactionPromptUI.Close();
        }
    }

    public void SetFacingDirection(Vector2 direction)
    {
        if (direction != Vector2.zero)
        {
            _facingDirection = direction.normalized;
            _interactionPoint.localPosition =
                _facingDirection * _interactionDistance;
        }
    }

    public Vector2 GetFacingDirecton()
    {
        return _facingDirection;
    }

    public bool IsMoving()
    {
        return _playerRigidbody.linearVelocity.sqrMagnitude > 0.01f;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            _interactionPoint.position,
            _interactionPointRadius);
    }
}