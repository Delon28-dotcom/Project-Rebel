using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Teleport Spell")]
public class TeleportSpellSO : SpellSO
{
    [Header("Teleport Settings")]
    public float range = 5f;
    public float playerRadius = 0.5f;
    public LayerMask obstacleLayer;

    public override void Cast(Player player)
    {
        // Logika canggih Teleport yang sama persis seperti sebelumnya
        Vector2 direction = new Vector2(player.facingDirection, 0);
        Vector2 origin = player.playerCollider.bounds.center;

        RaycastHit2D hitPath = Physics2D.Raycast(origin, direction, range, obstacleLayer);
        Vector2 targetPosition;

        if (hitPath.collider != null)
        {
            float safeX = hitPath.point.x - (direction.x * playerRadius);
            targetPosition = new Vector2(safeX, player.transform.position.y);
        }
        else
        {
            targetPosition = (Vector2)player.transform.position + (direction * range);
        }

        Vector2 bodyCheckPos = targetPosition + new Vector2(0, playerRadius);
        Collider2D hitDest = Physics2D.OverlapCircle(bodyCheckPos, playerRadius, obstacleLayer);
        
        if (hitDest != null)
        {
            float step = 0.1f;
            Vector2 adjustedPosition = targetPosition;
            
            while (hitDest != null && Vector2.Distance(adjustedPosition, player.transform.position) > 0)
            {
                adjustedPosition -= (direction * step);
                bodyCheckPos = adjustedPosition + new Vector2(0, playerRadius);
                hitDest = Physics2D.OverlapCircle(bodyCheckPos, playerRadius, obstacleLayer);
            }
            targetPosition = adjustedPosition;
        }

        player.transform.position = targetPosition;
    }
}