public interface IAbilityCooldownUI
{
    // 0 = только что использована, 1 = полностью готова
    float CooldownProgress01 { get; }
    bool IsReady { get; }
}