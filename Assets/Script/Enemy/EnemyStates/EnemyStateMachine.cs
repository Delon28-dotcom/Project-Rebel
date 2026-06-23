using UnityEngine;

public class EnemyStateMachine 
{
    public EnemyState CurrentState { get; private set; }

    public void Initialize(EnemyState startingState)
    {
        CurrentState = startingState;
        CurrentState?.Enter(); // Menggunakan ? agar aman dari NullReference
    }

    public void ChangeState(EnemyState newState)
    {
        // PENCEGAHAN ERROR: Pastikan state baru tidak kosong
        if (newState == null) return;

        // PENCEGAHAN REDUNDANSI: Jangan ganti state jika tipe state baru sama dengan state saat ini.
        // Contoh: Mencegah pindah dari PatrolState ke PatrolState lagi yang membuat animasi restart.
        if (CurrentState != null && CurrentState.GetType() == newState.GetType())
        {
            return;
        }

        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState.Enter();
    }
}