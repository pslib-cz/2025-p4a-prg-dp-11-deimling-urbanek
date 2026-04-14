namespace CoffeeMachine;

/// <summary>
/// Kontext (Context) — reprezentuje fyzický kávovar.
/// Drží referenci na aktuální stav a deleguje mu stisk tlačítka.
/// Nezná žádnou konkrétní stavovou logiku — ta patří do stavových tříd.
/// </summary>
public class CoffeeMachineContext
{
    private ICoffeeMachineState _state;

    public string? SelectedDrink { get; set; }

    public CoffeeMachineContext(ICoffeeMachineState initialState)
    {
        _state = initialState;
        Console.WriteLine($"[Kávovar] Inicializován. Stav: {_state.DisplayName}");
    }

    /// <summary>
    /// Přepne kávovar do nového stavu.
    /// Volají výhradně stavové třídy — kontext o přechodech sám nerozhoduje.
    /// </summary>
    public void TransitionTo(ICoffeeMachineState newState)
    {
        Console.WriteLine($"[Kávovar] Přechod: {_state.DisplayName} → {newState.DisplayName}");
        _state = newState;
    }

    /// <summary>
    /// Jediný veřejný vstupní bod pro interakci uživatele.
    /// Deleguje na aktuální stav — žádné if/switch zde.
    /// </summary>
    public void PressButton() => _state.OnButtonPress(this);

    /// <summary>
    /// Vrátí aktuální stav pro simulaci hardwarových událostí v demu.
    /// </summary>
    public ICoffeeMachineState GetCurrentState() => _state;
}
