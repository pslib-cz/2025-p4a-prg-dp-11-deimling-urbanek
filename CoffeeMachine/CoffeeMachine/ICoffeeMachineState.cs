namespace CoffeeMachine;

/// <summary>
/// Rozhraní stavů kávovaru — každý stav definuje vlastní reakci na stisk tlačítka.
/// Návrhový vzor: State
/// </summary>
public interface ICoffeeMachineState
{
    void OnButtonPress(CoffeeMachineContext machine);
    string DisplayName { get; }
}
