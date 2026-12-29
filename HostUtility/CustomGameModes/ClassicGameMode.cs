using AmongUs.GameOptions;

namespace HostUtility.CustomGameModes;

public abstract class ClassicGameMode : BaseGameMode
{
    public override GameModes TargetMode => GameModes.Normal;
    public override bool CanSabotage(PlayerControl player, SystemTypes system) => player.Data.Role.IsImpostor;
    public NormalGameManager Manager => GameManager.Instance.TryCast<NormalGameManager>();
    public LogicRoleSelectionNormal RoleSelection => GameManager.Instance.LogicRoleSelection.TryCast<LogicRoleSelectionNormal>();
}
